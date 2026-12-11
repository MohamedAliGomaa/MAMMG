using System;

namespace HealthyPlatform.Application.DTOs.Auth
{
    /// <summary>رد POST /api/Auth/refresh.</summary>
    public class RefreshTokenResponseDto
    {
        /// <summary>توكن وصول جديد (JWT).</summary>
        public string AccessToken { get; set; } = string.Empty;

        /// <summary>توكن تجديد جديد. التوكن القديم بيتلغي بعد الاستخدام.</summary>
        public string RefreshToken { get; set; } = string.Empty;

        /// <summary>تاريخ انتهاء توكن التجديد الجديد (UTC).</summary>
        public DateTime RefreshTokenExpiresAt { get; set; }
    }
}
