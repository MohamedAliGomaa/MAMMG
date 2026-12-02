using HealthyPlatform.Domain.Entities;
using HealthyPlatform.Domain.Enums;

namespace HealthyPlatform.Application.Common;

// كلاس الحسابات المشترك: بنستخدمه لما نولد خطة، ولما الوزن يتغير ونعيد الحساب
public static class MealPlanCalculator
{
    // نسبة كل وجبة من سعرات اليوم: إفطار 25% وغداء 35% وسناك 10% وعشاء 30%
    public static decimal GetShare(MealType type) => type switch
    {
        MealType.Breakfast => 0.25m,
        MealType.Lunch => 0.35m,
        MealType.Snack => 0.10m,
        MealType.Dinner => 0.30m,
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };

    // بيحسب الجرامات لصنف واحد (السعرات بتتحسب لوحدها جوه MealPlanItem)
    // mealTargetCalories = سعرات الوجبة كلها، itemsCount = عدد الأصناف فيها
    public static int CalculateGrams(decimal mealTargetCalories, int itemsCount, FoodItem food)
    {
        // الأرقام في FoodItem من نوع double فبنحولها decimal للحساب الدقيق
        var caloriesPer100g = (decimal)food.CaloriesPer100g;

        // نصيب الصنف من سعرات الوجبة (بالتساوي)
        var targetPerItem = mealTargetCalories / itemsCount;

        // الجرامات المطلوبة عشان نوصل للنصيب ده
        var rawGrams = targetPerItem / caloriesPer100g * 100m;

        // الحدود: لو الصنف مالوش حدود (0) مانطبقش حد
        decimal min = food.MinGrams > 0 ? food.MinGrams : 0m;
        decimal max = food.MaxGrams > 0 ? food.MaxGrams : decimal.MaxValue;

        // نقص الكمية جوه الحدود
        return (int)Math.Round(Math.Clamp(rawGrams, min, max));
    }

    // بيعيد حساب جرامات كل أصناف الخطة بسعرات جديدة
    // (لازم Items و FoodItem يكونوا محملين من الداتابيز بـ Include)
    public static void Recalculate(MealPlan plan, int totalCalories)
    {
        plan.TotalCalories = totalCalories;

        var meals = plan.Items.GroupBy(i => i.MealType).ToList();

        // لو مفيش سناك في الخطة، النسب بتتوزع على الوجبات الموجودة فعلاً
        // عشان مجموعها يفضل 100% وسعرات اليوم متضيعش
        var totalShare = meals.Sum(m => GetShare(m.Key));

        foreach (var meal in meals)
        {
            var mealTarget = totalCalories * (GetShare(meal.Key) / totalShare);
            var count = meal.Count();

            foreach (var item in meal)
                item.QuantityInGrams = CalculateGrams(mealTarget, count, item.FoodItem);
        }
    }
}