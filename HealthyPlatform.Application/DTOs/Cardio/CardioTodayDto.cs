namespace HealthyPlatform.Application.DTOs.Cardio
{
    /// <summary>حالة كارديو النهاردة.</summary>
    public class CardioTodayDto
    {
        // هل المستخدم علّم Done النهاردة
        public bool IsDone { get; set; }

        // مدة جلسة النهاردة بالدقايق
        public int? DurationMinutes { get; set; }

        /// <summary>نوع النشاط: indoor أو outdoor أو bodyweight (null لو مش مسجل).</summary>
        public string? ActivityType { get; set; }

        /// <summary>رقم نوع النشاط: 1 = indoor، 2 = outdoor، 3 = bodyweight.</summary>
        public int? ActivityTypeId { get; set; }

        /// <summary>المسافة بالكيلومتر.</summary>
        public double? DistanceKm { get; set; }

        /// <summary>السعرات المحروقة.</summary>
        public int? Calories { get; set; }
    }
}
