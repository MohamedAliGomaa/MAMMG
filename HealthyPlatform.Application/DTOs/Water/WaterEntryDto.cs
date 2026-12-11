using System;

namespace HealthyPlatform.Application.DTOs.Water
{
    /// <summary>سطر مياه واحد (سجل).</summary>
    public class WaterEntryDto
    {
        /// <summary>رقم السجل (نفسه المستخدم في PUT وDELETE).</summary>
        public int ID { get; set; }

        /// <summary>الكمية بالمللي.</summary>
        public int AmountMl { get; set; }

        /// <summary>وقت الشرب UTC بصيغة ISO 8601.</summary>
        public DateTime RecordedAt { get; set; }

        /// <summary>وقت الشرب بتوقيت مصر "HH:mm" (للعرض).</summary>
        public string Time { get; set; } = string.Empty;
    }
}
