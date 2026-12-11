namespace HealthyPlatform.Application.DTOs.Cardio
{
    /// <summary>جلسة كارديو واحدة في السجل (GET /api/Cardio/history).</summary>
    public class CardioHistoryDto
    {
        public int Id { get; set; }

        /// <summary>تاريخ الجلسة "yyyy-MM-dd" (بتوقيت مصر).</summary>
        public string Date { get; set; } = string.Empty;

        public int DurationMinutes { get; set; }

        /// <summary>نوع النشاط: indoor أو outdoor أو bodyweight (null لو مش مسجل).</summary>
        public string? ActivityType { get; set; }

        /// <summary>رقم نوع النشاط: 1 = indoor، 2 = outdoor، 3 = bodyweight.</summary>
        public int? ActivityTypeId { get; set; }

        public double? DistanceKm { get; set; }

        public int? Calories { get; set; }
    }
}
