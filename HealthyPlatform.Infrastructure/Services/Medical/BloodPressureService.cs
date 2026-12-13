using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Medical.BloodPressure;
using HealthyPlatform.Application.Interfaces.IMedicalService;
using HealthyPlatform.Domain.Entities.Medical;
using HealthyPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HealthyPlatform.Infrastructure.Services.Medical
{
    public class BloodPressureService : IBloodPressureService
    {
        private readonly ApplicationDbContext _context;

        public BloodPressureService(ApplicationDbContext context)
        {
            _context = context;
        }

        #region LogAsync
        public async Task<ApiResponse<BloodPressureDto>> LogAsync(string userId, LogBloodPressureDto dto)
        {
            var log = new BloodPressureLog
            {
                UserId = userId,
                Systolic = dto.Systolic!.Value,
                Diastolic = dto.Diastolic!.Value,
                Pulse = dto.Pulse,
                MeasuredAt = UtcTime.ToUtc(dto.MeasuredAt!.Value),
                Note = string.IsNullOrWhiteSpace(dto.Note) ? null : dto.Note.Trim()
            };

            _context.BloodPressureLogs.Add(log);
            await _context.SaveChangesAsync();

            return ApiResponse<BloodPressureDto>.Success(MapToDto(log), "تم تسجيل الضغط بنجاح");
        }
        #endregion

        #region GetRangeAsync
        // قراءات الفترة: from و to اختياريين، والنتيجة من الأقدم للأحدث
        public async Task<ApiResponse<List<BloodPressureDto>>> GetRangeAsync(string userId, DateTime? from, DateTime? to)
        {
            var query = _context.BloodPressureLogs.Where(b => b.UserId == userId);

            if (from.HasValue)
            {
                var start = UtcTime.ToUtc(from.Value);
                query = query.Where(b => b.MeasuredAt >= start);
            }

            if (to.HasValue)
            {
                var end = UtcTime.ToUtc(to.Value);
                query = query.Where(b => b.MeasuredAt <= end);
            }

            var logs = await query.OrderBy(b => b.MeasuredAt).ToListAsync();

            return ApiResponse<List<BloodPressureDto>>.Success(logs.Select(MapToDto).ToList());
        }
        #endregion

        #region GetLatestAsync
        public async Task<ApiResponse<BloodPressureDto?>> GetLatestAsync(string userId)
        {
            var log = await _context.BloodPressureLogs
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.MeasuredAt)
                .FirstOrDefaultAsync();

            return ApiResponse<BloodPressureDto?>.Success(log == null ? null : MapToDto(log));
        }
        #endregion

        #region DeleteAsync
        // حذف قراءة ضغط: البحث بالـ id ومعاه UserId، فقراءة حد تاني بترجع "السجل غير موجود"
        // ونفس سلوك DELETE /api/weight/{id} بالظبط
        public async Task<ApiResponse<bool>> DeleteAsync(string userId, int id)
        {
            var log = await _context.BloodPressureLogs.FirstOrDefaultAsync(b => b.UserId == userId && b.Id == id);
            if (log == null)
                return ApiResponse<bool>.Failure("السجل غير موجود");

            _context.BloodPressureLogs.Remove(log);
            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Success(true, "تم حذف قراءة الضغط بنجاح");
        }
        #endregion

        #region Helpers
        private static BloodPressureDto MapToDto(BloodPressureLog log) => new()
        {
            Id = log.Id,
            Systolic = log.Systolic,
            Diastolic = log.Diastolic,
            Pulse = log.Pulse,
            MeasuredAt = log.MeasuredAt,
            Note = log.Note
        };
        #endregion
    }
}
