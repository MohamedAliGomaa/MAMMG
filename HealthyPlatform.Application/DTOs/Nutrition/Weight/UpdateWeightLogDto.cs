using System.ComponentModel.DataAnnotations;

namespace HealthyPlatform.Application.DTOs.Nutrition.Weight
{
    /// <summary>بودي PUT /api/weight/{id}.</summary>
    public class UpdateWeightLogDto
    {
        [Required(ErrorMessage = "الوزن مطلوب")]
        [Range(30, 300, ErrorMessage = "الوزن لازم يكون بين 30 و300 كجم")]
        public decimal? WeightKg { get; set; }
    }
}
