using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Medical.MedicalHistory;
using HealthyPlatform.Application.Interfaces.IMedicalService;
using HealthyPlatform.Domain.Entities.Medical;
using HealthyPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HealthyPlatform.Infrastructure.Services.Medical
{
    public class MedicalHistoryService : IMedicalHistoryService
    {
        private readonly ApplicationDbContext _context;

        public MedicalHistoryService(ApplicationDbContext context)
        {
            _context = context;
        }

        #region GetAsync
        // بيرجع التاريخ المرضي، ولو المستخدم لسه معندوش صف بيرجع قوايم فاضية
        public async Task<ApiResponse<MedicalHistoryDto>> GetAsync(string userId)
        {
            var history = await _context.MedicalHistories
                .FirstOrDefaultAsync(h => h.UserId == userId);

            return ApiResponse<MedicalHistoryDto>.Success(MapToDto(history));
        }
        #endregion

        #region SaveAsync
        // بيستبدل القوايم كلها (مش بيدمج)، ولو مفيش صف بيعمل واحد جديد
        public async Task<ApiResponse<MedicalHistoryDto>> SaveAsync(string userId, UpdateMedicalHistoryDto dto)
        {
            var history = await _context.MedicalHistories
                .FirstOrDefaultAsync(h => h.UserId == userId);

            if (history == null)
            {
                history = new MedicalHistory { UserId = userId };
                _context.MedicalHistories.Add(history);
            }

            history.Allergies = Clean(dto.Allergies);
            history.Conditions = Clean(dto.Conditions);
            history.Surgeries = Clean(dto.Surgeries);
            history.Family = Clean(dto.Family);

            await _context.SaveChangesAsync();

            return ApiResponse<MedicalHistoryDto>.Success(MapToDto(history), "تم حفظ التاريخ المرضي بنجاح");
        }
        #endregion

        #region Helpers
        // بنشيل الفراغات والعناصر الفاضية قبل التخزين
        private static List<string> Clean(List<string>? items) =>
            (items ?? new List<string>())
                .Where(i => !string.IsNullOrWhiteSpace(i))
                .Select(i => i.Trim())
                .ToList();

        private static MedicalHistoryDto MapToDto(MedicalHistory? history) => new()
        {
            Allergies = history?.Allergies ?? new List<string>(),
            Conditions = history?.Conditions ?? new List<string>(),
            Surgeries = history?.Surgeries ?? new List<string>(),
            Family = history?.Family ?? new List<string>()
        };
        #endregion
    }
}
