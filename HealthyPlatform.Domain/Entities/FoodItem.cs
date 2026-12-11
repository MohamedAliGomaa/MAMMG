using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Domain.Entities
{
    public class FoodItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // الاسم بالعربي (اختياري): بيرجع في البحث لما الفرونت يبعت ?lang=ar
        public string? NameAr { get; set; }

        // نوع الوجبة المناسبة للأكلة: Breakfast, Lunch, Snack, Dinner
        public string Category { get; set; } = string.Empty;

        // القيم الغذائية لكل 100 جرام
        public double CaloriesPer100g { get; set; }
        public double ProteinPer100g { get; set; }
        public double CarbsPer100g { get; set; }
        public double FatPer100g { get; set; }

        //      أقل وأكتر كمية منطقية للحصة الواحدة بالجرام
        // بتمنع الخطة تقولك كل 600 جرام فراخ في وجبة واحدة
        public int MinGrams { get; set; }
        public int MaxGrams { get; set; }
    }
}
