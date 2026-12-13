using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Medical.BloodSugar;
using HealthyPlatform.Application.Interfaces.IMedicalService;
using HealthyPlatform.Domain.Entities.Medical;
using HealthyPlatform.Domain.Enums;
using HealthyPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HealthyPlatform.Infrastructure.Services.Medical
{
    public class BloodSugarService : IBloodSugarService
    {
        private readonly ApplicationDbContext _context;

        public BloodSugarService(ApplicationDbContext context)
        {
            _context = context;
        }

        #region LogAsync
        public async Task<ApiResponse<BloodSugarDto>> LogAsync(string userId, LogBloodSugarDto dto)
        {
            var log = new BloodSugarLog
            {
                UserId = userId,
                Value = dto.Value!.Value,
                Unit = ParseUnit(dto.Unit),
                Context = ParseContext(dto.Context),
                MeasuredAt = UtcTime.ToUtc(dto.MeasuredAt!.Value),
                Note = string.IsNullOrWhiteSpace(dto.Note) ? null : dto.Note.Trim()
            };

            _context.BloodSugarLogs.Add(log);
            await _context.SaveChangesAsync();

            return ApiResponse<BloodSugarDto>.Success(MapToDto(log), "تم تسجيل السكر بنجاح");
        }
        #endregion

        #region GetRangeAsync
        public async Task<ApiResponse<List<BloodSugarDto>>> GetRangeAsync(string userId, DateTime? from, DateTime? to)
        {
            var query = _context.BloodSugarLogs.Where(b => b.UserId == userId);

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

            return ApiResponse<List<BloodSugarDto>>.Success(logs.Select(MapToDto).ToList());
        }
        #endregion

        #region GetLatestAsync
        public async Task<ApiResponse<BloodSugarDto?>> GetLatestAsync(string userId)
        {
            var log = await _context.BloodSugarLogs
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.MeasuredAt)
                .FirstOrDefaultAsync();

            return ApiResponse<BloodSugarDto?>.Success(log == null ? null : MapToDto(log));
        }
        #endregion

        #region DeleteAsync
        // حذف قراءة سكر: البحث بالـ id ومعاه UserId، فقراءة حد تاني بترجع "السجل غير موجود"
        // ونفس سلوك DELETE /api/weight/{id} بالظبط
        public async Task<ApiResponse<bool>> DeleteAsync(string userId, int id)
        {
            var log = await _context.BloodSugarLogs.FirstOrDefaultAsync(b => b.UserId == userId && b.Id == id);
            if (log == null)
                return ApiResponse<bool>.Failure("السجل غير موجود");

            _context.BloodSugarLogs.Remove(log);
            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Success(true, "تم حذف قراءة السكر بنجاح");
        }
        #endregion

        #region Helpers
        // الفرونت بيبعت الوحدة كنص: mg/dL أو mmol/L
        private static BloodSugarUnit ParseUnit(string unit) =>
            unit.Trim().ToLower() == "mmol/l" ? BloodSugarUnit.MmolL : BloodSugarUnit.MgDl;

        // الفرونت بيبعت نوع القياس كنص: fasting أو afterMeal أو random
        private static BloodSugarContext ParseContext(string context) => context.Trim().ToLower() switch
        {
            "aftermeal" => BloodSugarContext.AfterMeal,
            "random" => BloodSugarContext.Random,
            _ => BloodSugarContext.Fasting
        };

        private static string UnitToText(BloodSugarUnit unit) =>
            unit == BloodSugarUnit.MmolL ? "mmol/L" : "mg/dL";

        private static string ContextToText(BloodSugarContext context) => context switch
        {
            BloodSugarContext.AfterMeal => "afterMeal",
            BloodSugarContext.Random => "random",
            _ => "fasting"
        };

        private static BloodSugarDto MapToDto(BloodSugarLog log) => new()
        {
            Id = log.Id,
            Value = log.Value,
            Unit = UnitToText(log.Unit),
            Context = ContextToText(log.Context),
            MeasuredAt = log.MeasuredAt,
            Note = log.Note
        };
        #endregion
    }
}
