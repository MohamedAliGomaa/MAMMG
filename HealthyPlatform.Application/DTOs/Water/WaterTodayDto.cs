using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.DTOs.Water
{
    public class WaterTodayDto
    {
        // شارة "0 entries today": عدد السجلات النهاردة
        public int EntriesCount { get; set; }

        // Daily Goal: هدف المياه اليومي من البروفايل
        public int DailyGoalMl { get; set; }

        // Water Consumed: مجموع كل الكميات اللي اتسجلت النهاردة
        public int ConsumedMl { get; set; }

        // Remaining: الهدف ناقص المشروب، ومينزلش عن صفر
        public int RemainingMl { get; set; }

        // الدايرة وشريط التقدم: النسبة المئوية (ممكن تعدي 100 لو شرب أكتر من الهدف)
        public double PercentCompleted { get; set; }
        public List<WaterEntryDto> Entries { get; set; } = new();

    }

}
