using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.DTOs.Nutrition
{
    // ملخص أكل النهاردة: كارت Calories وكارت Macronutrients وقايمة Today's Meals
    // كله من سجلات "تم الأكل" بتاعة النهاردة
    public class NutritionTodayDto
    {
        // هدف السعرات اليومي من البروفايل
        public int TargetCalories { get; set; }

        // كارت Calories: سعرات اللي اتاكل النهاردة
        public double ConsumedCalories { get; set; }

        // "meals recorded": عدد الأصناف اللي المستخدم علّم عليها النهاردة
        public int EntriesCount { get; set; }

        // جرامات الماكروز اللي اتاكلت النهاردة
        public double ProteinConsumed { get; set; }
        public double CarbsConsumed { get; set; }
        public double FatConsumed { get; set; }

        // أهداف الماكروز اليومية بالجرام
        public int ProteinTarget { get; set; }
        public int CarbsTarget { get; set; }
        public int FatTarget { get; set; }

        // نسبة كل ماكرو من سعرات الماكروز (للدونات وسطر "% of macro calories")
        // بتترجع أصفار لو لسه مفيش أكل النهاردة
        public double ProteinPercent { get; set; }
        public double CarbsPercent { get; set; }
        public double FatPercent { get; set; }

        // Today's Meals: الأصناف اللي اتاكلت النهاردة، مرتبة إفطار ثم غداء ثم سناك ثم عشاء
        // كل عنصر فيها هو NutritionEntryDto (سطر واحد)
        public List<NutritionEntryDto> Meals { get; set; } = new();
    }
}
