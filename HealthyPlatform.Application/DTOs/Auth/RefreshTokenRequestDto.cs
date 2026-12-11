using System.ComponentModel.DataAnnotations;

namespace HealthyPlatform.Application.DTOs.Auth
{
    /// <summary>بودي POST /api/Auth/refresh.</summary>
    public class RefreshTokenRequestDto
    {
        /// <summary>توكن التجديد اللي رجع من login أو من refresh سابق.</summary>
        [Required(ErrorMessage = "توكن التجديد مطلوب")]
        public string RefreshToken { get; set; } = string.Empty;
    }
}
