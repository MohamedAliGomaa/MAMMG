namespace HealthyPlatform.Domain.Entities.Medical
{
    // قراءة ضغط واحدة: صف لكل قياس المستخدم بيسجله
    public class BloodPressureLog
    {
        public int Id { get; set; }

        // صاحب القياس
        public string UserId { get; set; } = string.Empty;

        // الانقباضي والانبساطي (مثال: 120/80)
        public int Systolic { get; set; }
        public int Diastolic { get; set; }

        // النبض اختياري
        public int? Pulse { get; set; }

        // وقت القياس اللي الفرونت بيبعته، بنخزنه UTC زي باقي الأوقات
        public DateTime MeasuredAt { get; set; }

        // ملاحظة اختيارية
        public string? Note { get; set; }
    }
}
