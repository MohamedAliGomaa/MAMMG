namespace HealthyPlatform.Domain.Entities.Medical
{
    // دواء المستخدم: الاسم والجرعة ومواعيد التذكير
    public class Medication
    {
        public int Id { get; set; }

        // صاحب الدواء
        public string UserId { get; set; } = string.Empty;

        // اسم الدواء والجرعة (مثال: "بانادول" و"500 مجم")
        public string Name { get; set; } = string.Empty;
        public string Dose { get; set; } = string.Empty;

        // مواعيد الجرعات بصيغة "HH:MM"، بتتخزن كـ JSON
        public List<string> Times { get; set; } = new();

        // ملاحظة اختيارية، وهل المستخدم عايز تذكير ولا لأ
        public string? Note { get; set; }
        public bool Remind { get; set; }

        // الجرعات اللي المستخدم علّم عليها إنه خدها
        public List<MedicationDose> Doses { get; set; } = new();
    }
}
