using System;
using System.ComponentModel.DataAnnotations;

namespace HealthyPlatform.Application.DTOs.Water
{
    /// <summary>بودي PUT /api/Water/{id}.</summary>
    public class UpdateWaterDto
    {
        /// <summary>الكمية بالمللي (50 إلى 2000).</summary>
        [Required(ErrorMessage = "الكمية مطلوبة")]
        [Range(50, 2000, ErrorMessage = "الكمية يجب ان تكون بين 50 و 2000 مل")]
        public int? AmountMl { get; set; }

        /// <summary>وقت الشرب بصيغة ISO 8601 UTC. لو مش مبعوت، وقت السجل الحالي بيفضل زي ما هو.</summary>
        public DateTimeOffset? RecordedAt { get; set; }
    }
}
