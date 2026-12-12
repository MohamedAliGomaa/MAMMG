using System.ComponentModel.DataAnnotations;

namespace HealthyPlatform.Application.DTOs.Auth
{
    /// <summary>بودي POST /api/Auth/logout.</summary>
    public class LogoutRequestDto
    {
        /// <summary>توكن التجديد اللي عايز تلغيه.</summary>
        [Required(ErrorMessage = "توكن التجديد مطلوب")]
        public string RefreshToken { get; set; } = string.Empty;
    }
}
