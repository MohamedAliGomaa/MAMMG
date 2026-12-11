using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.DTOs.Notification
{
    public class NotificationDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = default!;
        public string Message { get; set; } = default!;
        public string Type { get; set; } = default!;
        public bool IsRead { get; set; }
        public string? Link { get; set; }

        // النص الإنجليزي (null للإشعارات القديمة)
        public string? TitleEn { get; set; }
        public string? MessageEn { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
