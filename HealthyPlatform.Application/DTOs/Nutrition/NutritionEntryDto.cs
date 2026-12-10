using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.DTOs.Nutrition
{
    public class NutritionEntryDto
    {
        public string FoodName { get; set; } = string.Empty;   // اسم الأكلة
        public string MealType { get; set; } = string.Empty;   // الوجبة: Breakfast / Lunch / Snack / Dinner
        public double Calories { get; set; }
    }
}
