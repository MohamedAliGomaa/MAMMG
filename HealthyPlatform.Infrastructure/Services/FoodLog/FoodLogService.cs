using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Nutrition.FoodLog;
using HealthyPlatform.Application.Interfaces;
using HealthyPlatform.Domain.Entities;
using HealthyPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HealthyPlatform.Infrastructure.Services.FoodLog
{
    public class FoodLogService : IFoodLogService
    {
        private readonly ApplicationDbContext _context;

        public FoodLogService(ApplicationDbContext context)
        {
            _context = context;
        }

        #region GetRangeAsync
        // سجلات الأكل في الفترة: from و to اختياريين، والنتيجة من الأقدم للأحدث
        public async Task<ApiResponse<List<FoodLogDto>>> GetRangeAsync(string userId, DateTime? from, DateTime? to)
        {
            var query = _context.FoodLogEntries.Where(f => f.UserId == userId);

            if (from.HasValue)
            {
                var start = from.Value.Date;
                query = query.Where(f => f.Date >= start);
            }

            if (to.HasValue)
            {
                var end = to.Value.Date;
                query = query.Where(f => f.Date <= end);
            }

            var entries = await query
                .OrderBy(f => f.Date)
                .ThenBy(f => f.Id)
                .ToListAsync();

            return ApiResponse<List<FoodLogDto>>.Success(entries.Select(MapToDto).ToList());
        }
        #endregion

        #region LogAsync
        public async Task<ApiResponse<FoodLogDto>> LogAsync(string userId, LogFoodLogDto dto)
        {
            // لو الفرونت بعت foodId، لازم يكون موجود في جدول الأكل
            if (dto.FoodId.HasValue)
            {
                var exists = await _context.FoodItems.AnyAsync(f => f.Id == dto.FoodId.Value);
                if (!exists)
                    return ApiResponse<FoodLogDto>.Failure("الأكلة غير موجودة");
            }

            var entry = new FoodLogEntry
            {
                UserId = userId,
                Date = dto.Date!.Value.Date,
                Meal = dto.Meal.Trim().ToLower(),
                FoodId = dto.FoodId,
                Name = dto.Name.Trim(),
                Grams = dto.Grams!.Value,
                Calories = dto.Calories!.Value
            };

            _context.FoodLogEntries.Add(entry);
            await _context.SaveChangesAsync();

            return ApiResponse<FoodLogDto>.Success(MapToDto(entry), "تم تسجيل الأكلة بنجاح");
        }
        #endregion

        #region DeleteAsync
        // حذف سجل أكل بالرقم: الشرط على UserId عشان المستخدم يحذف سجله هو بس،
        // وسجل مش بتاعه بيرجع "غير موجود" (مش بنفرّق بينه وبين سجل مش موجود خالص)
        public async Task<ApiResponse<bool>> DeleteAsync(string userId, int id)
        {
            var entry = await _context.FoodLogEntries
                .FirstOrDefaultAsync(f => f.Id == id && f.UserId == userId);

            if (entry == null)
                return ApiResponse<bool>.Failure("السجل غير موجود");

            _context.FoodLogEntries.Remove(entry);
            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Success(true, "تم حذف السجل بنجاح");
        }
        #endregion

        #region Helpers
        private static FoodLogDto MapToDto(FoodLogEntry entry) => new()
        {
            Id = entry.Id,
            Date = entry.Date,
            Meal = entry.Meal,
            FoodId = entry.FoodId,
            Name = entry.Name,
            Grams = entry.Grams,
            Calories = entry.Calories
        };
        #endregion
    }
}
