using System;
using System.ComponentModel.DataAnnotations;

namespace HealthyPlatform.Application.DTOs.Cardio
{
    /// <summary>
    /// بودي POST /api/Cardio و PUT /api/Cardio/{id} (تسجيل أو تعديل جلسة كارديو واحدة).
    /// التعديل بيستبدل الجلسة بالكامل: أي حقل اختياري مبعوت null بيتشال من الجلسة.
    /// </summary>
    public class CreateCardioSessionDto
    {
        /// <summary>
        /// نوع النشاط: indoor أو outdoor أو bodyweight (وبيقبل 1 أو 2 أو 3).
        /// 1 = indoor، 2 = outdoor، 3 = bodyweight.
        /// </summary>
        [Required(ErrorMessage = "نوع النشاط مطلوب")]
        [RegularExpression("^(?i)(indoor|outdoor|bodyweight|1|2|3)$",
            ErrorMessage = "نوع النشاط لازم يكون indoor أو outdoor أو bodyweight")]
        public string? ActivityType { get; set; }

        /// <summary>مدة الجلسة بالدقايق (1 إلى 600).</summary>
        [Required(ErrorMessage = "مدة الجلسة مطلوبة")]
        [Range(1, 600, ErrorMessage = "مدة الجلسة لازم تكون بين 1 و600 دقيقة")]
        public int? DurationMinutes { get; set; }

        /// <summary>المسافة بالكيلومتر (اختياري، 0 إلى 500).</summary>
        [Range(0, 500, ErrorMessage = "المسافة لازم تكون بين 0 و500 كم")]
        public double? DistanceKm { get; set; }

        /// <summary>السعرات المحروقة (اختياري، 0 إلى 20000).</summary>
        [Range(0, 20000, ErrorMessage = "السعرات لازم تكون بين 0 و20000")]
        public int? Calories { get; set; }

        /// <summary>
        /// وقت الجلسة بصيغة ISO 8601 UTC (مثال: 2026-12-12T07:30:00Z). مطلوب، ومينفعش يكون في المستقبل.
        /// </summary>
        [Required(ErrorMessage = "وقت الجلسة مطلوب")]
        public DateTimeOffset? PerformedAt { get; set; }
    }
}
