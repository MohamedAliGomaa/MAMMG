namespace HealthyPlatform.Application.DTOs.Medical.Medications
{
    // دواء في الرد
    public class MedicationDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Dose { get; set; } = string.Empty;
        public List<string> Times { get; set; } = new();
        public string? Note { get; set; }
        public bool Remind { get; set; }
    }
}
