namespace HealthyPlatform.Domain.Entities.Medical
{
    // التاريخ المرضي: صف واحد لكل مستخدم
    public class MedicalHistory
    {
        public int Id { get; set; }

        // صاحب التاريخ المرضي (صف واحد بس لكل مستخدم)
        public string UserId { get; set; } = string.Empty;

        // الحساسية والأمراض المزمنة والعمليات والتاريخ العائلي
        // كل واحدة قايمة نصوص، وبتتخزن في الداتابيز كـ JSON
        public List<string> Allergies { get; set; } = new();
        public List<string> Conditions { get; set; } = new();
        public List<string> Surgeries { get; set; } = new();
        public List<string> Family { get; set; } = new();
    }
}
