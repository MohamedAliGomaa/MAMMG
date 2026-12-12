using System;

namespace HealthyPlatform.Application.DTOs.Nutrition.Weight
{
    /// <summary>سجل وزن واحد في الرد (GET /api/weight?from=&amp;to=).</summary>
    public class WeightLogDto
    {
        public int Id { get; set; }

        public decimal WeightKg { get; set; }

        /// <summary>وقت التسجيل UTC بصيغة ISO 8601.</summary>
        public DateTime RecordedAt { get; set; }

        /// <summary>نفس RecordedAt (الاسم القديم، لسه شغال عشان الفرونت القديم).</summary>
        public DateTime LoggedAt { get; set; }
    }
}
