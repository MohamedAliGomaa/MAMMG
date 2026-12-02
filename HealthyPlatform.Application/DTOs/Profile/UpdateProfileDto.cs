using HealthyPlatform.Domain.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace HealthyPlatform.Application.DTOs.Profile
{
    public class UpdateProfileDto
    {
        [Required(ErrorMessage = "الجنس مطلوب")]
        [Range(1, 2, ErrorMessage = "برجاء اختيار جنس صحيح (1: Male, 2: Female)")]
        public Gender? Gender { get; set; } // 👈 إضافة ? تجعل [Required] يمسك الحقل الغائب

        [Required(ErrorMessage = "الطول مطلوب")]
        [Range(50, 250, ErrorMessage = "الطول يجب أن يكون بين 50 و 250 سم")]
        public decimal? HeightCm { get; set; } // 👈 إضافة ? تمنع القيمة الافتراضية 0.00

        [Required(ErrorMessage = "الوزن المستهدف مطلوب")]
        [Range(20, 300, ErrorMessage = "الوزن المستهدف يجب أن يكون بين 20 و 300 كجم")]
        public decimal? TargetWeightKg { get; set; }

        [Range(20, 300, ErrorMessage = "الوزن الحالي يجب أن يكون بين 20 و 300 كجم")]
        public decimal? CurrentWeightKg { get; set; }

        [Required(ErrorMessage = "مستوى النشاط مطلوب")]
        [Range(1, 5, ErrorMessage = "مستوى النشاط يجب أن يكون برقم بين 1 و 5")]
        public ActivityLevel? ActivityLevel { get; set; } // 👈 يمنع إرسال 0

        [Required(ErrorMessage = "الهدف مطلوب")]
        [Range(1, 3, ErrorMessage = "الهدف يجب أن يكون برقم بين 1 و 3")]
        public Goal? Goal { get; set; } // 👈 يمنع إرسال 0

    }
}