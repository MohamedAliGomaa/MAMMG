using HealthyPlatform.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Domain.Entities
{
    // صنف واحد جوه الخطة (مثلاً: بيض في الإفطار بـ 150 جرام)
    public class MealPlanItem
    {
        public int Id { get; set; }

        // الخطة اللي الصنف تابع لها
        public int MealPlanId { get; set; }

        // جديد: الرابط الرجوع للخطة (الـ DbContext محتاجه)
        public MealPlan MealPlan { get; set; } = null!;

        // اتغير: من string لـ Enum (Breakfast / Lunch / Dinner)
        public MealType MealType { get; set; }

        public string ScheduledTime { get; set; } = string.Empty; // e.g., "08:00"
        public bool RemindMe { get; set; }

        // الأكلة نفسها من جدول FoodItems
        public int FoodItemId { get; set; }
        public FoodItem FoodItem { get; set; } = null!;

        // الكمية اللي المستخدم هياكلها بالجرام
        public double QuantityInGrams { get; set; }

        // خيار "تم الأكل" في الشاشة
        public bool IsEaten { get; set; } = false;

        // حسابات ديناميكية من الجرامات (مش بتتخزن في الداتابيز، بتتحسب كل مرة)
        public double Calories => Math.Round((FoodItem?.CaloriesPer100g ?? 0) * (QuantityInGrams / 100.0), 1);
        public double Protein => Math.Round((FoodItem?.ProteinPer100g ?? 0) * (QuantityInGrams / 100.0), 1);
        public double Carbs => Math.Round((FoodItem?.CarbsPer100g ?? 0) * (QuantityInGrams / 100.0), 1);
        public double Fat => Math.Round((FoodItem?.FatPer100g ?? 0) * (QuantityInGrams / 100.0), 1);
    }
}