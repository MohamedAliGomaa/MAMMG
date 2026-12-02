using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace HealthyPlatform.Domain.Entities.Water
{
    public class WaterLog
    {
        public int Id { get; set; }

        // صاحب السجل
        public string UserId { get; set; } = string.Empty;

        // الكمية بالمللي
        public int AmountMl { get; set; }

        // وقت التسجيل (بنخزنه UTC وبنحوله لتوقيت مصر وقت الحساب)
        public DateTime LoggedAt { get; set; } = DateTime.UtcNow;

    }
}
