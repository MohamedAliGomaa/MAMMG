namespace HealthyPlatform.Application.DTOs.Nutrition.FoodLog
{
    // سطر في سجل الأكل في الرد
    public class FoodLogDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Meal { get; set; } = string.Empty;
        public int? FoodId { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Grams { get; set; }
        public double Calories { get; set; }
    }
}
