namespace HealthyPlatform.Application.DTOs.Medical.Medications
{
    /// <summary>
    /// جرعة اتاخدت: صف لكل يوم وموعد المستخدم علّم عليهم إنه خد الدواء.
    /// عنصر في GET /api/medications/{id}/doses وفي MedicationDto.takenDoses.
    /// </summary>
    public class MedicationDoseDto
    {
        /// <summary>رقم صف الجرعة.</summary>
        public int Id { get; set; }

        /// <summary>رقم الدواء اللي الجرعة دي بتاعته.</summary>
        public int MedicationId { get; set; }

        /// <summary>يوم الجرعة "yyyy-MM-dd" (نفس اليوم اللي اتبعت في POST /api/medications/{id}/doses).</summary>
        public string Date { get; set; } = string.Empty;

        /// <summary>موعد الجرعة "HH:mm" زي ما هو مسجل في الدواء (مثال: 08:00).</summary>
        public string Time { get; set; } = string.Empty;

        /// <summary>وقت تعليم الجرعة UTC بصيغة ISO 8601 (مثال: 2026-12-12T07:30:00Z).</summary>
        public DateTime TakenAt { get; set; }
    }
}
