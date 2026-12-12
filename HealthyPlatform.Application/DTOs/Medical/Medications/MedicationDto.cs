namespace HealthyPlatform.Application.DTOs.Medical.Medications
{
    // دواء في الرد
    public class MedicationDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Dose { get; set; } = string.Empty;
        public List<string> Times { get; set; } = new();
        public string? Note { get; set; }
        public bool Remind { get; set; }

        // الجرعات اللي المستخدم علّم عليها إنه خدها في اليوم اللي الرد متخصّص ليه:
        // النهاردة (بتوقيت مصر) في GET /api/medications، وتاريخ الجرعة في POST /api/medications/{id}/doses
        // (فاضية لو مفيش جرعة اتاخدت، أو في دواء لسه بيتضاف)
        public List<MedicationDoseDto> TakenDoses { get; set; } = new();
    }
}
