using System.ComponentModel.DataAnnotations;

namespace HealthyPlatform.Application.DTOs.Medical.BloodPressure
{
    // اللي الفرونت بيبعته لما المستخدم يسجل قراءة ضغط
    public class LogBloodPressureDto
    {
        [Required(ErrorMessage = "الضغط الانقباضي مطلوب")]
        [Range(50, 300, ErrorMessage = "الضغط الانقباضي لازم يكون بين 50 و300")]
        public int? Systolic { get; set; }

        [Required(ErrorMessage = "الضغط الانبساطي مطلوب")]
        [Range(30, 200, ErrorMessage = "الضغط الانبساطي لازم يكون بين 30 و200")]
        public int? Diastolic { get; set; }

        // النبض اختياري
        [Range(20, 250, ErrorMessage = "النبض لازم يكون بين 20 و250")]
        public int? Pulse { get; set; }

        [Required(ErrorMessage = "وقت القياس مطلوب")]
        public DateTime? MeasuredAt { get; set; }

        [MaxLength(500, ErrorMessage = "الملاحظة أطول من المسموح")]
        public string? Note { get; set; }
    }
}
