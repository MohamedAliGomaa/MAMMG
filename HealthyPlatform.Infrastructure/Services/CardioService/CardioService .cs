using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Cardio;
using HealthyPlatform.Application.Interfaces.ICardioService;
using HealthyPlatform.Domain.Entities.CardioLog;
using HealthyPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Infrastructure.Services.CardioService
{
    public class CardioService : ICardioService
    {
        private readonly ApplicationDbContext _context;

        public CardioService(ApplicationDbContext context)
        {
            _context = context; 
        }

        #region GetTodayAsync 
        // بترجع حالة الكارديو النهاردة: Done ولا لأ والمدة
      public async Task<ApiResponse<CardioTodayDto>> GetTodayAsync(string userId)
      {
            var session = await FindTodaySessionAsync(userId);
            return ApiResponse<CardioTodayDto>.Success(MapToTodayDto(session));
        
      }
        #endregion

        #region SaveTodayAsync 
         
        public async Task<ApiResponse<CardioTodayDto>> SaveTodayAsync(string userId , LogCardioDto dto)
        {
            var minutes = dto.DurationMinutes!.Value;

            var session = await FindTodaySessionAsync(userId);
            var isNew = session  == null;

            if (session != null)
            {
                session.DurationMinutes = minutes;
            }

            else
            {
                session = new CardioLog
                {
                    UserId = userId,    
                    Date = EgyptTime.TodayLocal(),
                    DurationMinutes=minutes
                };
                _context.CardioLogs.Add(session);  
            }

            try
            {
                await _context.SaveChangesAsync();
            }

            catch(DbUpdateException)when(isNew)
            {
                // لو طلبين اتبعتوا في نفس اللحظة، التاني بيحاول يضيف جلسة لنفس اليوم
                // والـ Index الفريد في الداتابيز بيرفضه، فنشيل محاولة الإضافة الفاشلة ونعدّل الجلسة الموجودة
                _context.Entry(session).State = EntityState.Detached;

                var existing = await FindTodaySessionAsync(userId);
                if (existing == null) throw;

                existing.DurationMinutes = minutes; 
                await _context.SaveChangesAsync();
                session = existing;

            }
            return ApiResponse<CardioTodayDto>.Success(MapToTodayDto(session), "تم تسجيل الكارديو بنجاح");
        }

        #endregion

        #region ClearTodayAsync
        // بتشيل علامة Done: بتمسح جلسة النهاردة لو موجودة، ومبترفضش لو مفيش
        public async Task<ApiResponse<CardioTodayDto>> ClearTodayAsync(string userId)
        {
            var session = await FindTodaySessionAsync(userId);  

            if(session != null)
            {
                _context.CardioLogs.Remove(session);

                try 
                {
                    await _context.SaveChangesAsync();
                }
                catch(DbUpdateConcurrencyException)
                {
                    // لو الطلب اتبعت مرتين في نفس اللحظة، التاني هيلاقي الجلسة اتمسحت خلاص
                    // والنتيجة اللي عايزينها (مفيش علامة) متحققة، فمش خطأ
                }
            }
            // بعد المسح (أو لو مكانش فيه جلسة) مفيش Done والمدة null
            return ApiResponse<CardioTodayDto>.Success(MapToTodayDto(null), "تم الغاء علامة الكارديو");
        }
        #endregion

        #region GetWeeklyAsync
        // بترجع إحصائيات آخر 7 أيام (النهاردة هو آخر يوم)
        public async Task<ApiResponse<CardioWeeklyDto>> GetWeeklyAsync(string userId)
        {
            // آخر 7 أيام: النهاردة بتوقيت مصر، وأول يوم هو النهاردة ناقص 6 أيام
            var today = EgyptTime.TodayLocal();
            var firstDay = today.AddDays(-6);

            // جلسات المستخدم ده بس في الفترة دي: تاريخ اليوم ← المدة بالدقايق
            // (Date متخزن كتاريخ من غير توقيت فبنقارنه مباشرة من غير تحويل UTC)
            // الـ Index الفريد في الداتابيز بيضمن جلسة واحدة لكل يوم فمفيش تكرار في المفاتيح
            var durationsByDate = await _context.CardioLogs
                .Where(c => c.UserId == userId && c.Date >= firstDay && c.Date <= today)
                .ToDictionaryAsync(c => c.Date, c => c.DurationMinutes);

            // نبني الأيام السبعة من الأقدم للأحدث
            // اليوم اللي مفيهوش جلسة بيرجع null (مش صفر) عشان الفرونت يسيب العمود فاضي
            var days = Enumerable.Range(0, 7)
                .Select(i => firstDay.AddDays(i))
                .Select(date => new CardioDayDto
                {
                    Date = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    DurationMinutes = durationsByDate.TryGetValue(date, out var minutes) ? (int?)minutes : null
                })
                .ToList();

            // Cardio total: مجموع دقايق الأسبوع، وصفر لو مفيش جلسات (مجموع "لا شيء" هو صفر)
            var total = days.Sum(d => d.DurationMinutes ?? 0);

            return ApiResponse<CardioWeeklyDto>.Success(new CardioWeeklyDto
            {
                Days = days,
                TotalMinutes = total
            });
        }
        #endregion



        #region Helpers 

        // بتدور على جلسة النهاردة (بتوقيت مصر) للمستخدم ده، وبترجع null لو مفيش
        // الشرط على UserId: كل مستخدم يشوف جلسته بس
        private Task<CardioLog?> FindTodaySessionAsync(string userId)
        {
            var today = EgyptTime.TodayLocal();
            return _context.CardioLogs.FirstOrDefaultAsync(c => c.UserId == userId && c.Date == today);
        }


        private static CardioTodayDto MapToTodayDto(CardioLog? session) => new()
        {
            IsDone = session != null,
            DurationMinutes = session?.DurationMinutes
        };

        #endregion



    }
}
