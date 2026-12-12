namespace HealthyPlatform.Application.DTOs.Sleep
{
    /// <summary>سجل نوم واحد في الرد.</summary>
    public class SleepLogDto
    {
        // رقم السجل: الفرونت هيحتاجه لما نعمل Edit وDelete
        public int Id { get; set; }

        // تاريخ اليوم بصيغة "2026-10-27"
        public string SleepDate { get; set; } = string.Empty;

        // ميعاد النوم والصحيان بصيغة 24 ساعة "21:00" و"09:00"
        public string Bedtime { get; set; } = string.Empty;
        public string WakeTime { get; set; } = string.Empty;

        // المدة بالدقايق (720 = 12h)، اللي السيرفر حسبها
        public int DurationMinutes { get; set; }

        /// <summary>جودة النوم: 1 = Poor، 2 = Average، 3 = Good، 4 = Excellent.</summary>
        public int Quality { get; set; }

        /// <summary>ملاحظات المستخدم على النومة (ممكن تكون null).</summary>
        public string? Note { get; set; }
    }
}
