using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Cardio;
using HealthyPlatform.Application.Interfaces.ICardioService;
using HealthyPlatform.Domain.Entities.CardioLog;
using HealthyPlatform.Domain.Enums;
using HealthyPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace HealthyPlatform.Infrastructure.Services.CardioService
{
    // الكارديو بيتخزن جلسة جلسة: صف لكل جلسة في جدول CardioLogs
    // و /today و /weekly و /history بيجمعوا من الجلسات دي (مش بيخزنوا صف يومي)
    public class CardioService : ICardioService
    {
        private readonly ApplicationDbContext _context;

        public CardioService(ApplicationDbContext context)
        {
            _context = context; 
        }

        #region GetTodayAsync 
        // بترجع حالة الكارديو النهاردة: إجمالي كل جلسات النهاردة
        public async Task<ApiResponse<CardioTodayDto>> GetTodayAsync(string userId)
        {
            var sessions = await FindTodaySessionsAsync(userId);
            return ApiResponse<CardioTodayDto>.Success(BuildTodayDto(sessions));
        }
        #endregion

        #region SaveTodayAsync 

        // الداشبورد القديم بيسجل "كارديو النهاردة" كرقم واحد
        // فبنستبدل جلسات النهاردة بجلسة واحدة بالمدة والنوع اللي اتبعتوا
        // (العميل الجديد يسجل جلسة جلسة بـ POST /api/Cardio بدل الـ endpoint ده)
        public async Task<ApiResponse<CardioTodayDto>> SaveTodayAsync(string userId , LogCardioDto dto)
        {
            var minutes = dto.DurationMinutes!.Value;
            var activityType = ParseActivityType(dto.ActivityType);
            var today = EgyptTime.TodayLocal();

            var existing = await FindTodaySessionsAsync(userId);
            if (existing.Count > 0)
            {
                _context.CardioLogs.RemoveRange(existing);
            }

            _context.CardioLogs.Add(new CardioLog
            {
                UserId = userId,
                Date = today,
                PerformedAt = DateTime.UtcNow,
                DurationMinutes = minutes,
                ActivityType = activityType,
                ActivityId = NormalizeActivityId(dto.ActivityId),
                DistanceKm = dto.DistanceKm,
                Calories = dto.Calories
            });

            await _context.SaveChangesAsync();

            var sessions = await FindTodaySessionsAsync(userId);
            return ApiResponse<CardioTodayDto>.Success(BuildTodayDto(sessions), "تم تسجيل الكارديو بنجاح");
        }

        #endregion

        #region ClearTodayAsync
        // بتشيل علامة Done: بتمسح كل جلسات النهاردة لو موجودة، ومبترفضش لو مفيش
        public async Task<ApiResponse<CardioTodayDto>> ClearTodayAsync(string userId)
        {
            var sessions = await FindTodaySessionsAsync(userId);

            if (sessions.Count > 0)
            {
                _context.CardioLogs.RemoveRange(sessions);

                try 
                {
                    await _context.SaveChangesAsync();
                }
                catch(DbUpdateConcurrencyException)
                {
                    // لو الطلب اتبعت مرتين في نفس اللحظة، التاني هيلاقي الجلسات اتمسحت خلاص
                    // والنتيجة اللي عايزينها (مفيش علامة) متحققة، فمش خطأ
                }
            }
            // بعد المسح (أو لو مكانش فيه جلسات) مفيش Done والمدة null
            return ApiResponse<CardioTodayDto>.Success(new CardioTodayDto(), "تم الغاء علامة الكارديو");
        }
        #endregion

        #region GetWeeklyAsync
        // بترجع إحصائيات آخر 7 أيام (النهاردة هو آخر يوم) ومجموع كل جلسات كل يوم
        public async Task<ApiResponse<CardioWeeklyDto>> GetWeeklyAsync(string userId)
        {
            // آخر 7 أيام: النهاردة بتوقيت مصر، وأول يوم هو النهاردة ناقص 6 أيام
            var today = EgyptTime.TodayLocal();
            var firstDay = today.AddDays(-6);

            // مجموع دقايق كل يوم من جلساته (يوم ممكن يكون فيه أكتر من جلسة)
            var durationsByDate = await _context.CardioLogs
                .Where(c => c.UserId == userId && c.Date >= firstDay && c.Date <= today)
                .GroupBy(c => c.Date)
                .Select(g => new { Date = g.Key, Minutes = g.Sum(c => c.DurationMinutes) })
                .ToDictionaryAsync(x => x.Date, x => x.Minutes);

            // نبني الأيام السبعة من الأقدم للأحدث
            // اليوم اللي مفيهوش جلسة بيرجع null (مش صفر) عشان الفرونت يسيب العمود فاضي
            var days = Enumerable.Range(0, 7)
                .Select(i => firstDay.AddDays(i))
                .Select(date => new CardioDayDto
                {
                    Date = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    DurationMinutes = durationsByDate.TryGetValue(date, out var minutes) ? (int?)minutes : null
                })
                .ToList();

            // Cardio total: مجموع دقايق الأسبوع، وصفر لو مفيش جلسات (مجموع "لا شيء" هو صفر)
            var total = days.Sum(d => d.DurationMinutes ?? 0);

            return ApiResponse<CardioWeeklyDto>.Success(new CardioWeeklyDto
            {
                Days = days,
                TotalMinutes = total
            });
        }
        #endregion

        #region GetHistoryAsync
        // سجل الجلسات في فترة (from و to اختياريين)، من الأقدم للأحدث
        // بقى بيرجع صف لكل جلسة (مش صف لكل يوم) لأن التخزين بقى جلسة جلسة
        public async Task<ApiResponse<List<CardioHistoryDto>>> GetHistoryAsync(string userId, DateTime? from, DateTime? to)
        {
            var logs = await FilterByDateRange(userId, from, to).ToListAsync();

            var sessions = logs.Select(c => new CardioHistoryDto
            {
                Id = c.Id,
                Date = c.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                DurationMinutes = c.DurationMinutes,
                ActivityTypeId = c.ActivityType == null ? (int?)null : (int)c.ActivityType.Value,
                ActivityType = c.ActivityType == null
                    ? null
                    : c.ActivityType.Value.ToString().ToLowerInvariant(),
                ActivityId = c.ActivityId,
                DistanceKm = c.DistanceKm,
                Calories = c.Calories,
                Met = c.Met,
                WeightKg = c.WeightKg == null ? null : (double?)c.WeightKg.Value
            }).ToList();

            return ApiResponse<List<CardioHistoryDto>>.Success(sessions);
        }
        #endregion

        #region CreateSessionAsync
        // بيسجل جلسة كارديو واحدة، وبيرجعها برقمها
        public async Task<ApiResponse<CardioSessionDto>> CreateSessionAsync(string userId, CreateCardioSessionDto dto)
        {
            var performedAt = ResolvePerformedAt(dto.PerformedAt);
            if (performedAt == null)
            {
                return ApiResponse<CardioSessionDto>.Failure("وقت الجلسة لا يمكن أن يكون في المستقبل");
            }

            var session = new CardioLog
            {
                UserId = userId,
                PerformedAt = performedAt.Value,                          // بنخزن UTC دايماً
                Date = EgyptTime.ToLocal(performedAt.Value).Date,          // تاريخ اليوم بتوقيت مصر
                DurationMinutes = dto.DurationMinutes!.Value,              // متحقق منه في الـ DTO
                ActivityType = ParseActivityType(dto.ActivityType),
                ActivityId = NormalizeActivityId(dto.ActivityId),
                Met = dto.Met,
                WeightKg = ToWeight(dto.WeightKg),
                DistanceKm = dto.DistanceKm,
                Calories = dto.Calories
            };

            _context.CardioLogs.Add(session);
            await _context.SaveChangesAsync();

            return ApiResponse<CardioSessionDto>.Success(MapToSessionDto(session), "تم تسجيل جلسة الكارديو بنجاح");
        }
        #endregion

        #region GetSessionsAsync
        // كل جلسات المستخدم في فترة (from و to اختياريين)، من الأقدم للأحدث
        public async Task<ApiResponse<List<CardioSessionDto>>> GetSessionsAsync(string userId, DateTime? from, DateTime? to)
        {
            var logs = await FilterByDateRange(userId, from, to).ToListAsync();

            return ApiResponse<List<CardioSessionDto>>.Success(logs.Select(MapToSessionDto).ToList());
        }
        #endregion

        #region UpdateSessionAsync
        // بتعدّل جلسة موجودة (بس لصاحب الجلسة)، والتعديل بيستبدل بياناتها كلها
        public async Task<ApiResponse<CardioSessionDto>> UpdateSessionAsync(string userId, int id, CreateCardioSessionDto dto)
        {
            var session = await _context.CardioLogs
                .FirstOrDefaultAsync(c => c.UserId == userId && c.Id == id);

            if (session == null)
            {
                return ApiResponse<CardioSessionDto>.Failure("جلسة الكارديو غير موجودة");
            }

            var performedAt = ResolvePerformedAt(dto.PerformedAt);
            if (performedAt == null)
            {
                return ApiResponse<CardioSessionDto>.Failure("وقت الجلسة لا يمكن أن يكون في المستقبل");
            }

            session.PerformedAt = performedAt.Value;
            session.Date = EgyptTime.ToLocal(performedAt.Value).Date;
            session.DurationMinutes = dto.DurationMinutes!.Value;
            session.ActivityType = ParseActivityType(dto.ActivityType);
            session.ActivityId = NormalizeActivityId(dto.ActivityId);
            session.Met = dto.Met;
            session.WeightKg = ToWeight(dto.WeightKg);
            session.DistanceKm = dto.DistanceKm;
            session.Calories = dto.Calories;

            await _context.SaveChangesAsync();

            return ApiResponse<CardioSessionDto>.Success(MapToSessionDto(session), "تم تعديل جلسة الكارديو بنجاح");
        }
        #endregion

        #region DeleteSessionAsync
        // بتمسح جلسة موجودة (بس لصاحب الجلسة)، وبترجع الجلسة اللي اتمسحت
        public async Task<ApiResponse<CardioSessionDto>> DeleteSessionAsync(string userId, int id)
        {
            var session = await _context.CardioLogs
                .FirstOrDefaultAsync(c => c.UserId == userId && c.Id == id);

            if (session == null)
            {
                return ApiResponse<CardioSessionDto>.Failure("جلسة الكارديو غير موجودة");
            }

            var deleted = MapToSessionDto(session);

            _context.CardioLogs.Remove(session);
            await _context.SaveChangesAsync();

            return ApiResponse<CardioSessionDto>.Success(deleted, "تم حذف جلسة الكارديو بنجاح");
        }
        #endregion


        #region Helpers 

        // جلسات النهاردة (بتوقيت مصر) للمستخدم ده
        // الشرط على UserId: كل مستخدم يشوف جلساته بس
        private Task<List<CardioLog>> FindTodaySessionsAsync(string userId)
        {
            var today = EgyptTime.TodayLocal();
            return _context.CardioLogs
                .Where(c => c.UserId == userId && c.Date == today)
                .OrderBy(c => c.PerformedAt)
                .ToListAsync();
        }

        // استعلام جلسات المستخدم في فترة (from و to اختياريين)، من الأقدم للأحدث
        // (تنسيق التاريخ جوه استعلام الداتابيز مش بيتترجم لـ SQL، فبنرتّب بالوقت)
        private IQueryable<CardioLog> FilterByDateRange(string userId, DateTime? from, DateTime? to)
        {
            var query = _context.CardioLogs.Where(c => c.UserId == userId);

            if (from.HasValue)
            {
                var start = from.Value.Date;
                query = query.Where(c => c.Date >= start);
            }

            if (to.HasValue)
            {
                var end = to.Value.Date;
                query = query.Where(c => c.Date <= end);
            }

            return query.OrderBy(c => c.PerformedAt).ThenBy(c => c.Id);
        }

        // إجمالي اليوم من كل جلساته
        // النوع بيرجع بس لو كل جلسات اليوم من نفس النوع (غير كده null - التفاصيل في GET /api/Cardio)
        private static CardioTodayDto BuildTodayDto(List<CardioLog> sessions)
        {
            if (sessions.Count == 0)
            {
                return new CardioTodayDto { IsDone = false, SessionCount = 0 };
            }

            var types = sessions.Select(s => s.ActivityType).Distinct().ToList();
            var singleType = types.Count == 1 ? types[0] : null;

            // المسافة والسعرات: مجموع اللي متسجل بس، وnull لو مفيش ولا جلسة فيها الرقم ده
            double? distance = sessions.Any(s => s.DistanceKm.HasValue)
                ? sessions.Sum(s => s.DistanceKm ?? 0)
                : null;
            int? calories = sessions.Any(s => s.Calories.HasValue)
                ? sessions.Sum(s => s.Calories ?? 0)
                : null;

            return new CardioTodayDto
            {
                IsDone = true,
                SessionCount = sessions.Count,
                DurationMinutes = sessions.Sum(s => s.DurationMinutes),
                ActivityType = singleType?.ToString().ToLowerInvariant(),
                ActivityTypeId = singleType == null ? null : (int)singleType.Value,
                DistanceKm = distance,
                Calories = calories
            };
        }

        // وقت الجلسة: UTC، ومينفعش يكون في المستقبل (نفس قاعدة وقت المياه، بسماحية دقيقة)
        private static DateTime? ResolvePerformedAt(DateTimeOffset? value)
        {
            if (!value.HasValue) return null;

            var utc = value.Value.UtcDateTime;
            if (utc > DateTime.UtcNow.AddMinutes(1)) return null;

            return utc;
        }

        // الوزن بيتخزن decimal(5,2) زي باقي أوزان المشروع، فبنقرّبه لرقمين عشريين
        private static decimal? ToWeight(double? value)
        {
            if (value == null) return null;
            return decimal.Round((decimal)value.Value, 2);
        }

        // معرّف النشاط من كتالوج التطبيق: بنشيل المسافات الزايدة، وفاضي = مفيش نشاط محدد
        private static string? NormalizeActivityId(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            return value.Trim();
        }

        // indoor / outdoor / bodyweight (أو 1 / 2 / 3) ← قيمة الـ enum، وأي حاجة تانية بتتجاهل
        private static CardioActivityType? ParseActivityType(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;

            return value.Trim().ToLowerInvariant() switch
            {
                "indoor" or "1" => CardioActivityType.Indoor,
                "outdoor" or "2" => CardioActivityType.Outdoor,
                "bodyweight" or "3" => CardioActivityType.Bodyweight,
                _ => null
            };
        }

        // الجلسة زي ما بترجع للعميل: الوقت UTC، واليوم والساعة بتوقيت مصر للعرض
        private static CardioSessionDto MapToSessionDto(CardioLog session)
        {
            var local = EgyptTime.ToLocal(session.PerformedAt);

            return new CardioSessionDto
            {
                Id = session.Id,
                ActivityType = session.ActivityType?.ToString().ToLowerInvariant(),
                ActivityTypeId = session.ActivityType == null ? null : (int)session.ActivityType.Value,
                ActivityId = session.ActivityId,
                DurationMinutes = session.DurationMinutes,
                Met = session.Met,
                WeightKg = session.WeightKg == null ? null : (double?)session.WeightKg.Value,
                DistanceKm = session.DistanceKm,
                Calories = session.Calories,
                PerformedAt = DateTime.SpecifyKind(session.PerformedAt, DateTimeKind.Utc),
                Date = local.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                Time = local.ToString("HH:mm", CultureInfo.InvariantCulture)
            };
        }

        #endregion



    }
}
