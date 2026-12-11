
using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Profile;
using HealthyPlatform.Application.Interfaces;
using HealthyPlatform.Domain.Entities;
using HealthyPlatform.Domain.Enums;
using HealthyPlatform.Infrastructure.Identity;
using HealthyPlatform.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HealthyPlatform.Infrastructure.Services
{
    public class ProfileService : IProfileService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProfileService(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        #region GetProfileAsync
        public async Task<ApiResponse<UserProfileDto>> GetProfileAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return ApiResponse<UserProfileDto>.Failure("المستخدم غير موجود");
            }

            var profile = await _context.UserProfiles
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null)
            {
                return ApiResponse<UserProfileDto>.Failure("لم يتم اكمال بيانات الملف الشخصى بعد ");
            }

            var dto = MapToDto(user, profile);
            return ApiResponse<UserProfileDto>.Success(dto);
        }
        #endregion

        #region UpdateProfileAsync
        public async Task<ApiResponse<UserProfileDto>> UpdateProfileAsync(string userId, UpdateProfileDto dto)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return ApiResponse<UserProfileDto>.Failure("المستخدم غير موجود");

            var profile = await _context.UserProfiles
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null)
                return ApiResponse<UserProfileDto>.Failure("الملف الشخصي غير موجود");

            if (profile.BirthDate == default)
                return ApiResponse<UserProfileDto>.Failure("تاريخ الميلاد غير مسجل، برجاء التواصل مع الدعم");

            // التحقق من منطقية الهدف
            var goal = dto.Goal!.Value;
            var currentWeight = dto.CurrentWeightKg!.Value;
            var targetWeight = dto.TargetWeightKg!.Value;

            if (goal == Goal.WeightLoss && targetWeight >= currentWeight)
                return ApiResponse<UserProfileDto>.Failure("لهدف التخسيس، الوزن المستهدف لازم يكون أقل من الوزن الحالي");

            if (goal == Goal.WeightGain && targetWeight <= currentWeight)
                return ApiResponse<UserProfileDto>.Failure("لهدف زيادة الوزن، الوزن المستهدف لازم يكون أكبر من الوزن الحالي");

            profile.Gender = dto.Gender!.Value;
            profile.HeighCm = dto.HeightCm!.Value;
            profile.CurrentWeightKg = currentWeight;
            profile.TargetWeighKg = targetWeight;
            profile.ActivityLevel = dto.ActivityLevel!.Value;
            profile.Goal = goal;

            profile.DailyWaterGoalMl = HealthCalculator.CalculateDailyWaterGoal(currentWeight);
            profile.DailyCalorieGoal = HealthCalculator.CalculateDailyCalories(profile);

            // إعادة حساب خطة الوجبات النشطة لو موجودة
            var activePlan = await _context.MealPlans
                .Include(p => p.Items)
                .ThenInclude(i => i.FoodItem)
                .FirstOrDefaultAsync(p => p.UserId == userId && p.IsActive);

            if (activePlan != null)
                MealPlanCalculator.Recalculate(activePlan, profile.DailyCalorieGoal);

            profile.UpdateTime = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return ApiResponse<UserProfileDto>.Success(
                MapToDto(user, profile),
                "تم تحديث بيانات البروفايل بنجاح");
        }
        #endregion

        #region MapToDto
        private static UserProfileDto MapToDto(ApplicationUser user, UserProfile profile)
        {
            // الاسم متخزن كامل، فبنقسمه: أول كلمة اسمها الأول، والباقي اسم العائلة
            var fullName = (user.FulllName ?? string.Empty).Trim();
            var spaceIndex = fullName.IndexOf(' ');
            var firstName = spaceIndex > 0 ? fullName[..spaceIndex] : fullName;
            var lastName = spaceIndex > 0 ? fullName[(spaceIndex + 1)..].Trim() : string.Empty;

            return new UserProfileDto
            {
                FullName = fullName,
                FirstName = firstName,
                LastName = lastName,
                Email = user.Email!,
                PhoneNumber = user.PhoneNumber,
                DateOfBirth = profile.BirthDate,
                ImageUrl = profile.ImageUrl,
                BirthDate = profile.BirthDate,
                Age = HealthCalculator.CalculateAge(profile.BirthDate),
                Gender = profile.Gender.ToString(),
                HeightCm = profile.HeighCm,
                TargetWeightKg = profile.TargetWeighKg,
                CurrentWeightKg = profile.CurrentWeightKg,
                ActivityLevel = profile.ActivityLevel.ToString(),
                Goal = profile.Goal.ToString(),
                DailyWaterGoalMl = profile.DailyWaterGoalMl,
                DailyCalorieGoal = profile.DailyCalorieGoal
            };
        }
        #endregion
    }
}
