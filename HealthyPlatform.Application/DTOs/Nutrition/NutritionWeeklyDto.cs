using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.DTOs.Nutrition
{
    public class NutritionWeeklyDto
    {
        // الأيام السبعة من الأقدم للأحدث، وآخر يوم هو النهاردة
        // كل عنصر فيها هو NutritionDayDto (عمود واحد في الرسم)
        // دايماً 7 عناصر حتى لو اليوم مفيهوش أكل (وقتها Calories بتبقى null)
        public List<NutritionDayDto> Days { get; set; } = new();

        // إجمالي سعرات الأسبوع (kcal this week)
        // صفر لو مفيش أكل مسجل خالص (مجموع "لا شيء" هو صفر مش null)
        public double TotalCalories { get; set; }
    }
}
