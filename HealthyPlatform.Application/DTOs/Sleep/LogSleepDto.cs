using HealthyPlatform.Domain.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace HealthyPlatform.Application.DTOs.Sleep
{
    /// <summary>بودي POST /api/Sleep و PUT /api/Sleep/{id}.</summary>
    public class LogSleepDto
    {
        [Required(ErrorMessage = "تاريخ النوم مطلوب")]
        public DateTime? SleepDate { get; set; }

        // ميعاد النوم بصيغة 24 ساعة "23:00:00"
        [Required(ErrorMessage = "ميعاد النوم مطلوب")]
        public TimeSpan? Bedtime { get; set; }

        // ميعاد الصحيان بصيغة 24 ساعة "07:00:00"
        [Required(ErrorMessage = "ميعاد الصحيان مطلوب")]
        public TimeSpan? WakeTime { get; set; }

        /// <summary>
        /// جودة النوم: 1 = Poor، 2 = Average، 3 = Good، 4 = Excellent.
        /// (الأرقام دي هي اللي في الكود والداتابيز، ومختلفة عن الترتيب اللي كان مكتوب في متطلبات فريق الفلاتر).
        /// </summary>
        [Required(ErrorMessage = "جودة النوم مطلوبة")]
        [EnumDataType(typeof(SleepQuality), ErrorMessage = "جودة النوم لازم تكون رقم من 1 إلى 4")]
        public SleepQuality? Quality { get; set; }

        /// <summary>ملاحظات على النومة (اختياري، بحد أقصى 500 حرف).</summary>
        [MaxLength(500, ErrorMessage = "الملاحظات لازم تكون 500 حرف أو أقل")]
        public string? Note { get; set; }
    }
}
