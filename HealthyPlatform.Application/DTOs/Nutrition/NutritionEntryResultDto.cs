using System;

namespace HealthyPlatform.Application.DTOs.Nutrition
{
    /// <summary>سطر أكل مسجل (POST/GET /api/nutrition/entries).</summary>
    public class NutritionEntryResultDto
    {
        public int Id { get; set; }

        public int FoodId { get; set; }

        public string FoodName { get; set; } = string.Empty;

        /// <summary>الاسم بالعربي لو موجود.</summary>
        public string? FoodNameAr { get; set; }

        /// <summary>breakfast أو lunch أو dinner أو snack.</summary>
        public string MealType { get; set; } = string.Empty;

        /// <summary>1 = breakfast، 2 = lunch، 3 = dinner، 4 = snack.</summary>
        public int MealTypeId { get; set; }

        public double Grams { get; set; }

        public double Calories { get; set; }
        public double Protein { get; set; }
        public double Carbs { get; set; }
        public double Fat { get; set; }

        /// <summary>تاريخ اليوم "yyyy-MM-dd" (بتوقيت مصر).</summary>
        public string Date { get; set; } = string.Empty;

        /// <summary>وقت الأكل UTC بصيغة ISO 8601.</summary>
        public DateTime EatenAt { get; set; }
    }
}
