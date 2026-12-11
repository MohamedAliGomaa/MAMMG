namespace HealthyPlatform.Application.DTOs.Medical.BloodPressure
{
    // قراءة ضغط واحدة في الرد
    public class BloodPressureDto
    {
        public int Id { get; set; }
        public int Systolic { get; set; }
        public int Diastolic { get; set; }
        public int? Pulse { get; set; }
        public DateTime MeasuredAt { get; set; }
        public string? Note { get; set; }
    }
}
