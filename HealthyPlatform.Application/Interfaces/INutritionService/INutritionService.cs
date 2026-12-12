using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Nutrition;
using System;
using System.Collections.Generic;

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

    // سعرات آخر 7 أيام (Weekly Calories) للداشبورد
    Task<ApiResponse<NutritionWeeklyDto>> GetWeeklyCaloriesAsync(string userId);

    // ملخص أكل النهاردة (Calories وMacronutrients وToday's Meals) للداشبورد
    Task<ApiResponse<NutritionTodayDto>> GetTodaySummaryAsync(string userId);

    // تسجيل وجبة من جدول الأكلات (POST /api/nutrition/entries)
    Task<ApiResponse<NutritionEntryResultDto>> LogEntryAsync(string userId, LogNutritionEntryDto dto);

    // سجلات الأكل في يوم معين (GET /api/nutrition/entries?date=)
    Task<ApiResponse<List<NutritionEntryResultDto>>> GetEntriesAsync(string userId, DateTime? date);

    // حذف سجل أكل (DELETE /api/nutrition/entries/{id})
    Task<ApiResponse<bool>> DeleteEntryAsync(string userId, int id);
}
