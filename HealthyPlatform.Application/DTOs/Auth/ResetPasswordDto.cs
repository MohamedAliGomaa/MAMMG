using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.DTOs.Auth
{
    public class ResetPasswordDto
    {
        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "رمز التعيين مطلوب")]
        public string Token { get; set; } = string.Empty; // 👈 يُستلم من خطوة verify-otp


        [Required(ErrorMessage = "كلمة السر الجديدة مطلوبة")]
        [MinLength(8, ErrorMessage = "كلمة السر يجب ألا تقل عن 8 أحرف")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "تأكيد كلمة السر مطلوب")]
        [Compare("NewPassword", ErrorMessage = "كلمة السر الجديدة وتأكيدها غير متطابقين")]
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }
}
