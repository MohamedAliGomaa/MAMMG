using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.DTOs.Cardio
{
    public class CardioWeeklyDto
    {
        // الأيام السبعة: من الأقدم للأحدث، وآخر يوم هو النهاردة
        // كل عنصر فيها هو CardioDayDto (عمود واحد في الرسم)
        // دايماً 7 عناصر حتى لو اليوم مفيهوش جلسة (وقتها DurationMinutes بتبقى null)
        public List<CardioDayDto> Days { get; set; } = new();

        // Cardio total: مجموع دقايق الكارديو في الأسبوع
        // صفر لو مفيش جلسات خالص (مجموع "لا شيء" هو صفر مش null)
        public int TotalMinutes { get; set; }

    }
}
