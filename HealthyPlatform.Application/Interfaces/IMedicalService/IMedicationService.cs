using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Medical.Medications;

namespace HealthyPlatform.Application.Interfaces.IMedicalService
{
    // العقد: الأدوية والجرعات
    public interface IMedicationService
    {
        Task<ApiResponse<List<MedicationDto>>> GetAllAsync(string userId);

        Task<ApiResponse<MedicationDto>> CreateAsync(string userId, SaveMedicationDto dto);

        Task<ApiResponse<MedicationDto>> UpdateAsync(string userId, int id, SaveMedicationDto dto);

        Task<ApiResponse<string>> DeleteAsync(string userId, int id);

        // تعليم جرعة إنها اتاخدت
        Task<ApiResponse<MedicationDto>> LogDoseAsync(string userId, int id, LogDoseDto dto);
    }
}
