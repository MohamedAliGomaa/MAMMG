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
        // حالة الكارديو النهاردة: إجمالي اليوم من كل جلساته (Done ولا لأ والمدة)
        Task<ApiResponse<CardioTodayDto>> GetTodayAsync(string userId);

        // تعليم Done من الداشبورد القديم: بيستبدل جلسات النهاردة بجلسة واحدة، وبيرجع الحالة المحدّثة
        Task<ApiResponse<CardioTodayDto>> SaveTodayAsync(string userId, LogCardioDto dto);

        // شيل علامة Done: بيمسح كل جلسات النهاردة، وبيرجع الحالة المحدّثة
        Task<ApiResponse<CardioTodayDto>> ClearTodayAsync(string userId);

        // إحصائيات آخر 7 أيام (عمود الكارديو في Weekly Activity وCardio total)
        Task<ApiResponse<CardioWeeklyDto>> GetWeeklyAsync(string userId);

        // سجل الجلسات في فترة (from و to اختياريين) - من الأقدم للأحدث
        Task<ApiResponse<List<CardioHistoryDto>>> GetHistoryAsync(string userId, DateTime? from, DateTime? to);

        // تسجيل جلسة كارديو جديدة، وبيرجع الجلسة برقمها
        Task<ApiResponse<CardioSessionDto>> CreateSessionAsync(string userId, CreateCardioSessionDto dto);

        // كل جلسات المستخدم في فترة (from و to اختياريين، على تاريخ اليوم بتوقيت مصر) - من الأقدم للأحدث
        Task<ApiResponse<List<CardioSessionDto>>> GetSessionsAsync(string userId, DateTime? from, DateTime? to);

        // تعديل جلسة موجودة (بس لصاحبها)
        Task<ApiResponse<CardioSessionDto>> UpdateSessionAsync(string userId, int id, CreateCardioSessionDto dto);

        // حذف جلسة موجودة (بس لصاحبها)، وبيرجع الجلسة اللي اتمسحت
        Task<ApiResponse<CardioSessionDto>> DeleteSessionAsync(string userId, int id);
    }
}
