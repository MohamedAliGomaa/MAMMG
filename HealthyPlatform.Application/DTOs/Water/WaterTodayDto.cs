using System.Collections.Generic;

namespace HealthyPlatform.Application.DTOs.Water
{
    /// <summary>ملخص مياه اليوم.</summary>
    public class WaterTodayDto
    {
        // شارة "0 entries today": عدد السجلات النهاردة
        public int EntriesCount { get; set; }

        // Daily Goal: هدف المياه اليومي من البروفايل
        public int DailyGoalMl { get; set; }

        /// <summary>نفس DailyGoalMl (اسم مختصر للعميل الجديد).</summary>
        public int GoalMl { get; set; }

        // Water Consumed: مجموع كل الكميات اللي اتسجلت النهاردة
        public int ConsumedMl { get; set; }

        /// <summary>نفس ConsumedMl (اسم مختصر للعميل الجديد).</summary>
        public int TotalMl { get; set; }

        // Remaining: الهدف ناقص المشروب، ومينزلش عن صفر
        public int RemainingMl { get; set; }

        // الدايرة وشريط التقدم: النسبة المئوية (ممكن تعدي 100 لو شرب أكتر من الهدف)
        public double PercentCompleted { get; set; }

        /// <summary>سجلات النهاردة، الأحدث الأول.</summary>
        public List<WaterEntryDto> Entries { get; set; } = new();
    }
}
