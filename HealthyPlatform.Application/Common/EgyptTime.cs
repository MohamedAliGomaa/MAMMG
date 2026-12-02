using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.Common
{
    // أدوات توقيت مصر: "النهاردة" بيتحسب بتوقيت المستخدم مش UTC
    public static class EgyptTime
    {
        private static readonly TimeZoneInfo Zone = FindZone();

        // اسم التوقيت بيختلف بين الأنظمة (Linux / Windows) فبنجرب الاتنين
        private static TimeZoneInfo FindZone()
        {
            try { return TimeZoneInfo.FindSystemTimeZoneById("Africa/Cairo"); }
            catch (TimeZoneNotFoundException) { return TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time"); }
        }

        // تاريخ النهاردة بتوقيت مصر (من غير وقت)
        public static DateTime TodayLocal() =>
            TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Zone).Date;

        // الوقت الحالي بتوقيت مصر (تاريخ + ساعة)
        public static DateTime NowLocal() =>
            TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Zone);

        // جديد: بيحوّل وقت UTC (زي LoggedAt المتخزن في الداتابيز) لتوقيت مصر
        public static DateTime ToLocal(DateTime utc) =>
            TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Zone);

        // بداية ونهاية يوم معين بتوقيت مصر، محوّلين لـ UTC
        // عشان نقارن بيهم مع LoggedAt المتخزن في الداتابيز بـ UTC
        public static (DateTime StartUtc, DateTime EndUtc) DayRangeUtc(DateTime localDate)
        {
            var start = DateTime.SpecifyKind(localDate.Date, DateTimeKind.Unspecified);
            return (LocalToUtc(start), LocalToUtc(start.AddDays(1)));
        }

        private static DateTime LocalToUtc(DateTime local)
        {
            // لو الساعة دي مش موجودة (يوم تغيير التوقيت الصيفي) نزودها ساعة
            if (Zone.IsInvalidTime(local)) local = local.AddHours(1);
            return TimeZoneInfo.ConvertTimeToUtc(local, Zone);
        }

    }
}
