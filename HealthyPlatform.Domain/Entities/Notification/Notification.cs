using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Domain.Entities.Notification
{
    public class Notification
    {
        public int Id { get; set; }
        public string UserId { get; set; } = default!;
        public string Title { get; set; } = default!;
        public string Message { get; set; } = default!;
        public string Type { get; set; } = "General";
        public bool IsRead { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string? Link { get; set; }   

        // النص الإنجليزي للإشعار (اختياري): الإشعارات القديمة ملهاش نص إنجليزي
        public string? TitleEn { get; set; }
        public string? MessageEn { get; set; }

        // مفتاح منع التكرار: إشعار واحد بس لكل مستخدم بنفس المفتاح
        // (زي "vitals:pressure:2026-12-11")، وnull للإشعارات العادية
        public string? DedupeKey { get; set; }

    }
}
