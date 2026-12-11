using HealthyPlatform.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Domain.Entities.Sleep
{
    public class SleepLog
    {
        public int Id { get; set; } 

        public string UserId { get; set; }  = string.Empty;

        // تاريخ اليوم (تاريخ ميعاد النوم) من غير وقت
        // السيرفر هيخزنه دايماً بالساعة 00:00 عن طريق .Date
        public DateTime SleepDate { get; set; }

        // ميعاد النوم وميعاد الصحيان (ساعات ودقايق من غير تاريخ)
        public TimeSpan Bedtime { get; set; }
        public TimeSpan WakeTime { get; set; }


        // المدة بالدقايق (480 = 8 ساعات)، بتتحسب وقت الحفظ ومبتجيش من الفرونت
        public int DurationMinutes { get; set; }


        // جودة النوم: Poor أو Average أو Good أو Excellent
        public SleepQuality Quality { get; set; }


        // ملاحظات المستخدم على النومة (اختياري، بحد أقصى 500 حرف)
        public string? Note { get; set; }




    }
}
