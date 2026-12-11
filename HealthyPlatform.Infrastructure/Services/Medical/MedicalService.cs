using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Medical;
using HealthyPlatform.Application.Interfaces.IMedicalService;

namespace HealthyPlatform.Infrastructure.Services.Medical
{
    public class MedicalService : IMedicalService
    {
        private readonly IBloodPressureService _bloodPressureService;
        private readonly IBloodSugarService _bloodSugarService;

        public MedicalService(IBloodPressureService bloodPressureService, IBloodSugarService bloodSugarService)
        {
            _bloodPressureService = bloodPressureService;
            _bloodSugarService = bloodSugarService;
        }

        #region GetTodayAsync
        // بيرجع هل فيه قراءة ضغط/سكر النهاردة (بتوقيت مصر) + آخر قراءة لكل واحد
        public async Task<ApiResponse<MedicalTodayDto>> GetTodayAsync(string userId)
        {
            // حدود النهاردة بتوقيت مصر محوّلة لـ UTC، عشان نقارن بيها مع MeasuredAt
            var (startUtc, endUtc) = EgyptTime.DayRangeUtc(EgyptTime.TodayLocal());

            var pressureToday = await _bloodPressureService.GetRangeAsync(userId, startUtc, endUtc);
            var sugarToday = await _bloodSugarService.GetRangeAsync(userId, startUtc, endUtc);

            var lastPressure = await _bloodPressureService.GetLatestAsync(userId);
            var lastSugar = await _bloodSugarService.GetLatestAsync(userId);

            return ApiResponse<MedicalTodayDto>.Success(new MedicalTodayDto
            {
                HasPressureToday = pressureToday.Data != null && pressureToday.Data.Count > 0,
                HasSugarToday = sugarToday.Data != null && sugarToday.Data.Count > 0,
                LastPressure = lastPressure.Data,
                LastSugar = lastSugar.Data
            });
        }
        #endregion
    }
}
