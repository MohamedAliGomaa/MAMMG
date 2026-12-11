using HealthyPlatform.Domain.Enums;

namespace HealthyPlatform.Domain.Entities.Medical
{
    // قراءة سكر واحدة: صف لكل قياس المستخدم بيسجله
    public class BloodSugarLog
    {
        public int Id { get; set; }

        // صاحب القياس
        public string UserId { get; set; } = string.Empty;

        // قيمة السكر والوحدة اللي اتقاس بيها
        public decimal Value { get; set; }
        public BloodSugarUnit Unit { get; set; }

        // القياس ده اتاخد امتى (صايم / بعد الأكل / عشوائي)
        public BloodSugarContext Context { get; set; }

        // وقت القياس، بنخزنه UTC
        public DateTime MeasuredAt { get; set; }

        // ملاحظة اختيارية
        public string? Note { get; set; }
    }
}
