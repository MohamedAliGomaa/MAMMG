using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.DTOs.Auth
{
    /// <summary>
    /// رد تسجيل الدخول / تأكيد التسجيل / Google login.
    /// </summary>
    public class AuthResponseDto
    {
        /// <summary>توكن الوصول (JWT). بيتبعت في هيدر Authorization: Bearer.</summary>
        public string Token { get; set; } = string.Empty;

        /// <summary>توكن تجديد الجلسة. بيتبعت لـ POST /api/Auth/refresh عشان تجيب توكن جديد.</summary>
        public string RefreshToken { get; set; } = string.Empty;

        /// <summary>تاريخ انتهاء توكن التجديد (UTC).</summary>
        public DateTime? RefreshTokenExpiresAt { get; set; }

        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        // هل المستخدم جديد وسجل لأول مرة؟
        public bool IsNewUser { get; set; } = false;
    }
}
