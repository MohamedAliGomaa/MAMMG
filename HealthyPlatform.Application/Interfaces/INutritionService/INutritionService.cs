using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Nutrition;

namespace HealthyPlatform.Application.Interfaces;

// العقد: الفنكشنز اللي الـ Controller يقدر ينادي عليها
public interface INutritionService
{
    // توليد خطة وجبات جديدة للمستخدم
    Task<ApiResponse<MealPlanDto>> GenerateMealPlanAsync(string userId, GenerateMealPlanDto dto);
    // جلب الخطة النشطة الحالية للمستخدم بملخصها
    Task<ApiResponse<MealPlanDto>> GetCurrentMealPlanAsync(string userId);

    // تعليم صنف في الخطة الحالية إنه اتاكل (أو إلغاء العلامة)، وبيرجع الخطة بعد التحديث
    Task<ApiResponse<MealPlanDto>> SetItemEatenAsync(string userId, int itemId, bool isEaten);
}