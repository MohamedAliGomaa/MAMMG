using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Nutrition.FoodLog;

namespace HealthyPlatform.Application.Interfaces
{
    // العقد: سجل الأكل اليومي
    public interface IFoodLogService
    {
        Task<ApiResponse<List<FoodLogDto>>> GetRangeAsync(string userId, DateTime? from, DateTime? to);

        Task<ApiResponse<FoodLogDto>> LogAsync(string userId, LogFoodLogDto dto);

        // حذف سجل أكل بالرقم: المستخدم يحذف سجله هو بس
        Task<ApiResponse<bool>> DeleteAsync(string userId, int id);
    }
}
