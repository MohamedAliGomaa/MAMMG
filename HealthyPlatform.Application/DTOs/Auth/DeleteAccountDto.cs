using System.ComponentModel.DataAnnotations;

namespace HealthyPlatform.Application.DTOs.Auth
{
    /// <summary>بودي DELETE /api/Auth/account.</summary>
    public class DeleteAccountDto
    {
        /// <summary>كلمة السر الحالية (تأكيد قبل الحذف).</summary>
        [Required(ErrorMessage = "كلمة السر مطلوبة")]
        public string Password { get; set; } = string.Empty;
    }
}
