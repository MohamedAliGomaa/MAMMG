using HealthyPlatform.Application.DTOs.Cardio;
using HealthyPlatform.Application.DTOs.Nutrition;
using HealthyPlatform.Application.DTOs.Sleep;
using HealthyPlatform.Application.DTOs.Water;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.DTOs.Dashboard
{
    public class DashboardDto
    {
        // تاريخ النهاردة بتوقيت مصر "yyyy-MM-dd"
        public string Date { get; set; } = string.Empty;

        // أكل النهاردة: كارت Calories وMacronutrients وToday's Meals
        public NutritionTodayDto Nutrition { get; set; } = new();

        // مياه النهاردة: كارت Water Intake وDrink More Water (نفس شكل GET /api/water/today)
        public WaterTodayDto Water { get; set; } = new();

        // كارديو النهاردة: كارت Cardio Activity وStay Active (نفس شكل GET /api/cardio/today)
        public CardioTodayDto Cardio { get; set; } = new();

        // آخر نومة: كارت Sleep وSleep Well
        public SleepLatestDto Sleep { get; set; } = new();

        // الرسوم الأسبوعية
        public DashboardWeeklyDto Weekly { get; set; } = new();
    }

    // الرسوم الأسبوعية (آخر 7 أيام لحد النهاردة): Weekly Calories وWeekly Activity
    public class DashboardWeeklyDto
    {
        public NutritionWeeklyDto Calories { get; set; } = new();   // Weekly Calories
        public WaterWeeklyDto Water { get; set; } = new();          // عمود المياه في Weekly Activity
        public CardioWeeklyDto Cardio { get; set; } = new();        // عمود الكارديو وCardio total
    }


}
