namespace HealthyPlatform.Application.DTOs.Cardio
{
    /// <summary>
    /// حالة كارديو النهاردة (إجمالي اليوم من كل جلساته).
    /// </summary>
    public class CardioTodayDto
    {
        // هل المستخدم عمل كارديو النهاردة (جلسة واحدة على الأقل)
        public bool IsDone { get; set; }

        /// <summary>عدد جلسات النهاردة.</summary>
        public int SessionCount { get; set; }

        // مجموع دقايق النهاردة من كل الجلسات
        public int? DurationMinutes { get; set; }

        /// <summary>
        /// نوع النشاط: indoor أو outdoor أو bodyweight.
        /// null لو النهاردة فيه أكتر من نوع (أو مفيش جلسات) - التفاصيل في GET /api/Cardio.
        /// </summary>
        public string? ActivityType { get; set; }

        /// <summary>رقم نوع النشاط: 1 = indoor، 2 = outdoor، 3 = bodyweight.</summary>
        public int? ActivityTypeId { get; set; }

        /// <summary>مجموع المسافة بالكيلومتر (null لو مفيش جلسة فيها مسافة).</summary>
        public double? DistanceKm { get; set; }

        /// <summary>مجموع السعرات المحروقة (null لو مفيش جلسة فيها سعرات).</summary>
        public int? Calories { get; set; }
    }
}
