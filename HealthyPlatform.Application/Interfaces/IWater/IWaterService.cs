using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Water;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.Interfaces.IWater
{
    public interface IWaterService
    {
        // ملخص مياه النهاردة (الهدف والمشروب والمتبقي والنسبة)
        Task<ApiResponse<WaterTodayDto>> GetTodayAsync(string userId);

        // إضافة كمية مياه، وبيرجع الملخص المحدّث
        Task<ApiResponse<WaterTodayDto>> AddWaterAsync(string userId, AddWaterDto dto);

        // حذف سجل مياه، وبيرجع الملخص المحدّث
        Task<ApiResponse<WaterTodayDto>> DeleteWaterAsync(string userId, int id);

        // جديد: إحصائيات آخر 7 أيام (المتوسط وGoals Reached والرسم الأسبوعي)
        Task<ApiResponse<WaterWeeklyDto>> GetWeeklyAsync(string userId);

    }
}
