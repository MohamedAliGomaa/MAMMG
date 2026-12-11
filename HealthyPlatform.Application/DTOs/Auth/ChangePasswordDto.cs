using System.ComponentModel.DataAnnotations;

namespace HealthyPlatform.Application.DTOs.Auth
{
    // اللي الفرونت بيبعته لتغيير كلمة السر وهو مسجل دخول
    public class ChangePasswordDto
    {
        [Required(ErrorMessage = "كلمة السر الحالية مطلوبة")]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "كلمة السر الجديدة مطلوبة")]
        [MinLength(8, ErrorMessage = "كلمة السر يجب ألا تقل عن 8 أحرف")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "تأكيد كلمة السر مطلوب")]
        [Compare("NewPassword", ErrorMessage = "كلمة السر الجديدة وتأكيدها غير متطابقين")]
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }
}
