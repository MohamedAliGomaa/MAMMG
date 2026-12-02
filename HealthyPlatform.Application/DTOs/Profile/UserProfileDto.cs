using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.DTOs.Profile
{
    public class UserProfileDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }
        public DateTime BirthDate { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;
        public decimal HeightCm { get; set; }
        public decimal? CurrentWeightKg { get; set; }
        public decimal TargetWeightKg { get; set; }
        public string ActivityLevel { get; set; } = string.Empty;
        public string Goal { get; set; } = string.Empty;
        public int DailyWaterGoalMl { get; set; }
        public int DailyCalorieGoal { get; set; }
    }
}
