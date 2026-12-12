using System;

namespace HealthyPlatform.Application.DTOs.Cardio
{
    /// <summary>
    /// جلسة كارديو واحدة (رد POST /api/Cardio و PUT /api/Cardio/{id} و DELETE /api/Cardio/{id}
    /// وعنصر في GET /api/Cardio).
    /// </summary>
    public class CardioSessionDto
    {
        /// <summary>رقم الجلسة (نفسه المستخدم في PUT وDELETE).</summary>
        public int Id { get; set; }

        /// <summary>نوع النشاط: indoor أو outdoor أو bodyweight (null لو مش مسجل).</summary>
        public string? ActivityType { get; set; }

        /// <summary>رقم نوع النشاط: 1 = indoor، 2 = outdoor، 3 = bodyweight.</summary>
        public int? ActivityTypeId { get; set; }

        /// <summary>
        /// النشاط بالتفصيل جوه النوع، زي walking أو running (null لو مش مسجل).
        /// </summary>
        public string? ActivityId { get; set; }

        /// <summary>مدة الجلسة بالدقايق.</summary>
        public int DurationMinutes { get; set; }

        /// <summary>الـ MET اللي السعرات اتحسبت بيه وقت الجلسة (null لو مش مسجل).</summary>
        public double? Met { get; set; }

        /// <summary>الوزن اللي السعرات اتحسبت بيه بالكيلوجرام (null لو مش مسجل).</summary>
        public double? WeightKg { get; set; }

        /// <summary>المسافة بالكيلومتر (null لو مش مسجلة).</summary>
        public double? DistanceKm { get; set; }

        /// <summary>السعرات المحروقة (null لو مش مسجلة).</summary>
        public int? Calories { get; set; }

        /// <summary>وقت الجلسة UTC بصيغة ISO 8601 (مثال: 2026-12-12T07:30:00Z).</summary>
        public DateTime PerformedAt { get; set; }

        /// <summary>تاريخ الجلسة بتوقيت مصر "yyyy-MM-dd" (للعرض والتجميع).</summary>
        public string Date { get; set; } = string.Empty;

        /// <summary>وقت الجلسة بتوقيت مصر "HH:mm" (للعرض).</summary>
        public string Time { get; set; } = string.Empty;
    }
}
