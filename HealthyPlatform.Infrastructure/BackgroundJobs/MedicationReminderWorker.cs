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
    // تذكير الأدوية: كل 10 دقايق بيدور على المواعيد اللي عدّت دلوقتي ومحدش علّمها كجرعة متاخدة
    public class MedicationReminderWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<MedicationReminderWorker> _logger;

        // كل 10 دقايق، ودي نفس نافذة الـ Worker: الموعد اللي عدّى من أكتر من 10 دقايق ميتكررش
        private const int IntervalMinutes = 10;
        private static readonly TimeSpan Interval = TimeSpan.FromMinutes(IntervalMinutes);

        public MedicationReminderWorker(IServiceScopeFactory scopeFactory, ILogger<MedicationReminderWorker> logger)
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
                    await SendRemindersAsync(stoppingToken);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    // أي error ميوقفش الـ Service كله
                    _logger.LogError(ex, "Medication reminder cycle failed");
                }

                await Task.Delay(Interval, stoppingToken);
            }
        }

        private async Task SendRemindersAsync(CancellationToken ct)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var notifications = scope.ServiceProvider.GetRequiredService<INotificationService>();

            // الوقت الحالي بتوقيت مصر، و"النهاردة" بتوقيت مصر زي باقي المشروع
            var now = EgyptTime.NowLocal();
            var today = now.Date;
            var windowStart = now.AddMinutes(-IntervalMinutes);

            var dayKey = today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            // الأدوية اللي المستخدم طالب تذكير بيها
            var medications = await db.Medications
                .Where(m => m.Remind)
                .ToListAsync(ct);

            if (medications.Count == 0) return;

            var medicationIds = medications.Select(m => m.Id).ToList();

            // الجرعات اللي اتعلّمت النهاردة، عشان منبعتش تذكير لحاجة اتاخدت
            var takenDoses = await db.MedicationDoses
                .Where(d => d.Date == today && medicationIds.Contains(d.MedicationId))
                .Select(d => new { d.MedicationId, d.Time })
                .ToListAsync(ct);

            var taken = takenDoses
                .Select(d => $"{d.MedicationId}|{d.Time}")
                .ToHashSet();

            foreach (var medication in medications)
            {
                foreach (var time in medication.Times)
                {
                    if (!TimeSpan.TryParseExact(time, @"hh\:mm", CultureInfo.InvariantCulture, out var parsed))
                        continue;

                    var scheduled = today.Add(parsed);

                    // الموعد لسه ماجاش، أو عدّى من زمان (أكتر من دورة الـ Worker) فمش تذكير دلوقتي
                    if (scheduled > now || scheduled < windowStart) continue;

                    if (taken.Contains($"{medication.Id}|{time}")) continue;

                    await notifications.CreateAsync(
                        medication.UserId,
                        "تذكير بالدواء 💊",
                        $"وقت جرعة {medication.Name} ({medication.Dose})، متنساهاش!",
                        "MedicationReminder",
                        NotificationLinks.Medical,
                        "Medication reminder 💊",
                        $"It's time for {medication.Name} ({medication.Dose}). Don't forget it!",
                        $"medication:{medication.Id}:{dayKey}:{time}");
                }
            }
        }
    }
}
