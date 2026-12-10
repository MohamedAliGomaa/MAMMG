using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.DTOs.Nutrition
{

    // يوم واحد في الرسم الأسبوعي (عمود واحد من أعمدة Weekly Calories في الداشبورد)
    public class NutritionDayDto
    {
        // تاريخ اليوم بصيغة "2026-12-09"
        // نص مش DateTime عشان الفرونت ميحوّلوش بتوقيت الجهاز ويظهر يوم غلط
        public string Date { get; set; } = string.Empty;


        // سعرات اليوم اللي المستخدم علّم عليها "تم الأكل"
        // null لو اليوم مفيهوش أكل مسجل: الفرونت يسيب العمود فاضي من غير رقم
        public double? Calories { get; set; }




    }
}
