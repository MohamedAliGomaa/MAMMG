namespace HealthyPlatform.Application.DTOs.Sleep
{
    /// <summary>ملخص النوم للكروت وSleep Goal Progress.</summary>
    public class SleepSummaryDto
    {
        // Average Sleep: متوسط مدد كل السجلات المحفوظة بالدقايق
        public int AverageSleepMinutes { get; set; }

        // Daily Sleep Goal: هدف النوم اليومي بالدقايق (480 = 8 ساعات)
        public int DailySleepGoalMinutes { get; set; }

        /// <summary>نفس DailySleepGoalMinutes (اسم مختصر للعميل الجديد).</summary>
        public int GoalMinutes { get; set; }

        // Sleep Records: عدد السجلات المحفوظة
        public int RecordsCount { get; set; }

        // النسبة: المتوسط ÷ الهدف
        public double GoalPercent { get; set; }

        /// <summary>NoData أو Below أو Within أو Above.</summary>
        public string Status { get; set; } = "NoData";
    }
}
