using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Medical.MedicalHistory;

namespace HealthyPlatform.Application.Interfaces.IMedicalService
{
    // العقد: التاريخ المرضي (صف واحد لكل مستخدم)
    public interface IMedicalHistoryService
    {
        Task<ApiResponse<MedicalHistoryDto>> GetAsync(string userId);

        // بيستبدل القوايم كلها ويرجع النسخة المحدّثة
        Task<ApiResponse<MedicalHistoryDto>> SaveAsync(string userId, UpdateMedicalHistoryDto dto);
    }
}
