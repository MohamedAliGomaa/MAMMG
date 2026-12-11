using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.Interfaces.NotificationService;
using HealthyPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace HealthyPlatform.Infrastructure.BackgroundJobs
{
    // تذكير الضغط والسكر: لو المستخدم لسه مسجلش ضغط أو سكر النهاردة، نبعته إشعار مرة واحدة بس في اليوم
    public class VitalsReminderWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<VitalsReminderWorker> _logger;

        // بنبدأ التذكير من 6 مساءً بتوقيت مصر (زي تذكير المياه)، مش أول اليوم
        private const int ReminderHour = 18;

        // الـ Worker بيصحى كل 10 دقايق، والتكرار نفسه ممنوع بمفتاح منع التكرار
        private static readonly TimeSpan Interval = TimeSpan.FromMinutes(10);

        public VitalsReminderWorker(IServiceScopeFactory scopeFactory, ILogger<VitalsReminderWorker> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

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
                    _logger.LogError(ex, "Vitals reminder cycle failed");
                }

                await Task.Delay(Interval, stoppingToken);
            }
        }

        private async Task SendRemindersAsync(CancellationToken ct)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var notifications = scope.ServiceProvider.GetRequiredService<INotificationService>();

            var today = EgyptTime.TodayLocal();
            var (startUtc, endUtc) = EgyptTime.DayRangeUtc(today);

            // مفتاح اليوم بيتحط في DedupeKey عشان كل نوع قراءة يتذكر مرة واحدة بس في اليوم
            var dayKey = today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            // بنبعت التذكير للمستخدمين اللي بيسجلوا ضغط أو سكر أصلًا
            // (مش هنزن على حد لسه مسجلش أي قراءة قبل كده)
            var trackedUserIds = await db.BloodPressureLogs
                .Select(b => b.UserId)
                .Union(db.BloodSugarLogs.Select(b => b.UserId))
                .ToListAsync(ct);

            if (trackedUserIds.Count == 0) return;

            // مين سجل ضغط النهاردة ومين سجل سكر النهاردة (بتوقيت مصر)
            var pressureToday = await db.BloodPressureLogs
                .Where(b => b.MeasuredAt >= startUtc && b.MeasuredAt < endUtc)
                .Select(b => b.UserId)
                .Distinct()
                .ToListAsync(ct);

            var sugarToday = await db.BloodSugarLogs
                .Where(b => b.MeasuredAt >= startUtc && b.MeasuredAt < endUtc)
                .Select(b => b.UserId)
                .Distinct()
                .ToListAsync(ct);

            var hasPressure = pressureToday.ToHashSet();
            var hasSugar = sugarToday.ToHashSet();

            foreach (var userId in trackedUserIds)
            {
                if (!hasPressure.Contains(userId))
                {
                    await notifications.CreateAsync(
                        userId,
                        "تذكير بقياس الضغط",
                        "لسه ماسجّلتش ضغط النهاردة، قيسه وسجّله!",
                        "VitalsReminder",
                        NotificationLinks.Medical,
                        "Blood pressure reminder",
                        "You haven't logged your blood pressure today. Measure it and log it!",
                        $"vitals:pressure:{dayKey}");
                }

                if (!hasSugar.Contains(userId))
                {
                    await notifications.CreateAsync(
                        userId,
                        "تذكير بقياس السكر",
                        "لسه ماسجّلتش سكر النهاردة، قيسه وسجّله!",
                        "VitalsReminder",
                        NotificationLinks.Medical,
                        "Blood sugar reminder",
                        "You haven't logged your blood sugar today. Measure it and log it!",
                        $"vitals:sugar:{dayKey}");
                }
            }
        }
    }
}
