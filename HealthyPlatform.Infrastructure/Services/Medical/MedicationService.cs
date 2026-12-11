using System.Globalization;
using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Medical.Medications;
using HealthyPlatform.Application.Interfaces.IMedicalService;
using HealthyPlatform.Domain.Entities.Medical;
using HealthyPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HealthyPlatform.Infrastructure.Services.Medical
{
    public class MedicationService : IMedicationService
    {
        private readonly ApplicationDbContext _context;

        public MedicationService(ApplicationDbContext context)
        {
            _context = context;
        }

        #region GetAllAsync
        public async Task<ApiResponse<List<MedicationDto>>> GetAllAsync(string userId)
        {
            var medications = await _context.Medications
                .Where(m => m.UserId == userId)
                .OrderBy(m => m.Id)
                .ToListAsync();

            return ApiResponse<List<MedicationDto>>.Success(medications.Select(MapToDto).ToList());
        }
        #endregion

        #region CreateAsync
        public async Task<ApiResponse<MedicationDto>> CreateAsync(string userId, SaveMedicationDto dto)
        {
            // المواعيد لازم تكون بصيغة HH:MM (الـ DataAnnotations مبتفحصش عناصر القايمة)
            if (!TryNormalizeTimes(dto.Times, out var times))
                return ApiResponse<MedicationDto>.Failure("المواعيد لازم تكون بصيغة HH:MM");

            var medication = new Medication
            {
                UserId = userId,
                Name = dto.Name.Trim(),
                Dose = dto.Dose.Trim(),
                Times = times,
                Note = string.IsNullOrWhiteSpace(dto.Note) ? null : dto.Note.Trim(),
                Remind = dto.Remind
            };

            _context.Medications.Add(medication);
            await _context.SaveChangesAsync();

            return ApiResponse<MedicationDto>.Success(MapToDto(medication), "تم إضافة الدواء بنجاح");
        }
        #endregion

        #region UpdateAsync
        public async Task<ApiResponse<MedicationDto>> UpdateAsync(string userId, int id, SaveMedicationDto dto)
        {
            if (!TryNormalizeTimes(dto.Times, out var times))
                return ApiResponse<MedicationDto>.Failure("المواعيد لازم تكون بصيغة HH:MM");

            // الشرط على UserId: المستخدم يعدّل أدويته بس
            var medication = await _context.Medications
                .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);

            if (medication == null)
                return ApiResponse<MedicationDto>.Failure("الدواء غير موجود");

            medication.Name = dto.Name.Trim();
            medication.Dose = dto.Dose.Trim();
            medication.Times = times;
            medication.Note = string.IsNullOrWhiteSpace(dto.Note) ? null : dto.Note.Trim();
            medication.Remind = dto.Remind;

            await _context.SaveChangesAsync();

            return ApiResponse<MedicationDto>.Success(MapToDto(medication), "تم تعديل الدواء بنجاح");
        }
        #endregion

        #region DeleteAsync
        public async Task<ApiResponse<string>> DeleteAsync(string userId, int id)
        {
            var medication = await _context.Medications
                .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);

            if (medication == null)
                return ApiResponse<string>.Failure("الدواء غير موجود");

            // جرعات الدواء بتتمسح معاه (Cascade في الداتابيز)
            _context.Medications.Remove(medication);
            await _context.SaveChangesAsync();

            return ApiResponse<string>.Success("تم حذف الدواء بنجاح");
        }
        #endregion

        #region LogDoseAsync
        // تعليم جرعة إنها اتاخدت: صف واحد لكل دواء في كل يوم وموعد
        public async Task<ApiResponse<MedicationDto>> LogDoseAsync(string userId, int id, LogDoseDto dto)
        {
            var medication = await _context.Medications
                .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);

            if (medication == null)
                return ApiResponse<MedicationDto>.Failure("الدواء غير موجود");

            var date = dto.Date!.Value.Date;
            var time = dto.Time.Trim();

            // لو الموعد مسجل قبل كده، منعملش صف تاني وبنرجع نجاح (الطلب مكرر)
            var alreadyTaken = await _context.MedicationDoses
                .AnyAsync(d => d.MedicationId == id && d.Date == date && d.Time == time);

            if (!alreadyTaken)
            {
                _context.MedicationDoses.Add(new MedicationDose
                {
                    MedicationId = id,
                    Date = date,
                    Time = time,
                    TakenAt = DateTime.UtcNow
                });

                await _context.SaveChangesAsync();
            }

            return ApiResponse<MedicationDto>.Success(MapToDto(medication), "تم تسجيل الجرعة بنجاح");
        }
        #endregion

        #region Helpers
        // بيتأكد إن كل المواعيد بصيغة HH:MM، وبيشيل المكرر ويرتبها
        private static bool TryNormalizeTimes(List<string>? times, out List<string> normalized)
        {
            normalized = new List<string>();

            if (times == null || times.Count == 0) return false;

            foreach (var time in times)
            {
                if (!TimeSpan.TryParseExact(time?.Trim(), @"hh\:mm", CultureInfo.InvariantCulture, out var parsed))
                    return false;

                var text = parsed.ToString(@"hh\:mm", CultureInfo.InvariantCulture);
                if (!normalized.Contains(text)) normalized.Add(text);
            }

            normalized.Sort(StringComparer.Ordinal);
            return true;
        }

        private static MedicationDto MapToDto(Medication medication) => new()
        {
            Id = medication.Id,
            Name = medication.Name,
            Dose = medication.Dose,
            Times = medication.Times ?? new List<string>(),
            Note = medication.Note,
            Remind = medication.Remind
        };
        #endregion
    }
}
