using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Sleep;
using HealthyPlatform.Application.Interfaces.ISleep;
using HealthyPlatform.Domain.Entities.Sleep;
using HealthyPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Infrastructure.Services.Sleep
{
    public class SleepService : ISleepService
    {

        private readonly ApplicationDbContext _context; 

        public SleepService(ApplicationDbContext context)
        {
            _context = context;
        }

        // هدف النوم اليومي: 8 ساعات بالدقايق
        // ثابت دلوقتي، ولو غيرناه بعدين (مثلاً حسب العمر) بنغيره في مكان واحد
        private const int DailyGoalMinutes = 480;

        // حدود الحالة كنسبة من الهدف:
        // أقل من 87.5% يعني أقل من 7 ساعات، وأكتر من 112.5% يعني أكتر من 9 ساعات
        private const double BelowLimitPercent = 87.5;
        private const double AboveLimitPercent = 112.5;

        #region GetSummaryAsync
        public async Task< ApiResponse<SleepSummaryDto>> GetSummaryAsync(string userId)
        {
            var logs = _context.SleepLogs.Where(u => u.UserId == userId);

            var count =await logs.CountAsync();   
            if(count == 0 )
            {
                return ApiResponse<SleepSummaryDto>.Success(new SleepSummaryDto
                {
                    DailySleepGoalMinutes = DailyGoalMinutes,
                    GoalMinutes = DailyGoalMinutes,
                    Status = "NoData"

                });
            }

            // المتوسط بتحسبه الداتابيز نفسها (أسرع من إننا نجيب كل السجلات)
            var average = await logs.AverageAsync(c => (double)c.DurationMinutes);

            // النسبة: المتوسط ÷ الهدف × 100 (ممكن تعدي 100، والفرونت يقص الشريط)
            var percent = Math.Round(average * 100.0 / DailyGoalMinutes, 1);

            return ApiResponse<SleepSummaryDto>.Success(new SleepSummaryDto
            {
                AverageSleepMinutes = (int)Math.Round(average),
                DailySleepGoalMinutes = DailyGoalMinutes,
                GoalMinutes = DailyGoalMinutes,
                RecordsCount = count,
                GoalPercent = percent,
                Status = GetStatus(percent)
            });
        }

        #endregion


        #region LogSleepAsync
        // بتحفظ سجل نوم جديد بعد ما تفحصه، وبتحسب المدة بنفسها
        public async Task<ApiResponse<SleepLogDto>> LogSleepAsync(string userId, LogSleepDto dto)
        {
            // القيم دي متحقق منها بـ [Required] في الـ DTO فمش هتبقى null
            var sleepDate = dto.SleepDate!.Value.Date;
            var bedtime = dto.Bedtime!.Value;
            var wakeTime = dto.WakeTime!.Value;

            // الفحوصات المشتركة (التاريخ والمواعيد واليوم المكرر)
            var error = await ValidateAsync(userId, sleepDate, bedtime, wakeTime, excludeId: null);
            if (error != null)
                return ApiResponse<SleepLogDto>.Failure(error);


            var log = new SleepLog
            {
                UserId = userId,                          // من الـ Token مش من الفرونت
                SleepDate = sleepDate,
                Bedtime = bedtime,
                WakeTime = wakeTime,
                DurationMinutes = CalculateDurationMinutes(bedtime, wakeTime), // السيرفر هو اللي بيحسبها
                Quality = dto.Quality!.Value,
                Note = NormalizeNote(dto.Note)
            };

            _context.SleepLogs.Add(log);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // لو طلبين اتبعتوا في نفس اللحظة، الـ Index الفريد في الداتابيز بيرفض التاني
                if (await SleepRecordExistsAsync(userId, sleepDate , excludeId: null))
                    return ApiResponse<SleepLogDto>.Failure(DuplicateDayMessage);
                throw;   // أي مشكلة تانية مش هنخبيها
            }

            return ApiResponse<SleepLogDto>.Success(MapToDto(log), "تم حفظ سجل النوم بنجاح");
        }
        #endregion


        #region GetWeeklyAsync
        // بترجع إحصائيات آخر 7 أيام (النهاردة هو آخر يوم)
        public async Task<ApiResponse<SleepWeeklyDto>> GetWeeklyAsync(string userId)
        {
            // آخر 7 أيام: النهاردة بتوقيت مصر، وأول يوم هو النهاردة ناقص 6 أيام
            var today = EgyptTime.TodayLocal();
            var firstDay = today.AddDays(-6);

            // سجلات المستخدم ده بس في الفترة دي: تاريخ اليوم ← المدة بالدقايق
            // (SleepDate متخزن كتاريخ من غير توقيت فبنقارنه مباشرة من غير تحويل UTC)
            // الـ Index الفريد في الداتابيز بيضمن سجل واحد لكل يوم فمفيش تكرار في المفاتيح
            var durationsByDate = await _context.SleepLogs
                .Where(s => s.UserId == userId && s.SleepDate >= firstDay && s.SleepDate <= today)
                .ToDictionaryAsync(s => s.SleepDate, s => s.DurationMinutes);

            // نبني الأيام السبعة من الأقدم للأحدث
            // اليوم اللي مفيهوش سجل بيرجع null (مش صفر) عشان الفرونت يعرض "—"
            var days = Enumerable.Range(0, 7)
                .Select(i => firstDay.AddDays(i))
                .Select(date => new SleepDayDto
                {
                    Date = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    DurationMinutes = durationsByDate.TryGetValue(date, out var minutes) ? (int?)minutes : null
                })
                .ToList();

            // المتوسط: من الأيام اللي فيها سجلات بس (مش ÷ 7)
            var recorded = days
                .Where(d => d.DurationMinutes.HasValue)
                .Select(d => d.DurationMinutes!.Value)
                .ToList();

            // لو الأسبوع كله مفيهوش سجلات نسيبه null من غير قسمة
            int? average = null;
            if (recorded.Count > 0)
                average = (int)Math.Round(recorded.Average());

            return ApiResponse<SleepWeeklyDto>.Success(new SleepWeeklyDto
            {
                AverageMinutes = average,
                Days = days
            });
        }
        #endregion


        #region GetAllAsync 

        // بترجع كل سجلات المستخدم لجدول Sleep History، الأحدث الأول
        public async Task<ApiResponse<List<SleepLogDto>>> GetAllAsync(string userId)
        {
            // سجلات المستخدم ده بس، مرتبة بتاريخ اليوم من الأحدث للأقدم
            var logs = await _context.SleepLogs
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.SleepDate)
                .ToListAsync();

            // التحويل لنصوص (المواعيد "21:00") بيتم بعد ما نجيب السجلات من الداتابيز
            // ولو مفيش سجلات بترجع قايمة فاضية مش null
            return ApiResponse<List<SleepLogDto>>.Success(logs.Select(MapToDto).ToList());
        }

        #endregion


        #region UpdateSleepAsync
        // بتعدّل سجل موجود (زرار Edit): بتغيّر قيم السجل نفسه ومبتعملش سجل جديد
          public async Task<ApiResponse<SleepLogDto>> UpdateSleepAsync(string userId , int Id , LogSleepDto dto)
          {
            var log = await _context.SleepLogs.FirstOrDefaultAsync(s => s.Id == Id && s.UserId == userId);
            if (log == null)
                return ApiResponse<SleepLogDto>.Failure("السجل غير موجود");


            var sleepDate = dto.SleepDate!.Value.Date;
            var bedTime = dto.Bedtime!.Value;
            var wakeTime = dto.WakeTime!.Value;

            // نفس فحوصات الإضافة، بس فحص اليوم المكرر بيستثني السجل ده نفسه
            var error = await ValidateAsync(userId, sleepDate, bedTime, wakeTime, excludeId:Id);
            if (error != null)
                return ApiResponse<SleepLogDto>.Failure(error);

            log.SleepDate = sleepDate;
            log.Bedtime = bedTime;  
            log.WakeTime = wakeTime;
            log.DurationMinutes = CalculateDurationMinutes(bedTime, wakeTime);
            log.Quality = dto.Quality!.Value;
            log.Note = NormalizeNote(dto.Note);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // آخر خط دفاع لو سجل تاني اتضاف لنفس اليوم في نفس اللحظة
                if (await SleepRecordExistsAsync(userId, sleepDate, excludeId:Id))
                    return ApiResponse<SleepLogDto>.Failure(DuplicateDayMessage);
                throw;
            }

            return ApiResponse<SleepLogDto>.Success(MapToDto(log), "تم تعديل سجل النوم بنجاح");

        }
        #endregion


        #region DeleteSleepAsync
        // بتحذف سجل نوم (زرار Delete)
        public async Task<ApiResponse<bool>> DeleteSleepAsync(string userId, int id)
        {
            // الشرط على UserId: مينفعش مستخدم يحذف سجل غيره
            // والرسالة واحدة للسجل المش موجود والسجل بتاع حد تاني
            var log = await _context.SleepLogs.FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);
            if (log == null)
                return ApiResponse<bool>.Failure("السجل غير موجود");

            // مفيش جدول تاني بيشاور على SleepLogs فمفيش حاجة تتكسر لو مسحناه
            _context.SleepLogs.Remove(log);
            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Success(true, "تم حذف سجل النوم بنجاح");
        }
        #endregion


        #region Helpers
        private static string GetStatus(double precent)
        {
            if (precent < BelowLimitPercent) return "Below";
            if (precent > BelowLimitPercent) return "Above";
            return "Within";
        }


        // الفحوصات المشتركة بين الإضافة والتعديل، بترجع رسالة الخطأ أو null لو كله تمام
        // excludeId: رقم السجل اللي بنعدّله (عشان فحص اليوم المكرر ميعتبرش السجل نفسه تكرار)
         private async Task<string?> ValidateAsync(
             string userId , DateTime sleepDate , TimeSpan bedtime , TimeSpan wakeTime , int? excludeId)
         {
            // 1. التاريخ مينفعش يكون في المستقبل (النهاردة بتوقيت مصر)
            if (sleepDate > EgyptTime.TodayLocal())
                return "لا يمكن تسجيل نوم ليوم لم يأت بعد";

            // 2. المواعيد لازم تكون جوه يوم واحد (من 00:00 لـ 23:59)
            if (!IsValidTimeOfDay(bedtime) || !IsValidTimeOfDay(wakeTime))
                return "ميعاد النوم والاستيقاظ لازم يكونوا بين 00:00 و 23:59";

            // 3. الميعادين المتساويين مرفوضين (المدة هتبقى صفر أو 24 ساعة)
            if ( bedtime == wakeTime )
                return "ميعاد النوم والاستيقاظ لايمكن ان يكونا متساويين";

            if (await SleepRecordExistsAsync(userId, sleepDate, excludeId))
                return DuplicateDayMessage;

            return null;

         }

        // حساب المدة بالدقايق: الصحيان ناقص النوم، ولو الناتج سالب يبقى الصحيان تاني يوم فنزود 24 ساعة
          private static int CalculateDurationMinutes(TimeSpan bedtime , TimeSpan wakeTime)
          {

            var duration = wakeTime - bedtime;
            if (duration < TimeSpan.Zero) duration += TimeSpan.FromHours(24);
            return (int)duration.TotalMinutes;

          }


        // رسالة السجل المكرر (مكتوبة مرة واحدة عشان بنستخدمها في مكانين)
        private const string DuplicateDayMessage = "عندك سجل نوم لليوم ده بالفعل، عدّله بدل ما تضيف واحد جديد";


        // هل المستخدم عنده سجل نوم في اليوم ده؟ (باستثناء السجل excludeId لو اتبعت)
        private Task<bool> SleepRecordExistsAsync(string userId, DateTime sleepDate, int? excludeId)
        {
            var skipId = excludeId ?? 0;   // الأرقام بتبدأ من 1 فاستثناء 0 مبيستثنيش حاجة
            return _context.SleepLogs.AnyAsync(s =>
                s.UserId == userId && s.SleepDate == sleepDate && s.Id != skipId);
        }

        // الميعاد لازم يكون جوه يوم واحد: من 00:00 لحد قبل 24:00
        private static bool IsValidTimeOfDay(TimeSpan time) =>
            time >= TimeSpan.Zero && time < TimeSpan.FromHours(24);





        // بتحول السجل من شكل الداتابيز لشكل الرد (التاريخ والمواعيد نصوص جاهزة)
        private static SleepLogDto MapToDto(SleepLog log) => new()
        {
            Id = log.Id,
            SleepDate = log.SleepDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            Bedtime = log.Bedtime.ToString(@"hh\:mm", CultureInfo.InvariantCulture),
            WakeTime = log.WakeTime.ToString(@"hh\:mm", CultureInfo.InvariantCulture),
            DurationMinutes = log.DurationMinutes,
            Quality = (int)log.Quality,
            Note = log.Note
        };

        // الملاحظات: بنشيل المسافات الزايدة، والنص الفاضي بيتحول null
        private static string? NormalizeNote(string? note)
        {
            if (string.IsNullOrWhiteSpace(note)) return null;

            var trimmed = note.Trim();
            return trimmed.Length <= 500 ? trimmed : trimmed[..500];
        }



        #endregion


        #region GetLatestAsync
        // بترجع آخر نومة (النهاردة أو امبارح) ونسبتها من الهدف: كارت Sleep وSleep Well في الداشبورد
        public async Task<ApiResponse<SleepLatestDto>> GetLatestAsync(string userId)
        {
            // sleepDate هو اليوم اللي نام فيه، فنوم الليلة اللي فاتت تاريخه امبارح غالباً
            var today = EgyptTime.TodayLocal();
            var oldest = today.AddDays(-1);

            // أحدث سجل للمستخدم ده في الفترة دي
            var last = await _context.SleepLogs
                .Where(s => s.UserId == userId && s.SleepDate >= oldest && s.SleepDate <= today)
                .OrderByDescending(s => s.SleepDate)
                .FirstOrDefaultAsync();

            // مفيش سجل حديث: الفرونت يعرض "No sleep recorded"
            if (last == null)
            {
                return ApiResponse<SleepLatestDto>.Success(new SleepLatestDto
                {
                    HasRecord = false,
                    GoalMinutes = DailyGoalMinutes
                });
            }

            return ApiResponse<SleepLatestDto>.Success(new SleepLatestDto
            {
                HasRecord = true,
                SleepDate = last.SleepDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                DurationMinutes = last.DurationMinutes,
                GoalMinutes = DailyGoalMinutes,
                // النسبة ممكن تعدي 100 والفرونت يقص الشريط
                GoalPercent = Math.Round(last.DurationMinutes * 100.0 / DailyGoalMinutes, 1)
            });
        }
        #endregion



    }
}
