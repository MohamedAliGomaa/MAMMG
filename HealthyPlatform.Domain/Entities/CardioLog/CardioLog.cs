using HealthyPlatform.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Domain.Entities.CardioLog
{

    // جلسة كارديو واحدة: صف واحد لكل مستخدم في كل يوم
    public class CardioLog
    {
        public int Id { get; set; }

        // صاحب الجلسة
        public string UserId { get; set; } = string.Empty;

        // تاريخ الجلسة بتوقيت مصر من غير وقت
        // السيرفر هو اللي بيحدده (النهاردة) والفرونت مبيبعتوش
        public DateTime Date { get; set; }

        // مدة الكارديو بالدقايق: المستخدم بيختارها والسيرفر بيفحصها (5 إلى 300)
        public int DurationMinutes { get; set; }

        // نوع النشاط (Indoor / Outdoor / Bodyweight) - اختياري عشان السجلات القديمة
        public CardioActivityType? ActivityType { get; set; }

        // المسافة بالكيلومتر (اختياري)
        public double? DistanceKm { get; set; }

        // السعرات المحروقة (اختياري)
        public int? Calories { get; set; }
    }
}
