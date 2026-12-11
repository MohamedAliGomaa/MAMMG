namespace HealthyPlatform.Application.DTOs.Nutrition
{
    /// <summary>أكلة في نتيجة البحث (GET /api/FoodSearch/foods).</summary>
    public record FoodItemDto(
      int Id,
      string Name,
      string Category,
      double CaloriesPer100g,
      double ProteinPer100g,
      double CarbsPer100g,
      double FatPer100g,
      string? NameAr = null
    );
}
