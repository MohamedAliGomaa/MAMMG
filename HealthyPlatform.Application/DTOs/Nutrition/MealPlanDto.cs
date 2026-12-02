using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.DTOs.Nutrition
{

    // الرد اللي بيرجع للفرونت بعد توليد الخطة
    public class MealPlanDto
    {
        // السعرات المطلوبة من البروفايل
        public int TargetCalories { get; set; }

        // السعرات اللي الخطة غطتها فعلاً (ممكن تقل بسبب حدود الجرامات)
        public double PlannedCalories { get; set; }

        // رسالة للمستخدم لو الخطة ناقصة سعرات كتير
        public string? Notice { get; set; }

        public DateTime CreatedAt { get; set; }

        // الوجبات التلاتة
        public List<MealDto> Meals { get; set; } = new();

        // ملخص اليوم: المأكول (الأصناف اللي المستخدم علّم عليها "تم الأكل")
        public double ConsumedCalories { get; set; }
        public double RemainingCalories { get; set; }

        public double ProteinConsumed { get; set; }
        public double CarbsConsumed { get; set; }
        public double FatConsumed { get; set; }

        // الأهداف اليومية للماكروز بالجرام
        public int ProteinTarget { get; set; }
        public int CarbsTarget { get; set; }
        public int FatTarget { get; set; }

    }

    // وجبة واحدة (إفطار / غداء / عشاء)
    public class MealDto
    {
        public string MealType { get; set; } = default!;
        public string ScheduledTime { get; set; } = default!;
        public bool RemindMe { get; set; }
        public double TotalCalories { get; set; }
        public List<MealItemDto> Items { get; set; } = new();
    }

    // صنف واحد جوه الوجبة بكميته وقيمته الغذائية
    public class MealItemDto
    {
        public int Id { get; set; }               // عشان زر "تم الأكل" بعدين
        public int FoodItemId { get; set; }
        public string FoodName { get; set; } = default!;
        public double QuantityInGrams { get; set; }
        public double Calories { get; set; }
        public double Protein { get; set; }
        public double Carbs { get; set; }
        public double Fat { get; set; }
        public bool IsEaten { get; set; }
    }

}
