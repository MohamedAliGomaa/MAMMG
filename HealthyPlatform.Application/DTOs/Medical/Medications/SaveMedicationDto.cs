using System.ComponentModel.DataAnnotations;

namespace HealthyPlatform.Application.DTOs.Medical.Medications
{
    // اللي الفرونت بيبعته لإضافة أو تعديل دواء
    public class SaveMedicationDto
    {
        [Required(ErrorMessage = "اسم الدواء مطلوب")]
        [MaxLength(150, ErrorMessage = "اسم الدواء أطول من المسموح")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "الجرعة مطلوبة")]
        [MaxLength(100, ErrorMessage = "الجرعة أطول من المسموح")]
        public string Dose { get; set; } = string.Empty;

        // المواعيد بصيغة "HH:MM" زي "08:00"
        [Required(ErrorMessage = "مواعيد الجرعات مطلوبة")]
        [MinLength(1, ErrorMessage = "لازم موعد واحد على الأقل")]
        [MaxLength(20, ErrorMessage = "عدد المواعيد أكبر من المسموح")]
        public List<string> Times { get; set; } = new();

        [MaxLength(500, ErrorMessage = "الملاحظة أطول من المسموح")]
        public string? Note { get; set; }

        public bool Remind { get; set; }
    }
}
