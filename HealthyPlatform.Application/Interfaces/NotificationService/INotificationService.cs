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
        Task CreateAsync(string userId, string title, string message, string type, string? link = null);
        Task<List<NotificationDto>> GetMineAsync(string userId);
        Task<int> GetUnreadCountAsync(string userId);
        Task<bool> MarkAsReadAsync(int id, string userId);

    }
}
