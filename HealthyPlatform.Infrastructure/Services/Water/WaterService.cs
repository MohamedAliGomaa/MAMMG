using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Water;
using HealthyPlatform.Application.Interfaces.IWater;
using HealthyPlatform.Application.Interfaces.NotificationService;
using HealthyPlatform.Domain.Entities.Water;
using HealthyPlatform.Domain.Enums;
using HealthyPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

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
                return ApiResponse<WaterTodayDto>.Failure("برجاء إكمال بيانات ملقك الشخصى أولاً");
            }

            return ApiResponse<WaterTodayDto>.Success(await BuildTodaySummaryAsync(userId, gole));

        }

        #endregion

        #region AddWaterAsync
        public async Task<ApiResponse<WaterTodayDto>> AddWaterAsync(string userId, AddWaterDto dto)
        {
            var goal = await GetDailyGoalAsync(userId);
            if (goal <= 0)
            {
                return ApiResponse<WaterTodayDto>.Failure("برجاء إكمال بيانات ملقك الشخصى أولاً");
            }

            // مجموع مياه النهاردة قبل الإضافة
            var (startUtc, endUtc) = EgyptTime.DayRangeUtc(EgyptTime.TodayLocal());
            var consumedBefore = await _context.WaterLogs
                .Where(w => w.UserId == userId && w.LoggedAt >= startUtc && w.LoggedAt < endUtc)
                .SumAsync(w => (int?)w.AmountMl) ?? 0;

            var amount = dto.AmountMl!.Value;

            _context.WaterLogs.Add(new WaterLog
            {
                UserId = userId,
                AmountMl = dto.AmountMl!.Value,   // متحقق منه بـ [Required] في الـ DTO
                LoggedAt = DateTime.UtcNow        // بنخزن UTC دايماً
            });
            await _context.SaveChangesAsync();


            // لو لسه واصل للهدف بالتسجيل ده، نبعت إشعار مرة واحدة
            var consumedAfter = consumedBefore + amount;
            if (consumedBefore < goal && consumedAfter >= goal)
            {
                await _notificationService.CreateAsync(
                    userId,
                    "مبروك! 🎉",
                    "حققت هدف المياه النهاردة، كمّل كده!",
                    "Water",
                    NotificationLinks.Water);
            }


            return ApiResponse<WaterTodayDto>.Success(
                        await BuildTodaySummaryAsync(userId, goal), "تم تسجيل المياه بنجاح");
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
            _context.SaveChanges();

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
                ConsumedMl = consumed,                                      // مجموع المشروب
                RemainingMl = Math.Max(goal - consumed, 0),                 // المتبقي (مينزلش عن صفر)
                PercentCompleted = Math.Round(consumed * 100.0 / goal, 1),  // النسبة (ممكن تعدي 100)

                // قايمة السجلات: الوقت بيرجع جاهز بتوقيت مصر "14:30"
                Entries = logs.Select(l => new WaterEntryDto
                {
                    ID = l.Id,
                    AmountMl = l.AmountMl,
                    Time = EgyptTime.ToLocal(l.LoggedAt).ToString("HH:mm", CultureInfo.InvariantCulture)
                }).ToList()

            };



        }

        public static class NotificationLinks
        {
            public const string Water = "/water";
        }

        #endregion

    }
}