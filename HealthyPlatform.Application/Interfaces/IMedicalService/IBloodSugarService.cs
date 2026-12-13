using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Medical.BloodSugar;

namespace HealthyPlatform.Application.Interfaces.IMedicalService
{
    // العقد: قراءات السكر
    public interface IBloodSugarService
    {
        Task<ApiResponse<BloodSugarDto>> LogAsync(string userId, LogBloodSugarDto dto);

        Task<ApiResponse<List<BloodSugarDto>>> GetRangeAsync(string userId, DateTime? from, DateTime? to);

        Task<ApiResponse<BloodSugarDto?>> GetLatestAsync(string userId);

        // حذف قراءة: لازم تكون بتاعة نفس المستخدم
        Task<ApiResponse<bool>> DeleteAsync(string userId, int id);
    }
}
