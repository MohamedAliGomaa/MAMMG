using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.DTOs.Nutrition.Weight
{
    public class WeightResultDto
    {
        public decimal WeightKg { get; set; }
        public decimal Bmi { get; set; }
        public int DailyWaterGoalMl { get; set; }
        public int DailyCalorieGoal { get; set; }
        public DateTime LoggedAt { get; set; }
    }
}
