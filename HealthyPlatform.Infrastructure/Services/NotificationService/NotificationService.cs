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

        public async Task CreateAsync(string userId , string title , string message , string type, string? link = null,
            string? titleEn = null, string? messageEn = null, string? dedupeKey = null)
        {
            var notification = new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                Type = type,
                Link = link,
                TitleEn = titleEn,
                MessageEn = messageEn,
                DedupeKey = dedupeKey
            };

            _context.Notifications.Add(notification);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (dedupeKey != null && IsDuplicateKey(ex))
            {
                // الإشعار ده اتبعت قبل كده: الـ Index الفريد على (UserId, DedupeKey) رفض التكرار
                // فبنشيل المحاولة ونرجع من غير ما نرمي خطأ
                _context.Entry(notification).State = EntityState.Detached;
                return;
            }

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
                    TitleEn = notification.TitleEn,
                    MessageEn = notification.MessageEn,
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
                    TitleEn = n.TitleEn,
                    MessageEn = n.MessageEn,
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




        // أخطاء SQL Server بتاعة تكرار مفتاح فريد: 2601 (index فريد) و2627 (constraint فريد)
        private static bool IsDuplicateKey(DbUpdateException ex) =>
            ex.InnerException is Microsoft.Data.SqlClient.SqlException sql &&
            (sql.Number == 2601 || sql.Number == 2627);

    }
}
