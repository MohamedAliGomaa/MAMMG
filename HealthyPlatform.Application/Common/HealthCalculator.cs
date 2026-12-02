using HealthyPlatform.Domain.Entities;
using HealthyPlatform.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.Common
{
    public static class HealthCalculator
    {
        public static int CalculateAge(DateTime birthDate)
        {
            var today = DateTime.UtcNow.Date;
            var age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age)) age--;
            return age;
        }

        public static int CalculateDailyWaterGoal(decimal weightKg)
        {
            var goal = (int)Math.Round(weightKg * 35m);
            return Math.Clamp(goal, 1500, 4000);
        }

        public static int CalculateDailyCalories(UserProfile profile)
        {
            var age = CalculateAge(profile.BirthDate);
            decimal weight = profile.CurrentWeightKg;
            decimal height = profile.HeighCm;

            decimal genderConstant = profile.Gender == Gender.Male ? 5m : -161m;
            decimal bmr = (10m * weight) + (6.25m * height) - (5m * age) + genderConstant;

            decimal activityMultiplier = profile.ActivityLevel switch
            {
                ActivityLevel.Sedentary => 1.2m,
                ActivityLevel.LightlyActive => 1.375m,
                ActivityLevel.ModeratelyActive => 1.55m,
                ActivityLevel.VeryActive => 1.725m,
                ActivityLevel.ExtraActive => 1.9m,
                _ => throw new ArgumentOutOfRangeException(nameof(profile.ActivityLevel))
            };

            decimal tdee = bmr * activityMultiplier;

            decimal target = profile.Goal switch
            {
                Goal.WeightLoss => tdee - 500m,
                Goal.Maintenance => tdee,
                Goal.WeightGain => tdee + 400m,
                _ => throw new ArgumentOutOfRangeException(nameof(profile.Goal))
            };

            decimal minCalories = profile.Gender == Gender.Male ? 1500m : 1200m;
            return (int)Math.Round(Math.Max(target, minCalories));
        }


        // أهداف الماكروز اليومية (جرام): بروتين 2 جم/كجم، دهون 25% من السعرات، والكارب الباقي
        public static (int Protein, int Carbs, int Fat) CalculateMacroTargets(int dailyCalories, decimal weightKg)
        {
            var protein = weightKg * 2m;                       // 4 سعرات لكل جرام
            var fat = dailyCalories * 0.25m / 9m;              // 9 سعرات لكل جرام
            var carbs = (dailyCalories - protein * 4m - fat * 9m) / 4m;

            return (
                (int)Math.Round(protein),
                (int)Math.Round(Math.Max(carbs, 0m)),          // حماية: الكارب مايبقاش سالب
                (int)Math.Round(fat)
            );
        }
    }
}
