using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Water;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.Interfaces.IWater
{
    public interface IWaterService
    {
        // ملخص مياه النهاردة (الهدف والمشروب والمتبقي والنسبة)
        Task<ApiResponse<WaterTodayDto>> GetTodayAsync(string userId);

        // إضافة كمية مياه: بيرجع السجل اللي اتسجل (برقمه) + الملخص المحدّث
        Task<ApiResponse<AddWaterResultDto>> AddWaterAsync(string userId, AddWaterDto dto);

        // تعديل سجل مياه موجود: بيرجع السجل بعد التعديل + الملخص المحدّث
        Task<ApiResponse<AddWaterResultDto>> UpdateWaterAsync(string userId, int id, UpdateWaterDto dto);

        // حذف سجل مياه، وبيرجع الملخص المحدّث
        Task<ApiResponse<WaterTodayDto>> DeleteWaterAsync(string userId, int id);

        // إحصائيات آخر 7 أيام (المتوسط وGoals Reached والرسم الأسبوعي)
        Task<ApiResponse<WaterWeeklyDto>> GetWeeklyAsync(string userId);
    }
}
