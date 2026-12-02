using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.DTOs.Cardio
{
    // حالة الكارديو النهاردة: بيغذي زرار Done وكروت الداشبورد (Cardio Activity وStay Active)
    public class CardioTodayDto
     {
        // هل المستخدم علّم Done النهاردة (يعني فيه جلسة اتسجلت)
        public bool IsDone { get; set; }

        // مدة جلسة النهاردة بالدقايق
        // null لو مفيش جلسة النهاردة: الفرونت يعرض 0 أو فاضي
        public int? DurationMinutes { get; set; }


    }
}
