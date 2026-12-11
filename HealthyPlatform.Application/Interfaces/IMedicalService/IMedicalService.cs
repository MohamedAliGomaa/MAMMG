using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Medical;

namespace HealthyPlatform.Application.Interfaces.IMedicalService
{
    // العقد: ملخص الصحة النهاردة
    public interface IMedicalService
    {
        // هل فيه ضغط/سكر النهاردة + آخر قراءة لكل واحد
        Task<ApiResponse<MedicalTodayDto>> GetTodayAsync(string userId);
    }
}
