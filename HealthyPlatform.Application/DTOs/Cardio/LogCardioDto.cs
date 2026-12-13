using System.ComponentModel.DataAnnotations;

namespace HealthyPlatform.Application.DTOs.Cardio
{
    /// <summary>بودي PUT /api/Cardio/today (upsert لجلسة النهاردة).</summary>
    public class LogCardioDto
    {
        /// <summary>مدة الكارديو بالدقايق (5 إلى 300).</summary>
        [Required(ErrorMessage = "مدة الكارديو مطلوبة")]
        [Range(5, 300, ErrorMessage = "مدة الكارديو لازم تكون بين 5 و300 دقيقة")]
        public int? DurationMinutes { get; set; }

        /// <summary>
        /// نوع النشاط: indoor أو outdoor أو bodyweight (وبيقبل 1 أو 2 أو 3).
        /// 1 = indoor، 2 = outdoor، 3 = bodyweight.
        /// </summary>
        [RegularExpression("^(?i)(indoor|outdoor|bodyweight|1|2|3)$",
            ErrorMessage = "نوع النشاط لازم يكون indoor أو outdoor أو bodyweight")]
        public string? ActivityType { get; set; }

        /// <summary>معرّف أو اسم التمرين داخل النوع، زي walking أو running (اختياري، 50 حرف على الأكثر).</summary>
        [MaxLength(50, ErrorMessage = "معرّف النشاط لازم يكون 50 حرف على الأكثر")]
        public string? ActivityId { get; set; }

        /// <summary>المسافة بالكيلومتر (اختياري، 0 إلى 500).</summary>
        [Range(0, 500, ErrorMessage = "المسافة لازم تكون بين 0 و500 كم")]
        public double? DistanceKm { get; set; }

        /// <summary>السعرات المحروقة (اختياري، 0 إلى 20000).</summary>
        [Range(0, 20000, ErrorMessage = "السعرات لازم تكون بين 0 و20000")]
        public int? Calories { get; set; }
    }
}
