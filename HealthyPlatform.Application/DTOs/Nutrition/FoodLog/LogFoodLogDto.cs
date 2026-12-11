using System.ComponentModel.DataAnnotations;

namespace HealthyPlatform.Application.DTOs.Nutrition.FoodLog
{
    // اللي الفرونت بيبعته لما المستخدم يسجل أكلة من بره الخطة
    public class LogFoodLogDto
    {
        // تاريخ اليوم (yyyy-MM-dd)، والسيرفر بيستخدمه زي ما هو
        [Required(ErrorMessage = "تاريخ اليوم مطلوب")]
        public DateTime? Date { get; set; }

        // الوجبة: breakfast أو lunch أو snack أو dinner
        [Required(ErrorMessage = "الوجبة مطلوبة")]
        [RegularExpression("^(breakfast|lunch|snack|dinner)$", ErrorMessage = "الوجبة لازم تكون breakfast أو lunch أو snack أو dinner")]
        public string Meal { get; set; } = string.Empty;

        // الصنف من جدول FoodItems (اختياري)
        public int? FoodId { get; set; }

        [Required(ErrorMessage = "اسم الأكلة مطلوب")]
        [MaxLength(150, ErrorMessage = "اسم الأكلة أطول من المسموح")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "الكمية بالجرام مطلوبة")]
        [Range(1, 5000, ErrorMessage = "الكمية لازم تكون بين 1 و5000 جرام")]
        public double? Grams { get; set; }

        [Required(ErrorMessage = "السعرات مطلوبة")]
        [Range(0, 20000, ErrorMessage = "السعرات لازم تكون بين 0 و20000")]
        public double? Calories { get; set; }
    }
}
