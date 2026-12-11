using HealthyPlatform.Application.DTOs.Notification;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.Interfaces.NotificationService
{
    public interface INotificationService
    {
        // titleEn و messageEn اختياريين (النص الإنجليزي)، و dedupeKey بيمنع تكرار نفس الإشعار
        Task CreateAsync(string userId, string title, string message, string type, string? link = null,
            string? titleEn = null, string? messageEn = null, string? dedupeKey = null);
        Task<List<NotificationDto>> GetMineAsync(string userId);
        Task<int> GetUnreadCountAsync(string userId);
        Task<bool> MarkAsReadAsync(int id, string userId);

    }
}
