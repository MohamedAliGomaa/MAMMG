using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Cardio;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.Interfaces.ICardioService
{
    // العقد: الفنكشنز اللي الـ Controller يقدر ينادي عليها
    public interface ICardioService
    {
        // حالة الكارديو النهاردة (Done ولا لأ والمدة)
        Task<ApiResponse<CardioTodayDto>> GetTodayAsync(string userId);

        // تعليم Done: بينشئ جلسة النهاردة أو بيعدّل مدتها لو موجودة، وبيرجع الحالة المحدّثة
        Task<ApiResponse<CardioTodayDto>> SaveTodayAsync(string userId, LogCardioDto dto);

        // شيل علامة Done: بيمسح جلسة النهاردة، وبيرجع الحالة المحدّثة
        Task<ApiResponse<CardioTodayDto>> ClearTodayAsync(string userId);

        // إحصائيات آخر 7 أيام (عمود الكارديو في Weekly Activity وCardio total)
        Task<ApiResponse<CardioWeeklyDto>> GetWeeklyAsync(string userId);

        // سجل الجلسات في فترة (from و to اختياريين) - من الأقدم للأحدث
        Task<ApiResponse<List<CardioHistoryDto>>> GetHistoryAsync(string userId, DateTime? from, DateTime? to);
    }
}
