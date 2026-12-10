using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Sleep;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.Interfaces.ISleep
{
    public interface ISleepService
    {
        // ملخص النوم: الكروت التلاتة وSleep Goal Progress
        Task<ApiResponse<SleepSummaryDto>> GetSummaryAsync(string userId);

        // حفظ سجل نوم جديد، وبيرجع السجل بالمدة اللي السيرفر حسبها
        Task<ApiResponse<SleepLogDto>> LogSleepAsync(string userId, LogSleepDto dto);

        // جديد: إحصائيات آخر 7 أيام (Weekly average والأعمدة السبعة)
        Task<ApiResponse<SleepWeeklyDto>> GetWeeklyAsync(string userId);

        // جديد: كل سجلات المستخدم (جدول Sleep History)، الأحدث الأول
        Task<ApiResponse<List<SleepLogDto>>> GetAllAsync(string userId);

        // جديد: تعديل سجل موجود (زرار Edit)
        Task<ApiResponse<SleepLogDto>> UpdateSleepAsync(string userId, int id, LogSleepDto dto);

        // جديد: حذف سجل (زرار Delete)
        Task<ApiResponse<bool>> DeleteSleepAsync(string userId, int id);

        // جديد: آخر نومة (النهاردة أو امبارح) ونسبتها من الهدف: كارت Sleep وSleep Well
        Task<ApiResponse<SleepLatestDto>> GetLatestAsync(string userId);


    }
}
