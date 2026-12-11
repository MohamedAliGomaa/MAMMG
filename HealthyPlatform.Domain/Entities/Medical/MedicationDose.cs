namespace HealthyPlatform.Domain.Entities.Medical
{
    // جرعة اتاخدت: صف لكل موعد المستخدم علّم عليه إنه خد الدواء
    public class MedicationDose
    {
        public int Id { get; set; }

        // الدواء اللي الجرعة دي بتاعته
        public int MedicationId { get; set; }
        public Medication Medication { get; set; } = null!;

        // اليوم والموعد اللي اتاخد فيهم الدواء
        public DateTime Date { get; set; }
        public string Time { get; set; } = string.Empty;

        // وقت التعليم نفسه (UTC)
        public DateTime TakenAt { get; set; } = DateTime.UtcNow;
    }
}
