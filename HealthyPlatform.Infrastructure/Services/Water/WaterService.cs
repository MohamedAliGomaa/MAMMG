using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Water;
using HealthyPlatform.Application.Interfaces.IWater;
using HealthyPlatform.Application.Interfaces.NotificationService;
using HealthyPlatform.Domain.Entities.Water;
using HealthyPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace HealthyPlatform.Infrastructure.Services.Water
{
    public class WaterService : IWaterService
    {

        private readonly ApplicationDbContext _context;
        private readonly INotificationService _notificationService;

        public WaterService(ApplicationDbContext context , INotificationService notificationService)
        {
            _context = context;
            _notificationService = notificationService;
        }



        #region GetTodayAsync
        // بترجع ملخص مياه النهاردة لشاشة Water Tracker

        public async Task<ApiResponse<WaterTodayDto>> GetTodayAsync(string userId)
        {
            var gole = await GetDailyGoalAsync(userId);
            if(gole <= 0 )
            {
                return ApiResponse<WaterTodayDto>.Failure("برجاء إكمال بيانات ملفك الشخصى أولاً");
            }

            return ApiResponse<WaterTodayDto>.Success(await BuildTodaySummaryAsync(userId, gole));

        }

        #endregion

        #region AddWaterAsync
        // بيسجل كمية مياه: بيرجع السجل نفسه (برقمه) + ملخص اليوم المحدّث
        public async Task<ApiResponse<AddWaterResultDto>> AddWaterAsync(string userId, AddWaterDto dto)
        {
            var goal = await GetDailyGoalAsync(userId);
            if (goal <= 0)
            {
                return ApiResponse<AddWaterResultDto>.Failure("برجاء إكمال بيانات ملفك الشخصى أولاً");
            }

            var recordedAt = ResolveRecordedAt(dto.RecordedAt);
            if (recordedAt == null)
            {
                return ApiResponse<AddWaterResultDto>.Failure("وقت التسجيل لا يمكن أن يكون في المستقبل");
            }

            // مجموع مياه النهاردة قبل الإضافة (لو السجل لليوم ده)
            var (startUtc, endUtc) = EgyptTime.DayRangeUtc(EgyptTime.TodayLocal());
            var isToday = recordedAt.Value >= startUtc && recordedAt.Value < endUtc;

            var consumedBefore = isToday
                ? await _context.WaterLogs
                    .Where(w => w.UserId == userId && w.LoggedAt >= startUtc && w.LoggedAt < endUtc)
                    .SumAsync(w => (int?)w.AmountMl) ?? 0
                : 0;

            var amount = dto.AmountMl!.Value;

            var log = new WaterLog
            {
                UserId = userId,
                AmountMl = amount,               // متحقق منه بـ [Required] في الـ DTO
                LoggedAt = recordedAt.Value      // بنخزن UTC دايماً
            };

            _context.WaterLogs.Add(log);
            await _context.SaveChangesAsync();


            // لو لسه واصل للهدف بالتسجيل ده، نبعت إشعار مرة واحدة
            if (isToday)
            {
                var consumedAfter = consumedBefore + amount;
                if (consumedBefore < goal && consumedAfter >= goal)
                {
                    await _notificationService.CreateAsync(
                        userId,
                        "مبروك! 🎉",
                        "حققت هدف المياه النهاردة، كمّل كده!",
                        "Water",
                        NotificationLinks.Water,
                        "Congratulations! 🎉",
                        "You hit your water goal today. Keep it up!");
                }
            }

            var today = await BuildTodaySummaryAsync(userId, goal);
            return ApiResponse<AddWaterResultDto>.Success(ToAddResult(today, log), "تم تسجيل المياه بنجاح");
        }

        #endregion

        #region UpdateWaterAsync
        // بتعدّل كمية أو وقت سجل موجود (بس لصاحب السجل)
        public async Task<ApiResponse<AddWaterResultDto>> UpdateWaterAsync(string userId, int id, UpdateWaterDto dto)
        {
            var goal = await GetDailyGoalAsync(userId);
            if (goal <= 0)
            {
                return ApiResponse<AddWaterResultDto>.Failure("برجاء إكمال بيانات ملفك الشخصى أولاً");
            }

            var log = await _context.WaterLogs
                .FirstOrDefaultAsync(w => w.UserId == userId && w.Id == id);

            if (log == null)
            {
                return ApiResponse<AddWaterResultDto>.Failure("السجل غير موجود");
            }

            if (dto.RecordedAt.HasValue)
            {
                var recordedAt = ResolveRecordedAt(dto.RecordedAt);
                if (recordedAt == null)
                {
                    return ApiResponse<AddWaterResultDto>.Failure("وقت التسجيل لا يمكن أن يكون في المستقبل");
                }

                log.LoggedAt = recordedAt.Value;
            }

            log.AmountMl = dto.AmountMl!.Value;

            await _context.SaveChangesAsync();

            var today = await BuildTodaySummaryAsync(userId, goal);
            return ApiResponse<AddWaterResultDto>.Success(ToAddResult(today, log), "تم تعديل السجل بنجاح");
        }
        #endregion

        #region DeleteWaterAsync
        public async Task<ApiResponse<WaterTodayDto>> DeleteWaterAsync(string userId, int id)
        {
            var goal = await GetDailyGoalAsync(userId);
            if(goal <= 0)
            {
                return ApiResponse<WaterTodayDto>.Failure("برجاء إكمال بيانات ملفك أولاً");
            }

            var log = await _context.WaterLogs
                .FirstOrDefaultAsync(p => p.UserId == userId && p.Id == id);

            if (log == null)
                return ApiResponse<WaterTodayDto>.Failure("السجل غير موجود");

            _context.WaterLogs.Remove(log);
            await _context.SaveChangesAsync();

            return ApiResponse<WaterTodayDto>.Success(
            await BuildTodaySummaryAsync(userId, goal), "تم حذف السجل بنجاح");

        }



        #endregion

        #region GetWeeklyAsync
        public async Task<ApiResponse<WaterWeeklyDto>> GetWeeklyAsync(string userId)
        {
            var goal = await GetDailyGoalAsync(userId);
            if(goal <= 0)
            {
                return ApiResponse<WaterWeeklyDto>.Failure("برجاء اكمال بيانات الملف الشخصى .");
            }

            // أول يوم في الأسبوع = النهاردة ناقص 6 أيام (بتوقيت مصر)
            var today = EgyptTime.TodayLocal();
            var firstDay = today.AddDays(-6);

            // من بداية أول يوم لنهاية النهاردة، محوّلين لـ UTC عشان نقارن بالمتخزن
            var startUtc = EgyptTime.DayRangeUtc(firstDay).StartUtc;
            var endUtc = EgyptTime.DayRangeUtc(today).EndUtc;

            // كل سجلات الـ 7 أيام في استعلام واحد
            var logs = await _context.WaterLogs
                .Where(w => w.UserId == userId && w.LoggedAt >= startUtc && w.LoggedAt < endUtc)
                .Select(w => new { w.AmountMl , w.LoggedAt})
                .ToListAsync();

            // نجمع المياه حسب اليوم (بتوقيت مصر): تاريخ اليوم ← مجموع مياهه
            var totalsByDay = logs
                .GroupBy(l => EgyptTime.ToLocal(l.LoggedAt).Date)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.AmountMl));

            // نبني الـ 7 أيام: اليوم اللي مفيهوش مياه بيرجع بصفر (مش بيتشال من الرسم)
            var days = Enumerable.Range(0, 7)
                .Select(i => firstDay.AddDays(i))
                .Select(date =>
                {
                    var total = totalsByDay.GetValueOrDefault(date, 0);
                    return new WaterDayDto
                    {
                        Date = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                        TotalMl = total,
                        PercentOfGoal = Math.Round(total * 100.0 / goal, 1)
                    };
                })
                .ToList();

            return ApiResponse<WaterWeeklyDto>.Success(new WaterWeeklyDto
            {
                AverageMl = (int)Math.Round(days.Sum(d => d.TotalMl) / 7.0),   // المتوسط = المجموع ÷ 7
                GoalsReached = days.Count(d => d.TotalMl >= goal),             // الأيام اللي وصلت للهدف
                DailyGoalMl = goal,
                Days = days
            });
        }
        #endregion

        #region Helpers
        private async Task<int> GetDailyGoalAsync(string userId)
        {
            return await _context.UserProfiles
                .Where(u => u.UserId == userId)
                .Select(u => u.DailyWaterGoalMl)
                .FirstOrDefaultAsync();


        }

        // وقت السجل: لو العميل بعت وقت بنستخدمه (بعد ما نتأكد إنه مش في المستقبل)، غير كده الوقت الحالي
        private static DateTime? ResolveRecordedAt(DateTimeOffset? value)
        {
            if (!value.HasValue) return DateTime.UtcNow;

            var utc = value.Value.UtcDateTime;
            if (utc > DateTime.UtcNow.AddMinutes(1)) return null;

            return utc;
        }

        // التواريخ اللي بتتقرا من الداتابيز بترجع Unspecified، فبنثبت إنها UTC عشان تطلع بـ Z في الـ JSON
        private static DateTime AsUtc(DateTime value) =>
            DateTime.SpecifyKind(value, DateTimeKind.Utc);

        // بتحول ملخص اليوم + السجل لرد POST/PUT
        private static AddWaterResultDto ToAddResult(WaterTodayDto today, WaterLog log) => new()
        {
            EntriesCount = today.EntriesCount,
            DailyGoalMl = today.DailyGoalMl,
            GoalMl = today.GoalMl,
            ConsumedMl = today.ConsumedMl,
            TotalMl = today.TotalMl,
            RemainingMl = today.RemainingMl,
            PercentCompleted = today.PercentCompleted,
            Entries = today.Entries,
            Id = log.Id,
            AmountMl = log.AmountMl,
            RecordedAt = AsUtc(log.LoggedAt)
        };


        // بتحسب الأرقام اللي في الدايرة والكروت من سجلات النهاردة
        private async Task<WaterTodayDto> BuildTodaySummaryAsync(string userId, int goal)
        {
            // النهاردة بتوقيت مصر، محوّل لـ UTC عشان نقارن بالمتخزن
            var (startUtc, endUtc) = EgyptTime.DayRangeUtc(EgyptTime.TodayLocal());

            var logs = await _context.WaterLogs
                .Where(w => w.UserId == userId && w.LoggedAt >= startUtc && w.LoggedAt < endUtc )
                .OrderByDescending(w => w.LoggedAt)
                .Select (w => new { w.Id , w.AmountMl , w.LoggedAt })
                .ToListAsync();


            var consumed = logs.Sum(l=>l.AmountMl);


            return new WaterTodayDto
            {
                EntriesCount = logs.Count,                                  // عدد السجلات
                DailyGoalMl = goal,                                         // الهدف من البروفايل
                GoalMl = goal,                                              // نفس الهدف باسم مختصر
                ConsumedMl = consumed,                                      // مجموع المشروب
                TotalMl = consumed,                                         // نفس المجموع باسم مختصر
                RemainingMl = Math.Max(goal - consumed, 0),                 // المتبقي (مينزلش عن صفر)
                PercentCompleted = Math.Round(consumed * 100.0 / goal, 1),  // النسبة (ممكن تعدي 100)

                // قايمة السجلات: الوقت بيرجع بتوقيت مصر "14:30" وكمان UTC
                Entries = logs.Select(l => new WaterEntryDto
                {
                    ID = l.Id,
                    AmountMl = l.AmountMl,
                    RecordedAt = AsUtc(l.LoggedAt),
                    Time = EgyptTime.ToLocal(l.LoggedAt).ToString("HH:mm", CultureInfo.InvariantCulture)
                }).ToList()

            };



        }

        #endregion

    }
}
