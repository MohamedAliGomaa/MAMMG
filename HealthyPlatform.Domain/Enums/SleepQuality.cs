using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Domain.Enums
{

    // جودة النوم: الاختيارات الأربعة في قايمة Sleep Quality
    // الرقم هو اللي بيتبعت من الفرونت وبيتخزن في الداتابيز (من الأقل للأحسن)
    public enum SleepQuality
    {
        Poor = 1,
        Average = 2,
        Good = 3,
        Excellent = 4,
    }
}
