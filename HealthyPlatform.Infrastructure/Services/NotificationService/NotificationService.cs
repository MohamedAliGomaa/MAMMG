using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Notification;
using HealthyPlatform.Application.Interfaces.NotificationService;
using HealthyPlatform.Domain.Entities;
using HealthyPlatform.Domain.Entities.Notification;
using HealthyPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Infrastructure.Services.NotificationService
{
    public class NotificationService: INotificationService
    {
        private readonly ApplicationDbContext _context;
        private readonly INotificationPusher _pusher;

        public NotificationService(ApplicationDbContext context, INotificationPusher pusher )
        {
            _context = context;
            _pusher = pusher;
        }

        public async Task CreateAsync(string userId , string title , string message , string type, string? link = null)
        {
            var notification = new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                Type = type,
                Link = link
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            // بعد الحفظ، نبعت الإشعار لحظيًا. لو SignalR فشل، الإشعار محفوظ فعلًا في الداتابيز.
            try
            {
                await _pusher.PushAsync(userId, new NotificationDto
                {
                    Id = notification.Id,
                    Title = notification.Title,
                    Message = notification.Message,
                    Type = notification.Type,
                    Link = notification.Link,
                    IsRead = notification.IsRead,
                    CreatedAt = notification.CreatedAt
                });
            }
            catch
            {
                // مش بنوقف العملية لو الـ push فشل، الداتابيز هي مصدر الحقيقة
            }

        }

        public async Task<List<NotificationDto>> GetMineAsync(string userId)
        {
            return await _context.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .Take(50)
                .Select(n => new NotificationDto
                {
                    Id = n.Id,
                    Title = n.Title,
                    Message = n.Message,
                    Type = n.Type,
                    Link = n.Link,
                    IsRead = n.IsRead,
                    CreatedAt = n.CreatedAt
                })
                .ToListAsync();
        }


        public async Task<int>GetUnreadCountAsync(string userId)
        {
            return await _context.Notifications
                .CountAsync(n => n.UserId == userId && !n.IsRead);
        }

        public async Task<bool>MarkAsReadAsync(int id , string userId)
        {
            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);

            if(notification == null)
                return false;   

            notification.IsRead = true; 
            await _context.SaveChangesAsync();  
            return true;
        }




      



    }
}
