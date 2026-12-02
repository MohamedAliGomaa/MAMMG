using HealthyPlatform.Application.DTOs.Notification;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.Interfaces.NotificationService
{
    public interface INotificationPusher
    {
        Task PushAsync(string userId, NotificationDto notification);

    }
}
