using System;

namespace HealthyPlatform.Application.DTOs.Water
{
    /// <summary>
    /// رد POST /api/Water و PUT /api/Water/{id}: السجل اللي اتسجل (برقمه) + ملخص اليوم المحدّث.
    /// </summary>
    public class AddWaterResultDto : WaterTodayDto
    {
        /// <summary>رقم السجل اللي اتسجل أو اتعدّل.</summary>
        public int Id { get; set; }

        /// <summary>الكمية اللي في السجل ده بالمللي.</summary>
        public int AmountMl { get; set; }

        /// <summary>وقت السجل UTC بصيغة ISO 8601.</summary>
        public DateTime RecordedAt { get; set; }
    }
}
