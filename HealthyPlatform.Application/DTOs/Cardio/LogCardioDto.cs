using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.DTOs.Cardio
{
    // اللي الفرونت بيبعته لما المستخدم يعلّم Done على الكارديو ويختار المدة
    // التاريخ مش بيتبعت: السيرفر بيحط النهاردة بتوقيت مصر، فمفيش تسجيل لأيام فاتت
    public class LogCardioDto
    {
        // مدة الكارديو بالدقايق، من 5 لـ 300
        // int? عشان لو الفرونت مبعتهاش، الـ [Required] تكتشف وترجع 400
        [Required(ErrorMessage = "مدة الكارديو مطلوبة")]
        [Range(5, 300, ErrorMessage = "مدة الكارديو لازم تكون بين 5 و300 دقيقة")]
        public int? DurationMinutes { get; set; }
    }
}
