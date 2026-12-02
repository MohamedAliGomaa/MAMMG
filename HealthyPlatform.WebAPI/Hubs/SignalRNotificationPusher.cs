using HealthyPlatform.Application.DTOs.Notification;
using HealthyPlatform.Application.Interfaces.NotificationService;
using Microsoft.AspNetCore.SignalR;

namespace HealthyPlatform.WebAPI.Hubs
{
    public class SignalRNotificationPusher : INotificationPusher
    {
        private readonly IHubContext<NotificationHub> _hub;

        public SignalRNotificationPusher(IHubContext<NotificationHub>hub)
        {
            _hub = hub;
        }


        public Task PushAsync(string userId, NotificationDto notification)
        {
            return _hub.Clients.User(userId).SendAsync("ReceiveNotification", notification);
        }


    }
}
