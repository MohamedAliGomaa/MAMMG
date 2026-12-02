using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Profile;
using HealthyPlatform.Application.Interfaces;
using HealthyPlatform.Domain.Entities;
using HealthyPlatform.Domain.Enums;
using HealthyPlatform.Infrastructure.Identity;
using HealthyPlatform.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using HealthyPlatform.Application.Interfaces.IBlobStorageService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Infrastructure.Services
{
    public class ProfileService : IProfileService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;   
        private readonly IBlobStorageService _blobStorageService;
        
        public ProfileService(ApplicationDbContext context  , UserManager<ApplicationUser> userManager , IBlobStorageService blobStorageService)
        {
            _context = context; 
            _userManager = userManager; 
            _blobStorageService = blobStorageService;   
        }


        #region GetProfileAsync
        public async Task<ApiResponse<UserProfileDto>>GetProfileAsync(string userId)
        {

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return ApiResponse<UserProfileDto>.Failure("المستخدم غير موجود");
            }

            var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
            if (profile == null)
            {
                return ApiResponse<UserProfileDto>.Failure("لم يتم اكمال بيانات الملف الشخصى بعد ");
            }

            var dto = MapToDto(user , profile);
            return ApiResponse<UserProfileDto>.Success(dto);    
        }
        #endregion


        #region UpdateProfileAsync
        public async Task<ApiResponse<UserProfileDto>> UpdateProfileAsync(string userId, UpdateProfileDto dto)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return ApiResponse<UserProfileDto>.Failure("المستخدم غير موجود");

            var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
            if (profile == null)
                return ApiResponse<UserProfileDto>.Failure("الملف الشخصي غير موجود");

            if (profile.BirthDate == default)
                return ApiResponse<UserProfileDto>.Failure("تاريخ الميلاد غير مسجل، برجاء التواصل مع الدعم");

            // ===== مكان التحقق من منطقية الهدف =====
            var goal = dto.Goal!.Value;
            var currentWeight = dto.CurrentWeightKg!.Value;
            var targetWeight = dto.TargetWeightKg!.Value;

            if (goal == Goal.WeightLoss && targetWeight >= currentWeight)
                return ApiResponse<UserProfileDto>.Failure("لهدف التخسيس، الوزن المستهدف لازم يكون أقل من الوزن الحالي");

            if (goal == Goal.WeightGain && targetWeight <= currentWeight)
                return ApiResponse<UserProfileDto>.Failure("لهدف زيادة الوزن، الوزن المستهدف لازم يكون أكبر من الوزن الحالي");
            // =======================================

            profile.Gender = dto.Gender!.Value;
            profile.HeighCm = dto.HeightCm!.Value;
            profile.CurrentWeightKg = currentWeight;
            profile.TargetWeighKg = targetWeight;
            profile.ActivityLevel = dto.ActivityLevel!.Value;
            profile.Goal = goal;

            profile.DailyWaterGoalMl = HealthCalculator.CalculateDailyWaterGoal(currentWeight);
            profile.DailyCalorieGoal = HealthCalculator.CalculateDailyCalories(profile);

            // ===== جديد: إعادة حساب خطة الوجبات النشطة (لو موجودة) =====
            // تغيير الهدف أو النشاط أو الطول بيغير السعرات، فلازم الجرامات تتحدث معاها
            var activePlan = await _context.MealPlans
                .Include(p => p.Items).ThenInclude(i => i.FoodItem)
                .FirstOrDefaultAsync(p => p.UserId == userId && p.IsActive);

            if (activePlan != null)
                MealPlanCalculator.Recalculate(activePlan, profile.DailyCalorieGoal);
            // ============================================================

            profile.UpdateTime = DateTime.UtcNow;

            // حفظ واحد: البروفايل والخطة يتسجلوا مع بعض
            await _context.SaveChangesAsync();

            return ApiResponse<UserProfileDto>.Success(MapToDto(user, profile), "تم تحديث بيانات البروفايل بنجاح");
        }
        #endregion


        #region MapToDto
        private static UserProfileDto MapToDto(ApplicationUser user , UserProfile profile )
        {
            return new UserProfileDto
            {
                FullName = user.FulllName,
                Email = user.Email!,
                ImageUrl = profile.ImageUrl,    
                BirthDate = profile.BirthDate,
                Age = HealthCalculator.CalculateAge(profile.BirthDate),
                Gender = profile.Gender.ToString(), 
                HeightCm = profile.HeighCm , 
                TargetWeightKg = profile.TargetWeighKg,
                CurrentWeightKg = profile.CurrentWeightKg,
                ActivityLevel = profile.ActivityLevel.ToString(),
                Goal = profile.Goal.ToString(),    
                DailyWaterGoalMl = profile.DailyWaterGoalMl, //   هدف شرب المياه اليومية    
                DailyCalorieGoal = profile.DailyCalorieGoal, //   هدف السعرات الحرارية اليومية 
            }; 
        }
        #endregion


        #region UploadProfileImageAsync
        public async Task<ApiResponse<UserProfileDto>> UploadProfileImageAsync(string userId , Stream imageStream , string fileName,string contentType)
        {

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return ApiResponse<UserProfileDto>.Failure("المستخدم غير موجود ");
            }

            var profile = await _context.UserProfiles
                .FirstOrDefaultAsync(p => p.UserId == userId);
            if (profile == null)
                return ApiResponse<UserProfileDto>.Failure("الملف الشخصى غير موجود");

            var imageUrl = await _blobStorageService.UploadImageAsync(imageStream, fileName, contentType);

            profile.ImageUrl = imageUrl;    

            profile.UpdateTime = DateTime.UtcNow;       

            await _context.SaveChangesAsync();

            return ApiResponse<UserProfileDto>.Success(MapToDto(user, profile), "تم رفع صورة الملف الشخصى بنجاح");

        }
        #endregion

        #region DeleteProfileImageAsync
        public async Task<ApiResponse<UserProfileDto>> DeleteProfileImageAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return ApiResponse<UserProfileDto>.Failure("المستخدم غير موجود");

            var profile =await  _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
            if (profile == null)
                return ApiResponse<UserProfileDto>.Failure("الملف الشخصى غير موجود");

            if (string.IsNullOrEmpty(profile.ImageUrl))
                return ApiResponse<UserProfileDto>.Failure("لا توجد صورة لحذفها ");
            
            var uri = new Uri(profile.ImageUrl);
            var fileName = Path.GetFileName(uri.AbsolutePath);

            await _blobStorageService.DeleteImageAsync(fileName);

            profile.ImageUrl = null;    
            profile.UpdateTime = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return ApiResponse<UserProfileDto>.Success(MapToDto(user, profile), "تم حذف صورة البروفايل بنجاح");

        }

        #endregion



    }
}
