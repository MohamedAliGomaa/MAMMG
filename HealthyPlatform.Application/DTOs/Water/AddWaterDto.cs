using System;
using System.ComponentModel.DataAnnotations;

namespace HealthyPlatform.Application.DTOs.Water
{
    /// <summary>بودي POST /api/Water.</summary>
    public class AddWaterDto
    {
        /// <summary>الكمية بالمللي (50 إلى 2000).</summary>
        [Required(ErrorMessage = "الكمية مطلوبة")]
        [Range(50, 2000, ErrorMessage = "الكمية يجب ان تكون بين 50 و 2000 مل")]
        public int? AmountMl { get; set; }

        /// <summary>
        /// وقت الشرب بصيغة ISO 8601 UTC (مثال: 2026-12-12T07:30:00Z).
        /// لو مش مبعوت، السيرفر بيحط وقت الاستقبال. مينفعش يكون في المستقبل.
        /// </summary>
        public DateTimeOffset? RecordedAt { get; set; }
    }
}
