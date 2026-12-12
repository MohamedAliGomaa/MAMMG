using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Medical.Medications;

namespace HealthyPlatform.Application.Interfaces.IMedicalService
{
    // العقد: الأدوية والجرعات
    public interface IMedicationService
    {
        // يوم واحد بس هو اللي بيتجاب مع كل دواء (takenDoses)، والنهاردة لو مش محدد
        Task<ApiResponse<List<MedicationDto>>> GetAllAsync(string userId, DateTime? date = null);

        Task<ApiResponse<MedicationDto>> CreateAsync(string userId, SaveMedicationDto dto);

        Task<ApiResponse<MedicationDto>> UpdateAsync(string userId, int id, SaveMedicationDto dto);

        Task<ApiResponse<string>> DeleteAsync(string userId, int id);

        // تعليم جرعة إنها اتاخدت
        Task<ApiResponse<MedicationDto>> LogDoseAsync(string userId, int id, LogDoseDto dto);

        // إلغاء تعليم جرعة (حذف صف الجرعة) عشان العميل يقدر يشيل العلامة
        Task<ApiResponse<MedicationDto>> DeleteDoseAsync(string userId, int id, int doseId);

        // الجرعات اللي اتاخدت في فترة (from و to اختياريين، والنهاردة لو الاتنين مش مبعوتين)
        Task<ApiResponse<List<MedicationDoseDto>>> GetDosesAsync(string userId, int id, DateTime? from, DateTime? to);
    }
}
