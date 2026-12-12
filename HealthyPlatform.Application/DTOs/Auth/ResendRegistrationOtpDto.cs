using System.ComponentModel.DataAnnotations;

namespace HealthyPlatform.Application.DTOs.Auth
{
    /// <summary>بودي POST /api/Auth/resend-registration-otp.</summary>
    public class ResendRegistrationOtpDto
    {
        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة")]
        public string Email { get; set; } = string.Empty;
    }
}
