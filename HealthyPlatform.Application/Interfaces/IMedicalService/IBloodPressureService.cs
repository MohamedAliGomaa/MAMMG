using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Medical.BloodPressure;

namespace HealthyPlatform.Application.Interfaces.IMedicalService
{
    // العقد: قراءات الضغط
    public interface IBloodPressureService
    {
        // تسجيل قراءة جديدة
        Task<ApiResponse<BloodPressureDto>> LogAsync(string userId, LogBloodPressureDto dto);

        // قراءات الفترة من from لـ to (الطرفين اختياريين)
        Task<ApiResponse<List<BloodPressureDto>>> GetRangeAsync(string userId, DateTime? from, DateTime? to);

        // آخر قراءة للمستخدم، وnull لو مفيش
        Task<ApiResponse<BloodPressureDto?>> GetLatestAsync(string userId);

        // حذف قراءة: لازم تكون بتاعة نفس المستخدم
        Task<ApiResponse<bool>> DeleteAsync(string userId, int id);
    }
}
