namespace HealthyPlatform.Application.DTOs.Nutrition.Weight
{
    // سجل وزن واحد في الرد (لـ GET /api/weight?from=&to=)
    public class WeightLogDto
    {
        public int Id { get; set; }
        public decimal WeightKg { get; set; }
        public DateTime LoggedAt { get; set; }
    }
}
