namespace HealthyPlatform.Domain.Entities
{
    // سطر في سجل الأكل: المستخدم بيسجل أكلة من بره الخطة (اسم + جرامات + سعرات)
    public class FoodLogEntry
    {
        public int Id { get; set; }

        // صاحب السجل
        public string UserId { get; set; } = string.Empty;

        // تاريخ اليوم بتوقيت مصر من غير وقت
        public DateTime Date { get; set; }

        // الوجبة: إفطار / غداء / سناك / عشاء
        public string Meal { get; set; } = string.Empty;

        // الأكلة من جدول FoodItems (اختياري، ممكن تكون أكلة مش في القايمة)
        public int? FoodId { get; set; }
        public FoodItem? FoodItem { get; set; }

        // اسم الأكلة والكمية والسعرات وقت التسجيل
        public string Name { get; set; } = string.Empty;
        public double Grams { get; set; }
        public double Calories { get; set; }
    }
}
