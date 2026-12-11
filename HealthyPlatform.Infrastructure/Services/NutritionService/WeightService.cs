using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Nutrition.Weight;
using HealthyPlatform.Application.Interfaces;
using HealthyPlatform.Domain.Entities;
using HealthyPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HealthyPlatform.Infrastructure.Services
{
    public class WeightService : IWeightService
    {
        private readonly ApplicationDbContext _context;

        public WeightService(ApplicationDbContext context)
        {
            _context = context;
        }

        #region SaveUpdateWeight
        public async Task<ApiResponse<WeightResultDto>> LogWeightAsync(string userId, LogWeightDto dto)
        {
            var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
            if (profile == null)
                return ApiResponse<WeightResultDto>.Failure("بروفايل المستخدم غير موجود");

            if (profile.HeighCm <= 0)
                return ApiResponse<WeightResultDto>.Failure("يرجى إدخال الطول في بيانات البروفايل أولًا");

            if (profile.BirthDate == default)
                return ApiResponse<WeightResultDto>.Failure("تاريخ الميلاد غير مسجل، برجاء التواصل مع الدعم");

            var newWeight = dto.WeightKg!.Value;
            var now = DateTime.UtcNow;

            // 1. سجل الوزن في التاريخ
            _context.WeightLogs.Add(new WeightLog
            {
                UserId = userId,
                WeightKg = newWeight,
                LoggedAt = now
            });

            // 2. حدّث البروفايل وأعد حساب الأهداف
            await ApplyWeightToProfileAsync(profile, newWeight, now);

            // 3. حفظ واحد للتلاتة: يا كلهم يتسجلوا يا ولا واحد
            await _context.SaveChangesAsync();

            var heightM = profile.HeighCm / 100m;

            return ApiResponse<WeightResultDto>.Success(new WeightResultDto
            {
                WeightKg = newWeight,
                Bmi = Math.Round(newWeight / (heightM * heightM), 1),
                DailyWaterGoalMl = profile.DailyWaterGoalMl,
                DailyCalorieGoal = profile.DailyCalorieGoal,
                LoggedAt = now
            }, "تم تسجيل الوزن وإعادة حساب أهدافك بنجاح");
        }
        #endregion

        #region GetRangeAsync
        // سجلات الوزن في الفترة: from و to اختياريين، والنتيجة من الأقدم للأحدث
        public async Task<ApiResponse<List<WeightLogDto>>> GetRangeAsync(string userId, DateTime? from, DateTime? to)
        {
            var query = _context.WeightLogs.Where(w => w.UserId == userId);

            if (from.HasValue)
            {
                var start = UtcTime.ToUtc(from.Value);
                query = query.Where(w => w.LoggedAt >= start);
            }

            if (to.HasValue)
            {
                var end = UtcTime.ToUtc(to.Value);
                query = query.Where(w => w.LoggedAt <= end);
            }

            var logs = await query.OrderBy(w => w.LoggedAt).ToListAsync();

            return ApiResponse<List<WeightLogDto>>.Success(logs.Select(MapToDto).ToList());
        }
        #endregion

        #region UpdateAsync
        // تعديل سجل وزن موجود: بيعدّل الرقم، ولو السجل هو الأحدث بيرجع يحدّث البروفايل والأهداف
        public async Task<ApiResponse<WeightLogDto>> UpdateAsync(string userId, int id, UpdateWeightLogDto dto)
        {
            var log = await _context.WeightLogs.FirstOrDefaultAsync(w => w.UserId == userId && w.Id == id);
            if (log == null)
                return ApiResponse<WeightLogDto>.Failure("السجل غير موجود");

            log.WeightKg = dto.WeightKg!.Value;

            // لو ده أحدث سجل، البروفايل لازم يمشي معاه
            var latest = await _context.WeightLogs
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.LoggedAt)
                .FirstOrDefaultAsync();

            if (latest != null && latest.Id == log.Id)
            {
                var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
                if (profile != null)
                    await ApplyWeightToProfileAsync(profile, log.WeightKg, DateTime.UtcNow);
            }

            await _context.SaveChangesAsync();

            return ApiResponse<WeightLogDto>.Success(MapToDto(log), "تم تعديل سجل الوزن بنجاح");
        }
        #endregion

        #region DeleteAsync
        // حذف سجل وزن: ولو كان هو الأحدث، البروفايل بيرجع لآخر وزن قبله
        public async Task<ApiResponse<bool>> DeleteAsync(string userId, int id)
        {
            var log = await _context.WeightLogs.FirstOrDefaultAsync(w => w.UserId == userId && w.Id == id);
            if (log == null)
                return ApiResponse<bool>.Failure("السجل غير موجود");

            var wasLatest = !await _context.WeightLogs
                .AnyAsync(w => w.UserId == userId && w.Id != id && w.LoggedAt > log.LoggedAt);

            _context.WeightLogs.Remove(log);

            if (wasLatest)
            {
                var previous = await _context.WeightLogs
                    .Where(w => w.UserId == userId && w.Id != id)
                    .OrderByDescending(w => w.LoggedAt)
                    .FirstOrDefaultAsync();

                var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);

                // مفيش أي سجل تاني: بنسيب الوزن الحالي في البروفايل زي ما هو
                if (previous != null && profile != null)
                    await ApplyWeightToProfileAsync(profile, previous.WeightKg, DateTime.UtcNow);
            }

            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Success(true, "تم حذف سجل الوزن بنجاح");
        }
        #endregion

        #region Helpers
        // بتحدّث وزن البروفايل وأهداف المياه والسعرات، وبتعيد حساب خطة الوجبات النشطة لو موجودة
        private async Task ApplyWeightToProfileAsync(UserProfile profile, decimal weightKg, DateTime now)
        {
            profile.CurrentWeightKg = weightKg;
            profile.DailyWaterGoalMl = HealthCalculator.CalculateDailyWaterGoal(weightKg);
            profile.DailyCalorieGoal = HealthCalculator.CalculateDailyCalories(profile);
            profile.UpdateTime = now;

            var activePlan = await _context.MealPlans
                .Include(p => p.Items).ThenInclude(i => i.FoodItem)
                .FirstOrDefaultAsync(p => p.UserId == profile.UserId && p.IsActive);

            if (activePlan != null)
                MealPlanCalculator.Recalculate(activePlan, profile.DailyCalorieGoal);
        }

        // التواريخ اللي بتتقرا من الداتابيز بترجع Unspecified، فبنثبت إنها UTC عشان تطلع بـ Z في الـ JSON
        private static DateTime AsUtc(DateTime value) =>
            DateTime.SpecifyKind(value, DateTimeKind.Utc);

        private static WeightLogDto MapToDto(WeightLog log) => new()
        {
            Id = log.Id,
            WeightKg = log.WeightKg,
            RecordedAt = AsUtc(log.LoggedAt),
            LoggedAt = AsUtc(log.LoggedAt)
        };
        #endregion
    }
}
