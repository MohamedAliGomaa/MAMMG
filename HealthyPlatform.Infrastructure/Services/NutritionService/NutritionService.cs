using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Nutrition;
using HealthyPlatform.Application.Interfaces;
using HealthyPlatform.Domain.Entities;
using HealthyPlatform.Domain.Enums;
using HealthyPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HealthyPlatform.Infrastructure.Services;

public class NutritionService : INutritionService
{
    private readonly ApplicationDbContext _context;

    public NutritionService(ApplicationDbContext context)
    {
        _context = context;
    }

    #region GenerateMealPlanAsync
    // بتولد خطة وجبات جديدة من اختيارات المستخدم وسعراته اليومية
    public async Task<ApiResponse<MealPlanDto>> GenerateMealPlanAsync(string userId, GenerateMealPlanDto dto)
    {
        // 1. نجيب السعرات المستهدفة من البروفايل (لو مش موجودة نرفض)
        var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
        if (profile == null || profile.DailyCalorieGoal <= 0)
            return ApiResponse<MealPlanDto>.Failure("برجاء إكمال بيانات البروفايل وتحديد السعرات أولاً");

        // نجمع الوجبات التلاتة في قايمة واحدة عشان نتعامل معاهم بنفس الكود
        // نجمع الوجبات في قايمة واحدة عشان نتعامل معاهم بنفس الكود
        var selections = new List<(MealType Type, MealSelectionDto Selection)>
        {
           (MealType.Breakfast, dto.Breakfast),
           (MealType.Lunch,     dto.Lunch),
           (MealType.Dinner,    dto.Dinner)
        };

        // السناك بنضيفه بس لو المستخدم اختار فيه أصناف
        if (dto.Snack != null && dto.Snack.FoodItemIds.Count > 0)
            selections.Add((MealType.Snack, dto.Snack));

        // 2. نجيب كل الأكلات المطلوبة من الداتابيز في استعلام واحد (أسرع)
        var allIds = selections.SelectMany(s => s.Selection.FoodItemIds).Distinct().ToList();
        var foods = await _context.FoodItems
            .Where(f => allIds.Contains(f.Id))
            .ToDictionaryAsync(f => f.Id);

        // لو الفرونت بعت رقم أكلة مش موجودة نرفض ونقوله مين
        var missing = allIds.Where(id => !foods.ContainsKey(id)).ToList();
        if (missing.Count > 0)
            return ApiResponse<MealPlanDto>.Failure($"أصناف غير موجودة: {string.Join(", ", missing)}");

        // حماية: أكلة سعراتها صفر هتعمل قسمة على صفر
        if (foods.Values.Any(f => f.CaloriesPer100g <= 0))
            return ApiResponse<MealPlanDto>.Failure("يوجد صنف ببيانات سعرات غير صحيحة");

        // 3. نبني الخطة الجديدة
        var plan = new MealPlan
        {
            UserId = userId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        foreach (var (type, selection) in selections)
        {
            // Distinct عشان لو نفس الـ ID اتبعت مرتين مايتحسبش مرتين
            foreach (var id in selection.FoodItemIds.Distinct())
            {
                plan.Items.Add(new MealPlanItem
                {
                    MealType = type,
                    FoodItemId = id,
                    FoodItem = foods[id],

                    // نحول الوقت لنص "08:00" عشان يتخزن في ScheduledTime
                    ScheduledTime = selection.MealTime.ToString(@"hh\:mm"),
                    RemindMe = selection.IsReminderEnabled
                });
            }
        }

        // 4. نحسب جرامات كل صنف (بالحدود الواقعية)
        MealPlanCalculator.Recalculate(plan, profile.DailyCalorieGoal);

        // 5. نلغي الخطط القديمة ونحفظ الجديدة في حفظ واحد
        //    (يا الاتنين يتسجلوا يا ولا واحد)
        var oldPlans = await _context.MealPlans
            .Where(p => p.UserId == userId && p.IsActive)
            .ToListAsync();
        foreach (var old in oldPlans) old.IsActive = false;

        _context.MealPlans.Add(plan);
        await _context.SaveChangesAsync();

        // الخطة لسه متولدة، بس لو المستخدم علّم أصناف النهاردة قبل كده، بنحسبها برضه
        var todayLogs = await GetTodayLogsAsync(userId);
        return ApiResponse<MealPlanDto>.Success(MapToDto(plan, profile.CurrentWeightKg, todayLogs), "تم توليد خطة الوجبات بنجاح");
    }
    #endregion

    #region GetCurrentMealPlanAsync
    // بترجع الخطة النشطة الحالية (للشاشة لما المستخدم يفتح التطبيق)
    public async Task<ApiResponse<MealPlanDto>> GetCurrentMealPlanAsync(string userId)
    {
        var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
        if (profile == null)
            return ApiResponse<MealPlanDto>.Failure("الملف الشخصي غير موجود");

        // Include عشان نجيب الأصناف والأكلات اللي جواها
        var plan = await _context.MealPlans
            .Include(p => p.Items).ThenInclude(i => i.FoodItem)
            .FirstOrDefaultAsync(p => p.UserId == userId && p.IsActive);

        if (plan == null)
            return ApiResponse<MealPlanDto>.Failure("لا توجد خطة وجبات حالية، ولّد خطة جديدة");

        // الخطة لسه متولدة، بس لو المستخدم علّم أصناف النهاردة قبل كده، بنحسبها برضه
        var todayLogs = await GetTodayLogsAsync(userId);
        return ApiResponse<MealPlanDto>.Success(MapToDto(plan, profile.CurrentWeightKg, todayLogs));
    }
    #endregion

    #region SetItemEatenAsync
    // بتعلّم صنف في الخطة إنه اتاكل (أو بتشيل العلامة) النهاردة، وبترجع الخطة بملخصها المحدّث
    public async Task<ApiResponse<MealPlanDto>> SetItemEatenAsync(string userId, int itemId, bool isEaten)
    {
        // الشرط على UserId والخطة النشطة: مينفعش مستخدم يعلّم أكل غيره أو خطة قديمة
        var item = await _context.MealPlanItems
            .Include(i => i.MealPlan)
            .Include(i => i.FoodItem)
            .FirstOrDefaultAsync(i => i.Id == itemId
                                   && i.MealPlan.UserId == userId
                                   && i.MealPlan.IsActive);

        if (item == null)
            return ApiResponse<MealPlanDto>.Failure("الصنف غير موجود في خطتك الحالية");

        // النهاردة بتوقيت مصر (السيرفر هو اللي بيحدده)
        var today = EgyptTime.TodayLocal();

        // سجل النهاردة للصنف ده (إن وُجد): معرّف بالمستخدم واليوم والوجبة والأكلة
        var log = await _context.MealLogs.FirstOrDefaultAsync(m =>
            m.UserId == userId && m.Date == today
            && m.MealType == item.MealType && m.FoodItemId == item.FoodItemId);

        if (isEaten && log == null)
        {
            // علّم Done: نسجّل الصنف بقيمه الحالية، ومتتغيرش بعد كده لو الخطة اتعدلت
            _context.MealLogs.Add(new MealLog
            {
                UserId = userId,
                Date = today,
                MealType = item.MealType,
                FoodItemId = item.FoodItemId,
                QuantityInGrams = item.QuantityInGrams,
                Calories = item.Calories,
                Protein = item.Protein,
                Carbs = item.Carbs,
                Fat = item.Fat
            });
        }
        else if (!isEaten && log != null)
        {
            // شال العلامة: نمسح سجل النهاردة
            _context.MealLogs.Remove(log);
        }
        // لو isEaten=true والسجل موجود، أو isEaten=false ومفيش سجل: مفيش حاجة تتغير ومفيش خطأ

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // لو طلبين اتبعتوا في نفس اللحظة، الـ Index الفريد بيرفض التاني
            // والنتيجة المطلوبة (العلامة موجودة) متحققة، فمش خطأ
        }

        // نرجع الخطة كاملة بالملخص المحدّث (المأكول والمتبقي والماكروز)
        return await GetCurrentMealPlanAsync(userId);
    }
    #endregion

    #region GetTodayLogsAsync
    // بتجيب الأصناف اللي المستخدم علّم عليها "تم الأكل" النهاردة (بتوقيت مصر)
    // الشرط على UserId: كل مستخدم يشوف سجلاته بس
    private async Task<List<MealLog>> GetTodayLogsAsync(string userId)
    {
        var today = EgyptTime.TodayLocal();
        return await _context.MealLogs
            .Include(m => m.FoodItem)
            .Where(m => m.UserId == userId && m.Date == today)
            .ToListAsync();
    }
    #endregion

    #region MapToDto
    // بتحول الخطة من شكل الداتابيز لشكل الرد اللي الفرونت يفهمه
    // weightKg: وزن المستخدم لحساب أهداف الماكروز
    // todayLogs: الأصناف اللي اتاكلت النهاردة، ومنها بنحسب المأكول وعلامة isEaten
    private static MealPlanDto MapToDto(MealPlan plan, decimal weightKg, List<MealLog> todayLogs)
    {
        var planned = Math.Round(plan.Items.Sum(i => i.Calories), 1);

        // الأصناف اللي اتاكلت النهاردة، معرّفة بالوجبة والأكلة
        var eatenKeys = todayLogs.Select(l => (l.MealType, l.FoodItemId)).ToHashSet();

        // المأكول: مجموع القيم اللي اتنسخت في السجلات وقت التعليم
        var consumed = Math.Round(todayLogs.Sum(l => l.Calories), 1);

        // أهداف الماكروز اليومية (بروتين / كارب / دهون)
        var macros = HealthCalculator.CalculateMacroTargets(plan.TotalCalories, weightKg);

        // لو الخطة غطت أقل من 90% من الهدف (بسبب الحدود)، نبلّغ المستخدم
        string? notice = planned < plan.TotalCalories * 0.9
            ? $"الخطة بتغطي {planned} من {plan.TotalCalories} سعر، لأن الكميات اتحددت بحدود واقعية. ضيف أصناف تانية للوجبات عشان تكمل هدفك."
            : null;

        return new MealPlanDto
        {
            TargetCalories = plan.TotalCalories,
            PlannedCalories = planned,
            Notice = notice,
            CreatedAt = plan.CreatedAt,

            // ملخص اليوم من سجلات النهاردة
            ConsumedCalories = consumed,
            RemainingCalories = Math.Max(Math.Round(plan.TotalCalories - consumed, 1), 0),
            ProteinConsumed = Math.Round(todayLogs.Sum(l => l.Protein), 1),
            CarbsConsumed = Math.Round(todayLogs.Sum(l => l.Carbs), 1),
            FatConsumed = Math.Round(todayLogs.Sum(l => l.Fat), 1),
            ProteinTarget = macros.Protein,
            CarbsTarget = macros.Carbs,
            FatTarget = macros.Fat,

            // نجمع الأصناف حسب الوجبة ونرتبهم: إفطار ثم غداء ثم سناك ثم عشاء
            Meals = plan.Items
                .GroupBy(i => i.MealType)
                .OrderBy(g => g.Key switch
                {
                    MealType.Breakfast => 1,
                    MealType.Lunch => 2,
                    MealType.Snack => 3,
                    _ => 4
                })
                .Select(g => new MealDto
                {
                    MealType = g.Key.ToString(),
                    ScheduledTime = g.First().ScheduledTime,
                    RemindMe = g.First().RemindMe,
                    TotalCalories = Math.Round(g.Sum(i => i.Calories), 1),
                    Items = g.OrderBy(i => i.Id).Select(i => new MealItemDto
                    {
                        Id = i.Id,
                        FoodItemId = i.FoodItemId,
                        FoodName = i.FoodItem.Name,
                        QuantityInGrams = i.QuantityInGrams,
                        Calories = i.Calories,
                        Protein = i.Protein,
                        Carbs = i.Carbs,
                        Fat = i.Fat,

                        // اتاكل النهاردة؟ (بقت بتتحسب من السجلات، وبتتصفّر كل يوم لوحدها)
                        IsEaten = eatenKeys.Contains((i.MealType, i.FoodItemId))
                    }).ToList()
                })
                .ToList()
        };
    }
    #endregion
}