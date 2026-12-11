using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Nutrition.Weight;
using HealthyPlatform.Application.Interfaces;
using HealthyPlatform.Domain.Entities;
using HealthyPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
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
            profile.CurrentWeightKg = newWeight;
            profile.DailyWaterGoalMl = HealthCalculator.CalculateDailyWaterGoal(newWeight);
            profile.DailyCalorieGoal = HealthCalculator.CalculateDailyCalories(profile);
            profile.UpdateTime = now;

            // 3. جديد: لو المستخدم عنده خطة وجبات نشطة، نعيد حساب جراماتها بالسعرات الجديدة
            //    (Include عشان نجيب الأصناف والأكلات اللي جواها)
            var activePlan = await _context.MealPlans
                .Include(p => p.Items).ThenInclude(i => i.FoodItem)
                .FirstOrDefaultAsync(p => p.UserId == userId && p.IsActive);

            if (activePlan != null)
                MealPlanCalculator.Recalculate(activePlan, profile.DailyCalorieGoal);

            // حفظ واحد للتلاتة: يا كلهم يتسجلوا يا ولا واحد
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

            return ApiResponse<List<WeightLogDto>>.Success(logs.Select(w => new WeightLogDto
            {
                Id = w.Id,
                WeightKg = w.WeightKg,
                LoggedAt = w.LoggedAt
            }).ToList());
        }
        #endregion
    }
}
