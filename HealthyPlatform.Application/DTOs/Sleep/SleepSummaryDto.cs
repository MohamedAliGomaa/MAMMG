using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.DTOs.Sleep
{
    public class SleepSummaryDto
    {
        // Average Sleep: متوسط مدد كل السجلات المحفوظة بالدقايق (520 = 8h 40m)
        // لو مفيش سجلات بيرجع 0
        public int AverageSleepMinutes { get; set; }

        // Daily Sleep Goal: هدف النوم اليومي بالدقايق (480 = 8 ساعات)
        // السيرفر هو اللي بيرجعه عشان نقدر نغيره بعدين من غير تعديل في الفرونت
        public int DailySleepGoalMinutes { get; set; }

        // Sleep Records: عدد السجلات المحفوظة
        public int RecordsCount { get; set; }

        // النسبة: المتوسط ÷ الهدف (ممكن تعدي 100، والفرونت يقص الشريط على 100%)
        // لو مفيش سجلات بيرجع 0
        public double GoalPercent { get; set; }

        // الحالة: الفرونت بيختار منها الجملة اللي تحت العنوان
        // القيم: "NoData" (مفيش سجلات) أو "Below" (أقل من الموصى به)
        // أو "Within" (في النطاق) أو "Above" (أكتر من الموصى به)
        public string Status { get; set; } = "NoData";
    }
}
