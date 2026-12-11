using System;
using System.ComponentModel.DataAnnotations;

namespace HealthyPlatform.Application.DTOs.Nutrition
{
    /// <summary>بودي POST /api/nutrition/entries.</summary>
    public class LogNutritionEntryDto
    {
        /// <summary>رقم الأكلة من جدول FoodItems (من نتيجة البحث).</summary>
        [Required(ErrorMessage = "رقم الأكلة مطلوب")]
        [Range(1, int.MaxValue, ErrorMessage = "رقم الأكلة غير صحيح")]
        public int? FoodId { get; set; }

        /// <summary>الكمية بالجرام (1 إلى 5000).</summary>
        [Required(ErrorMessage = "الكمية بالجرام مطلوبة")]
        [Range(1, 5000, ErrorMessage = "الكمية لازم تكون بين 1 و5000 جرام")]
        public double? Grams { get; set; }

        /// <summary>
        /// الوجبة: breakfast أو lunch أو dinner أو snack (وبيقبل 1 أو 2 أو 3 أو 4).
        /// 1 = breakfast، 2 = lunch، 3 = dinner، 4 = snack.
        /// </summary>
        [Required(ErrorMessage = "الوجبة مطلوبة")]
        [RegularExpression("^(?i)(breakfast|lunch|dinner|snack|1|2|3|4)$",
            ErrorMessage = "الوجبة لازم تكون breakfast أو lunch أو dinner أو snack")]
        public string MealType { get; set; } = string.Empty;

        /// <summary>وقت الأكل ISO 8601 UTC. لو مش مبعوت، وقت الاستقبال.</summary>
        public DateTimeOffset? EatenAt { get; set; }
    }
}
