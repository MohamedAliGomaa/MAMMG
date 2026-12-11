using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.Interfaces.NotificationService;
using HealthyPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HealthyPlatform.Infrastructure.Services.Water.WaterService;

namespace HealthyPlatform.Infrastructure.BackgroundJobs
{
    public class WaterReminderWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<WaterReminderWorker> _logger;
        private const int ReminderHour = 18; // 6 مساءً بتوقيت مصر
        //السطر ده معناه إننا بنحدد الفترة الزمنية اللي الـ Worker هيكرر فيها شغله، وهي كل 10 دقائق.
        private static readonly TimeSpan Interval = TimeSpan.FromMinutes(10);

        public WaterReminderWorker(IServiceScopeFactory scopeFactory, ILogger<WaterReminderWorker> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        //ExecuteAsync هي المسؤولة عن تشغيل الـ Worker وتنظيم تكرار عمله.
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    if (EgyptTime.NowLocal().Hour >= ReminderHour)
                    {
                        await SendRemindersAsync(stoppingToken);
                    }
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    // أي error ميوقفش الـ Service كله
                    _logger.LogError(ex, "Water reminder cycle failed");
                }

                await Task.Delay(Interval, stoppingToken);
            }
        }


        private async Task SendRemindersAsync(CancellationToken ct)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var notifications = scope.ServiceProvider.GetRequiredService<INotificationService>();

            var (startUtc, endUtc) = EgyptTime.DayRangeUtc(EgyptTime.TodayLocal());

            // مستخدمين عندهم هدف مياه، ومسجّلوش مياه النهاردة، وماخدوش تذكير النهاردة
            var userIds = await db.UserProfiles
                .Where(p => p.DailyWaterGoalMl > 0)
                .Where(p => !db.WaterLogs.Any(w =>
                    w.UserId == p.UserId && w.LoggedAt >= startUtc && w.LoggedAt < endUtc))
                .Where(p => !db.Notifications.Any(n =>
                    n.UserId == p.UserId && n.Type == "WaterReminder" &&
                    n.CreatedAt >= startUtc && n.CreatedAt < endUtc))
                .Select(p => p.UserId)
                .ToListAsync(ct); 

            foreach (var userId in userIds)
            {
                await notifications.CreateAsync(
                    userId,
                    "تذكير المياه 💧",
                    "لسه ماسجّلتش مياه النهاردة، اشرب كوباية وسجّلها!",
                    "WaterReminder",
                    NotificationLinks.Water,
                    "Water reminder 💧",
                    "You haven't logged any water today. Drink a glass and log it!");
            }
        }


    }
}
