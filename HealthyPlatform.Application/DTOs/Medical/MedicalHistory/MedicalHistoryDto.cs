namespace HealthyPlatform.Application.DTOs.Medical.MedicalHistory
{
    // التاريخ المرضي في الرد
    public class MedicalHistoryDto
    {
        public List<string> Allergies { get; set; } = new();
        public List<string> Conditions { get; set; } = new();
        public List<string> Surgeries { get; set; } = new();
        public List<string> Family { get; set; } = new();
    }
}
