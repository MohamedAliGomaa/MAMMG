using HealthyPlatform.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Domain.Entities
{
    // سجل أكل يومي: صف لكل صنف المستخدم علّم عليه "تم الأكل" في يوم معين
    public class MealLog
    {
        public int Id { get; set; }

        // صاحب السجل
        public string UserId { get; set; } = string.Empty;

        // تاريخ اليوم بتوقيت مصر من غير وقت، والسيرفر هو اللي بيحدده
        public DateTime Date { get; set; }

        // وقت الأكل الفعلي (UTC) لو العميل بعته في /api/nutrition/entries
        public DateTime? EatenAt { get; set; }

        // الصنف ده اتاكل في أنهي وجبة (إفطار / غداء / سناك / عشاء)
        public MealType MealType { get; set; }

        // الأكلة نفسها من جدول FoodItems (منها بنجيب الاسم)
        public int FoodItemId { get; set; }
        public FoodItem FoodItem { get; set; } = null!;

        // القيم دي نسخة وقت التعليم، مبتتغيرش لو الخطة اتعدلت بعد كده
        // (مثلاً لو الوزن اتغير وكميات الخطة اتحسبت من جديد)
        public double QuantityInGrams { get; set; }
        public double Calories { get; set; }
        public double Protein { get; set; }
        public double Carbs { get; set; }
        public double Fat { get; set; }
    }
}
