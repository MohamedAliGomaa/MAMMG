using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.DTOs.Cardio
{

    // يوم واحد في الرسم الأسبوعي (عمود الكارديو في Weekly Activity)
    public class CardioDayDto
    {
        // تاريخ اليوم بصيغة "2026-11-25"
        // نص مش DateTime عشان الفرونت ميحوّلوش بتوقيت الجهاز ويظهر يوم غلط
        // والفرونت يطلع منه اسم اليوم (Wed) من غير ما يثبّت الأسماء في أماكنها
        public string Date { get; set; } = string.Empty;

        // مدة كارديو اليوم بالدقايق
        // null لو اليوم مفيهوش جلسة: الفرونت يسيب العمود فاضي
        public int? DurationMinutes { get; set; }
    }
}
