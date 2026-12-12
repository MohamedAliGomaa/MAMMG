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
        // كل أدوية المستخدم، وكل دواء بيجي معاه الجرعات اللي اتاخدت في يوم واحد بس
        // (النهاردة بتوقيت مصر لو مفيش تاريخ مبعوت) عشان العميل يعرف يعرض "اتاخدت" ولا لأ
        public async Task<ApiResponse<List<MedicationDto>>> GetAllAsync(string userId, DateTime? date = null)
        {
            var day = (date ?? EgyptTime.TodayLocal()).Date;

            var medications = await _context.Medications
                .Where(m => m.UserId == userId)
                .OrderBy(m => m.Id)
                .ToListAsync();

            // جرعات اليوم المطلوب لكل الأدوية في استعلام واحد (مش استعلام لكل دواء)
            var dosesByMedication = await GetDosesByMedicationAsync(userId, day, day);

            return ApiResponse<List<MedicationDto>>.Success(
                medications.Select(m => MapToDto(m, dosesByMedication.GetValueOrDefault(m.Id))).ToList());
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

            // دواء جديد لسه مفيش جرعة اتاخدت منه، فـ takenDoses فاضية
            return ApiResponse<MedicationDto>.Success(MapToDto(medication, null), "تم إضافة الدواء بنجاح");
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

            // بنرجّع جرعات النهاردة مع الدواء، عشان العميل اللي بيستبدل الدواء بالرد
            // ما يفقدش علامة "اتاخدت"
            var doses = await GetDosesByMedicationAsync(userId, EgyptTime.TodayLocal(), EgyptTime.TodayLocal(), id);

            return ApiResponse<MedicationDto>.Success(MapToDto(medication, doses.GetValueOrDefault(id)), "تم تعديل الدواء بنجاح");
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

            // الرد بيوصف يوم الجرعة اللي اتعلّمت (مش النهاردة بالضرورة)
            var doses = await GetDosesByMedicationAsync(userId, date, date, id);

            return ApiResponse<MedicationDto>.Success(MapToDto(medication, doses.GetValueOrDefault(id)), "تم تسجيل الجرعة بنجاح");
        }
        #endregion

        #region DeleteDoseAsync
        // إلغاء تعليم جرعة: بنحذف صف الجرعة نفسه، فالكارت بيرجع "مش متاخدة"
        // الشرط على UserId من خلال الدواء: المستخدم يلغي جرعات أدويته هو بس
        public async Task<ApiResponse<MedicationDto>> DeleteDoseAsync(string userId, int id, int doseId)
        {
            var medication = await _context.Medications
                .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);

            if (medication == null)
                return ApiResponse<MedicationDto>.Failure("الدواء غير موجود");

            var dose = await _context.MedicationDoses
                .FirstOrDefaultAsync(d => d.Id == doseId && d.MedicationId == id);

            if (dose == null)
                return ApiResponse<MedicationDto>.Failure("الجرعة غير موجودة");

            // بناخد يوم الجرعة قبل الحذف عشان الرد يوصف نفس اليوم اللي اتشالت منه
            var date = dose.Date.Date;

            _context.MedicationDoses.Remove(dose);
            await _context.SaveChangesAsync();

            var doses = await GetDosesByMedicationAsync(userId, date, date, id);

            return ApiResponse<MedicationDto>.Success(
                MapToDto(medication, doses.GetValueOrDefault(id)),
                "تم إلغاء تعليم الجرعة بنجاح");
        }
        #endregion

        #region GetDosesAsync
        // جرعات دواء واحد في فترة، من الأقدم للأحدث
        // من غير from و to بنرجع جرعات النهاردة (بتوقيت مصر) زي GET /api/medications
        public async Task<ApiResponse<List<MedicationDoseDto>>> GetDosesAsync(string userId, int id, DateTime? from, DateTime? to)
        {
            var medication = await _context.Medications
                .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);

            if (medication == null)
                return ApiResponse<List<MedicationDoseDto>>.Failure("الدواء غير موجود");

            DateTime? start = from?.Date;
            DateTime? end = to?.Date;

            if (start == null && end == null)
            {
                var today = EgyptTime.TodayLocal();
                start = today;
                end = today;
            }

            // فترة مقلوبة (البداية بعد النهاية) مش معناها "مفيش جرعات"، فبنرجع خطأ واضح
            if (start.HasValue && end.HasValue && start.Value > end.Value)
                return ApiResponse<List<MedicationDoseDto>>.Failure("تاريخ البداية بعد تاريخ النهاية");

            var dosesByMedication = await GetDosesByMedicationAsync(userId, start, end, id);
            var doses = dosesByMedication.GetValueOrDefault(id) ?? new List<MedicationDose>();

            return ApiResponse<List<MedicationDoseDto>>.Success(doses.Select(MapDoseToDto).ToList());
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

        // جرعات المستخدم في فترة (اليومين داخلين)، مجمّعة بالدواء ومن الأقدم للأحدث
        // Date متخزن كتاريخ من غير وقت فبنقارن بالتاريخ مباشرة (نفس أسلوب الكارديو والأكل)
        private async Task<Dictionary<int, List<MedicationDose>>> GetDosesByMedicationAsync(
            string userId, DateTime? from, DateTime? to, int? medicationId = null)
        {
            // الشرط على UserId من خلال الدواء: كل مستخدم يشوف جرعاته بس
            var query = _context.MedicationDoses.Where(d => d.Medication.UserId == userId);

            if (medicationId.HasValue)
                query = query.Where(d => d.MedicationId == medicationId.Value);

            if (from.HasValue)
            {
                var start = from.Value.Date;
                query = query.Where(d => d.Date >= start);
            }

            if (to.HasValue)
            {
                var end = to.Value.Date;
                query = query.Where(d => d.Date <= end);
            }

            var doses = await query
                .OrderBy(d => d.Date)
                .ThenBy(d => d.Time)
                .ThenBy(d => d.Id)
                .ToListAsync();

            return doses
                .GroupBy(d => d.MedicationId)
                .ToDictionary(g => g.Key, g => g.ToList());
        }

        private static MedicationDto MapToDto(Medication medication, List<MedicationDose>? takenDoses) => new()
        {
            Id = medication.Id,
            Name = medication.Name,
            Dose = medication.Dose,
            Times = medication.Times ?? new List<string>(),
            Note = medication.Note,
            Remind = medication.Remind,
            TakenDoses = (takenDoses ?? new List<MedicationDose>()).Select(MapDoseToDto).ToList()
        };

        private static MedicationDoseDto MapDoseToDto(MedicationDose dose) => new()
        {
            Id = dose.Id,
            MedicationId = dose.MedicationId,
            Date = dose.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            Time = dose.Time,
            // TakenAt متخزن UTC، والقراءة من الداتابيز بترجع من غير توقيت فبنحدده UTC
            TakenAt = DateTime.SpecifyKind(dose.TakenAt, DateTimeKind.Utc)
        };
        #endregion
    }
}
