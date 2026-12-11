using HealthyPlatform.Application.DTOs.Medical.BloodPressure;
using HealthyPlatform.Application.DTOs.Medical.BloodSugar;

namespace HealthyPlatform.Application.DTOs.Medical
{
    // ملخص شاشة "صحتك النهاردة": هل فيه قراءة ضغط/سكر النهاردة، وآخر قراءة لكل واحد
    public class MedicalTodayDto
    {
        public bool HasPressureToday { get; set; }
        public bool HasSugarToday { get; set; }

        // آخر قراءة (مش بالضرورة النهاردة)، وnull لو المستخدم لسه مسجلش حاجة
        public BloodPressureDto? LastPressure { get; set; }
        public BloodSugarDto? LastSugar { get; set; }
    }
}
