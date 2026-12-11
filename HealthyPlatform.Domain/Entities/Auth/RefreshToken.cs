using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthyPlatform.Domain.Entities.Auth
{
    // توكن تجديد الجلسة
    // بنخزن الـ hash بتاعه بس (SHA-256 بصيغة hex) عشان لو الداتابيز اتقريت مفيش توكن صالح يتسرق
    public class RefreshToken
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        // SHA-256 للتوكن اللي اتبعت للعميل (hex، 64 حرف)
        public string TokenHash { get; set; } = string.Empty;

        public DateTime ExpiresAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // وقت الإلغاء (logout أو تدوير التوكن)
        public DateTime? RevokedAt { get; set; }

        // التوكن اللي حل مكانه بعد التدوير (للتتبع)
        public string? ReplacedByTokenHash { get; set; }

        [NotMapped]
        public bool IsActive => RevokedAt == null && ExpiresAt > DateTime.UtcNow;
    }
}
