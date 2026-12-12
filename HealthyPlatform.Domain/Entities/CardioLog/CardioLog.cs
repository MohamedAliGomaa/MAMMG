using HealthyPlatform.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Domain.Entities.CardioLog
{

    // جلسة كارديو واحدة: صف واحد لكل جلسة (مش صف واحد لكل يوم)
    // المستخدم ممكن يسجل أكتر من جلسة في نفس اليوم، وكل واحدة ليها نوعها ووقتها وتفاصيلها
    public class CardioLog
    {
        public int Id { get; set; }

        // صاحب الجلسة
        public string UserId { get; set; } = string.Empty;

        // تاريخ اليوم اللي اتعملت فيه الجلسة بتوقيت مصر (من غير وقت)
        // بيتحسب من PerformedAt، وبيستخدم في تجميع اليوم والأسبوع والداشبورد
        public DateTime Date { get; set; }

        // وقت الجلسة بالظبط (بنخزنه UTC زي باقي الأوقات في المشروع)
        // السيرفر بيحدده من اللي الفرونت بيبعته، ومينفعش يكون في المستقبل
        public DateTime PerformedAt { get; set; }

        // مدة الجلسة بالدقايق
        public int DurationMinutes { get; set; }

        // نوع النشاط (Indoor / Outdoor / Bodyweight) - اختياري عشان السجلات القديمة
        public CardioActivityType? ActivityType { get; set; }

        // النشاط بالتفصيل جوه النوع (زي walking أو running جوه Outdoor)
        // جاي من كتالوج تطبيق الفلاتر، وبنخزنه زي ما هو عشان الجلسة ترجع زي ما هي على أي جهاز
        public string? ActivityId { get; set; }

        // الـ MET اللي السعرات اتحسبت بيه وقت الجلسة
        // بنخزنه مع الجلسة عشان لو الكتالوج اتعدل بعدين السعرات القديمة متتغيرش
        public double? Met { get; set; }

        // الوزن اللي السعرات اتحسبت بيه (اختياري) - decimal زي باقي أوزان المشروع
        public decimal? WeightKg { get; set; }

        // المسافة بالكيلومتر (اختياري)
        public double? DistanceKm { get; set; }

        // السعرات المحروقة (اختياري)
        public int? Calories { get; set; }
    }
}
