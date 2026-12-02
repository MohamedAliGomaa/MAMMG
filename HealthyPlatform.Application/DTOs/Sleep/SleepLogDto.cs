using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.DTOs.Sleep
{
    public class SleepLogDto
    {

        // رقم السجل: الفرونت هيحتاجه لما نعمل Edit وDelete
        public int Id { get; set; }

        // تاريخ اليوم بصيغة "2026-10-27"
        // نص مش DateTime عشان الفرونت ميحوّلوش بتوقيت الجهاز ويظهر يوم غلط
        public string SleepDate { get; set; } = string.Empty;

        // ميعاد النوم والصحيان بصيغة 24 ساعة "21:00" و"09:00"
        public string Bedtime { get; set; } = string.Empty;
        public string WakeTime { get; set; } = string.Empty;

        // المدة بالدقايق (720 = 12h)، اللي السيرفر حسبها، والفرونت يكتبها "12h 0m"
        public int DurationMinutes { get; set; }

        // جودة النوم كرقم: 1 Poor و2 Average و3 Good و4 Excellent
        // int مش Enum عشان نضمن إنها ترجع رقم، والفرونت يحوّله للاسم في الشارة
        public int Quality { get; set; }

    }
}
