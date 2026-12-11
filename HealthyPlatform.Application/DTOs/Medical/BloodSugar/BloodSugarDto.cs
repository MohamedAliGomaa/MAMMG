namespace HealthyPlatform.Application.DTOs.Medical.BloodSugar
{
    // قراءة سكر واحدة في الرد
    public class BloodSugarDto
    {
        public int Id { get; set; }
        public decimal Value { get; set; }
        public string Unit { get; set; } = string.Empty;
        public string Context { get; set; } = string.Empty;
        public DateTime MeasuredAt { get; set; }
        public string? Note { get; set; }
    }
}
