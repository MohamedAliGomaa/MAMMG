using System.ComponentModel.DataAnnotations;

namespace HealthyPlatform.Application.DTOs.Medical.BloodSugar
{
    // اللي الفرونت بيبعته لما المستخدم يسجل قراءة سكر
    public class LogBloodSugarDto
    {
        [Required(ErrorMessage = "قيمة السكر مطلوبة")]
        [Range(0.1, 1000, ErrorMessage = "قيمة السكر غير منطقية")]
        public decimal? Value { get; set; }

        // الوحدة: mg/dL أو mmol/L
        [Required(ErrorMessage = "وحدة القياس مطلوبة")]
        [RegularExpression("^(mg/dL|mmol/L)$", ErrorMessage = "وحدة القياس لازم تكون mg/dL أو mmol/L")]
        public string Unit { get; set; } = string.Empty;

        // نوع القياس: fasting أو afterMeal أو random
        [Required(ErrorMessage = "نوع القياس مطلوب")]
        [RegularExpression("^(fasting|afterMeal|random)$", ErrorMessage = "نوع القياس لازم يكون fasting أو afterMeal أو random")]
        public string Context { get; set; } = string.Empty;

        [Required(ErrorMessage = "وقت القياس مطلوب")]
        public DateTime? MeasuredAt { get; set; }

        [MaxLength(500, ErrorMessage = "الملاحظة أطول من المسموح")]
        public string? Note { get; set; }
    }
}
