using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Nutrition;
using HealthyPlatform.Application.Interfaces;
using HealthyPlatform.Application.Interfaces.NotificationService;
using HealthyPlatform.Domain.Entities;
using HealthyPlatform.Domain.Enums;
using HealthyPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace HealthyPlatform.Infrastructure.Services;

public class NutritionService : INutritionService
{
    private readonly ApplicationDbContext _context;
    private readonly INotificationService _notificationService;
    public NutritionService(ApplicationDbContext context, INotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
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

        if (isEaten)
        {
            await TryNotifyCalorieGoalAsync(userId, today, item.MealPlan);
        }

        // نرجع الخطة كاملة بالملخص المحدّث (المأكول والمتبقي والماكروز)
        return await GetCurrentMealPlanAsync(userId);
    }
    #endregion

    #region GetWeeklyCaloriesAsync
    // بترجع سعرات آخر 7 أيام (النهاردة هو آخر يوم) لرسم Weekly Calories
    public async Task<ApiResponse<NutritionWeeklyDto>> GetWeeklyCaloriesAsync(string userId)
    {
        // آخر 7 أيام: النهاردة بتوقيت مصر، وأول يوم هو النهاردة ناقص 6 أيام
        var today = EgyptTime.TodayLocal();
        var firstDay = today.AddDays(-6);

        // مجموع سعرات كل يوم: تاريخ اليوم ← السعرات
        // الشرط على UserId: كل مستخدم يحسب من سجلاته بس
        // (Date متخزن كتاريخ من غير توقيت فبنقارنه مباشرة من غير تحويل UTC)
        var caloriesByDate = await _context.MealLogs
            .Where(m => m.UserId == userId && m.Date >= firstDay && m.Date <= today)
            .GroupBy(m => m.Date)
            .Select(g => new { Date = g.Key, Calories = g.Sum(x => x.Calories) })
            .ToDictionaryAsync(x => x.Date, x => x.Calories);

        // نبني الأيام السبعة من الأقدم للأحدث
        // اليوم اللي مفيهوش أكل بيرجع null (مش صفر) عشان الفرونت يسيب العمود فاضي
        var days = Enumerable.Range(0, 7)
            .Select(i => firstDay.AddDays(i))
            .Select(date => new NutritionDayDto
            {
                Date = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                Calories = caloriesByDate.TryGetValue(date, out var calories)
                    ? Math.Round(calories, 1)
                    : (double?)null
            })
            .ToList();

        return ApiResponse<NutritionWeeklyDto>.Success(new NutritionWeeklyDto
        {
            Days = days,
            // إجمالي الأسبوع، وصفر لو مفيش أكل مسجل خالص
            TotalCalories = Math.Round(days.Sum(d => d.Calories ?? 0), 1)
        });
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

    #region GetTodaySummaryAsync
    // بترجع ملخص أكل النهاردة: السعرات والماكروز والأصناف اللي اتاكلت (للداشبورد)
    public async Task<ApiResponse<NutritionTodayDto>> GetTodaySummaryAsync(string userId)
    {
        // الهدف والوزن من البروفايل (لو مش موجودين نرفض، لأن أهداف الماكروز بتتحسب منهم)
        var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
        if (profile == null || profile.DailyCalorieGoal <= 0)
            return ApiResponse<NutritionTodayDto>.Failure("برجاء إكمال بيانات البروفايل وتحديد السعرات أولاً");

        // الأصناف اللي المستخدم علّم عليها "تم الأكل" النهاردة (بالقيم اللي اتنسخت وقت التعليم)
        var logs = await GetTodayLogsAsync(userId);

        // أهداف الماكروز اليومية بالجرام
        var macros = HealthCalculator.CalculateMacroTargets(profile.DailyCalorieGoal, profile.CurrentWeightKg);

        // جرامات الماكروز اللي اتاكلت النهاردة
        var protein = Math.Round(logs.Sum(l => l.Protein), 1);
        var carbs = Math.Round(logs.Sum(l => l.Carbs), 1);
        var fat = Math.Round(logs.Sum(l => l.Fat), 1);

        // سعرات كل ماكرو: البروتين والكارب 4 سعرات للجرام، والدهون 9
        var proteinKcal = protein * 4;
        var carbsKcal = carbs * 4;
        var fatKcal = fat * 9;
        var macroKcal = proteinKcal + carbsKcal + fatKcal;

        // نسبة الماكرو من سعرات الماكروز (صفر لو مفيش أكل، عشان مفيش قسمة على صفر)
        double Share(double kcal) => macroKcal > 0 ? Math.Round(kcal * 100.0 / macroKcal, 1) : 0;

        return ApiResponse<NutritionTodayDto>.Success(new NutritionTodayDto
        {
            TargetCalories = profile.DailyCalorieGoal,
            ConsumedCalories = Math.Round(logs.Sum(l => l.Calories), 1),
            EntriesCount = logs.Count,                    // "meals recorded": عدد الأصناف
            ProteinConsumed = protein,
            CarbsConsumed = carbs,
            FatConsumed = fat,
            ProteinTarget = macros.Protein,
            CarbsTarget = macros.Carbs,
            FatTarget = macros.Fat,
            ProteinPercent = Share(proteinKcal),
            CarbsPercent = Share(carbsKcal),
            FatPercent = Share(fatKcal),

            // Today's Meals: مرتبة إفطار ثم غداء ثم سناك ثم عشاء، وجوه الوجبة الواحدة بترتيب التعليم
            Meals = logs
                .OrderBy(l => l.MealType switch
                {
                    MealType.Breakfast => 1,
                    MealType.Lunch => 2,
                    MealType.Snack => 3,
                    _ => 4
                })
                .ThenBy(l => l.Id)
                .Select(l => new NutritionEntryDto
                {
                    FoodName = l.FoodItem.Name,
                    MealType = l.MealType.ToString(),
                    Calories = Math.Round(l.Calories, 1)
                })
                .ToList()
        });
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

    #region TryNotifyCalorieGoalAsync
    // بتبعت إشعار "أكلت كل خطتك" مرة واحدة في اليوم
    private async Task TryNotifyCalorieGoalAsync(string userId, DateTime today, MealPlan plan)
    {
        // نجيب الأصناف الأول ونجمع في الذاكرة (زي ما MapToDto بتعمل)
        var items = await _context.MealPlanItems
            .Where(i => i.MealPlan.Id == plan.Id)
            .ToListAsync();
        var planned = items.Sum(i => i.Calories);

        if (planned <= 0) return;

        // اللي اتعلّم إنه اتاكل النهاردة
        var logs = await GetTodayLogsAsync(userId);
        var consumed = logs.Sum(l => l.Calories);

        // هامش 1 سعر بس لتقريب الأرقام
        if (consumed < planned - 1) return;

        // هل اتبعت الإشعار ده النهاردة قبل كده؟
        var (startUtc, endUtc) = EgyptTime.DayRangeUtc(today);
        var alreadySent = await _context.Notifications.AnyAsync(n =>
            n.UserId == userId && n.Type == "Calories" &&
            n.CreatedAt >= startUtc && n.CreatedAt < endUtc);

        if (alreadySent) return;

        await _notificationService.CreateAsync(
            userId,
            "ما شاء الله!",
            "أكلت كل خطتك النهاردة، كمّل كده!",
            "Calories",
            NotificationLinks.Meals,
            "Well done!",
            "You finished your whole meal plan today. Keep it up!");
    }
    #endregion




    #region LogEntryAsync
    // بتسجل وجبة من جدول الأكلات (POST /api/nutrition/entries)
    // لو نفس الصنف في نفس الوجبة ونفس اليوم مسجل قبل كده، بنحدّث الكمية بدل ما نضيف سطر جديد
    public async Task<ApiResponse<NutritionEntryResultDto>> LogEntryAsync(string userId, LogNutritionEntryDto dto)
    {
        var food = await _context.FoodItems.FirstOrDefaultAsync(f => f.Id == dto.FoodId!.Value);
        if (food == null)
            return ApiResponse<NutritionEntryResultDto>.Failure("الأكلة غير موجودة");

        var mealType = ParseMealType(dto.MealType);
        if (mealType == null)
            return ApiResponse<NutritionEntryResultDto>.Failure("الوجبة غير صحيحة");

        var eatenAt = dto.EatenAt.HasValue ? dto.EatenAt.Value.UtcDateTime : DateTime.UtcNow;
        if (eatenAt > DateTime.UtcNow.AddMinutes(1))
            return ApiResponse<NutritionEntryResultDto>.Failure("وقت الأكل لا يمكن أن يكون في المستقبل");

        // اليوم بتوقيت مصر (زي باقي السجلات)
        var date = EgyptTime.ToLocal(DateTime.SpecifyKind(eatenAt, DateTimeKind.Utc)).Date;

        var grams = dto.Grams!.Value;
        var factor = grams / 100.0;   // القيم الغذائية في جدول الأكلات لكل 100 جرام

        var log = await _context.MealLogs.FirstOrDefaultAsync(m =>
            m.UserId == userId && m.Date == date
            && m.MealType == mealType.Value && m.FoodItemId == food.Id);

        if (log == null)
        {
            log = new MealLog
            {
                UserId = userId,
                Date = date,
                MealType = mealType.Value,
                FoodItemId = food.Id
            };
            _context.MealLogs.Add(log);
        }

        log.QuantityInGrams = grams;
        log.Calories = Math.Round(food.CaloriesPer100g * factor, 1);
        log.Protein = Math.Round(food.ProteinPer100g * factor, 1);
        log.Carbs = Math.Round(food.CarbsPer100g * factor, 1);
        log.Fat = Math.Round(food.FatPer100g * factor, 1);
        log.EatenAt = eatenAt;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return ApiResponse<NutritionEntryResultDto>.Failure("تعذر تسجيل الوجبة، حاول تاني");
        }

        return ApiResponse<NutritionEntryResultDto>.Success(MapEntryToDto(log, food), "تم تسجيل الوجبة بنجاح");
    }
    #endregion

    #region GetEntriesAsync
    // بترجع سجلات الأكل في يوم معين (لو مش مبعوت: النهاردة بتوقيت مصر)
    public async Task<ApiResponse<List<NutritionEntryResultDto>>> GetEntriesAsync(string userId, DateTime? date)
    {
        var day = date?.Date ?? EgyptTime.TodayLocal();

        var logs = await _context.MealLogs
            .Include(m => m.FoodItem)
            .Where(m => m.UserId == userId && m.Date == day)
            .OrderBy(m => m.MealType)
            .ThenBy(m => m.Id)
            .ToListAsync();

        return ApiResponse<List<NutritionEntryResultDto>>.Success(
            logs.Select(m => MapEntryToDto(m, m.FoodItem)).ToList());
    }
    #endregion

    #region DeleteEntryAsync
    // بتحذف سجل أكل (DELETE /api/nutrition/entries/{id})
    public async Task<ApiResponse<bool>> DeleteEntryAsync(string userId, int id)
    {
        var log = await _context.MealLogs.FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);
        if (log == null)
            return ApiResponse<bool>.Failure("السجل غير موجود");

        _context.MealLogs.Remove(log);
        await _context.SaveChangesAsync();

        return ApiResponse<bool>.Success(true, "تم حذف السجل بنجاح");
    }
    #endregion

    #region Helpers (entries)
    // breakfast / lunch / dinner / snack (أو 1 / 2 / 3 / 4) ← قيمة الـ enum
    private static MealType? ParseMealType(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;

        return value.Trim().ToLowerInvariant() switch
        {
            "breakfast" or "1" => MealType.Breakfast,
            "lunch" or "2" => MealType.Lunch,
            "dinner" or "3" => MealType.Dinner,
            "snack" or "4" => MealType.Snack,
            _ => null
        };
    }

    private static NutritionEntryResultDto MapEntryToDto(MealLog log, FoodItem? food) => new()
    {
        Id = log.Id,
        FoodId = log.FoodItemId,
        FoodName = food?.Name ?? string.Empty,
        FoodNameAr = food?.NameAr,
        MealType = log.MealType.ToString().ToLowerInvariant(),
        MealTypeId = (int)log.MealType,
        Grams = log.QuantityInGrams,
        Calories = log.Calories,
        Protein = log.Protein,
        Carbs = log.Carbs,
        Fat = log.Fat,
        Date = log.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        // التواريخ اللي بترجع من الداتابيز بتبقى Unspecified، فبنثبت إنها UTC عشان تطلع بـ Z
        EatenAt = DateTime.SpecifyKind(
            log.EatenAt ?? DateTime.SpecifyKind(log.Date, DateTimeKind.Utc),
            DateTimeKind.Utc)
    };
    #endregion

}
