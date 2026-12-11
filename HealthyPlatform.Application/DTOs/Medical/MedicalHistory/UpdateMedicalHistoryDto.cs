using System.ComponentModel.DataAnnotations;

namespace HealthyPlatform.Application.DTOs.Medical.MedicalHistory
{
    // اللي الفرونت بيبعته لتحديث التاريخ المرضي (بيستبدل القوايم كلها)
    public class UpdateMedicalHistoryDto
    {
        [MaxLength(50, ErrorMessage = "عدد عناصر الحساسية أكبر من المسموح")]
        public List<string> Allergies { get; set; } = new();

        [MaxLength(50, ErrorMessage = "عدد عناصر الأمراض أكبر من المسموح")]
        public List<string> Conditions { get; set; } = new();

        [MaxLength(50, ErrorMessage = "عدد عناصر العمليات أكبر من المسموح")]
        public List<string> Surgeries { get; set; } = new();

        [MaxLength(50, ErrorMessage = "عدد عناصر التاريخ العائلي أكبر من المسموح")]
        public List<string> Family { get; set; } = new();
    }
}
