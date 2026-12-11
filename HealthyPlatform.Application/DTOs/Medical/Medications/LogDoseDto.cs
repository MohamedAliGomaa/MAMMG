using System.ComponentModel.DataAnnotations;

namespace HealthyPlatform.Application.DTOs.Medical.Medications
{
    // اللي الفرونت بيبعته لما المستخدم يعلّم إنه خد جرعة
    public class LogDoseDto
    {
        // اليوم اللي الجرعة بتاعته (yyyy-MM-dd)
        [Required(ErrorMessage = "تاريخ الجرعة مطلوب")]
        public DateTime? Date { get; set; }

        // الموعد بصيغة "HH:MM"
        [Required(ErrorMessage = "موعد الجرعة مطلوب")]
        [RegularExpression("^([01][0-9]|2[0-3]):[0-5][0-9]$", ErrorMessage = "الموعد لازم يكون بصيغة HH:MM")]
        public string Time { get; set; } = string.Empty;
    }
}
