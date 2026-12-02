using HealthyPlatform.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.DTOs.Sleep
{
    public class LogSleepDto
    {
        [Required(ErrorMessage = "تاريخ النوم مطلوب")]
        public DateTime? SleepDate { get; set; }


        // ميعاد النوم بصيغة 24 ساعة "23:00:00"
        [Required(ErrorMessage = "ميعاد النوم مطلوب")]
        public TimeSpan? Bedtime { get; set; }


        // ميعاد الصحيان بصيغة 24 ساعة "07:00:00"
        [Required(ErrorMessage = "ميعاد الصحيان مطلوب")]
        public TimeSpan? WakeTime { get; set; }


        // جودة النوم: رقم من 1 إلى 4 (1 Poor و2 Average و3 Good و4 Excellent)
        // EnumDataType بيرفض أي رقم برّه الأربعة (زي 7)، لأن الـ Enum بيقبل أي رقم لوحده
        [Required(ErrorMessage = "جودة النوم مطلوبة")]
        [EnumDataType(typeof(SleepQuality), ErrorMessage = "جودة النوم لازم تكون رقم من 1 إلى 4")]
        public SleepQuality? Quality { get; set; }

    }
}
