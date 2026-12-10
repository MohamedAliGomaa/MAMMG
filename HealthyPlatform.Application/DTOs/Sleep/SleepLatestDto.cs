using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.DTOs.Sleep
{
    public class SleepLatestDto
    {
        // false لو مفيش سجل نوم حديث: الفرونت يعرض "No sleep recorded"
        public bool HasRecord { get; set; }

        // تاريخ السجل "yyyy-MM-dd" (تاريخ اليوم اللي نام فيه)
        // null لو مفيش سجل
        public string? SleepDate { get; set; }

        // مدة النومة بالدقايق (null لو مفيش سجل)، والفرونت يكتبها "8h 0m"
        public int? DurationMinutes { get; set; }

        // هدف النوم اليومي بالدقايق (480 = 8 ساعات)، جاي من السيرفر
        public int GoalMinutes { get; set; }

        // نسبة المدة من الهدف (ممكن تعدي 100، والفرونت يقص الشريط)
        // صفر لو مفيش سجل
        public double GoalPercent { get; set; }
    }
}
