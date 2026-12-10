using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Dashboard;
using HealthyPlatform.Application.Interfaces;
using HealthyPlatform.Application.Interfaces.Dashboard;
using HealthyPlatform.Application.Interfaces.ICardioService;
using HealthyPlatform.Application.Interfaces.ISleep;
using HealthyPlatform.Application.Interfaces.IWater;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Infrastructure.Services.Dashbord
{
    public class DashboardService : IDashboardService
    {
        private readonly INutritionService _nutrition;
        private readonly IWaterService _water;
        private readonly ICardioService _cardio;
        private readonly ISleepService _sleep;

        public DashboardService(
            INutritionService nutrition,
            IWaterService water,
            ICardioService cardio,
            ISleepService sleep)
        {
            _nutrition = nutrition;
            _water = water;
            _cardio = cardio;
            _sleep = sleep;
        }

        #region GetDashboardAsync
        // بتجمع الداشبورد كلها من الـ Services الموجودة
        public async Task<ApiResponse<DashboardDto>> GetDashboardAsync(string userId)
        {
            // النداءات ورا بعض (مش مع بعض) لأنها بتشارك نفس الـ DbContext

            // الأكل والمياه بيفشلوا بس لو بروفايل المستخدم ناقص (مفيش هدف سعرات أو مياه)
            var nutritionToday = await _nutrition.GetTodaySummaryAsync(userId);
            var waterToday = await _water.GetTodayAsync(userId);
            if (!nutritionToday.Succeeded || !waterToday.Succeeded)
                return ApiResponse<DashboardDto>.Failure("برجاء إكمال بيانات البروفايل أولاً");

            var cardioToday = await _cardio.GetTodayAsync(userId);
            var sleepLatest = await _sleep.GetLatestAsync(userId);

            // الرسوم الأسبوعية
            var caloriesWeekly = await _nutrition.GetWeeklyCaloriesAsync(userId);
            var waterWeekly = await _water.GetWeeklyAsync(userId);
            var cardioWeekly = await _cardio.GetWeeklyAsync(userId);

            return ApiResponse<DashboardDto>.Success(new DashboardDto
            {
                // تاريخ النهاردة بتوقيت مصر
                Date = EgyptTime.TodayLocal().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                Nutrition = nutritionToday.Data!,
                Water = waterToday.Data!,
                Cardio = cardioToday.Data!,
                Sleep = sleepLatest.Data!,
                Weekly = new DashboardWeeklyDto
                {
                    Calories = caloriesWeekly.Data!,
                    Water = waterWeekly.Data!,
                    Cardio = cardioWeekly.Data!
                }
            });
        }

    }
    #endregion
}
