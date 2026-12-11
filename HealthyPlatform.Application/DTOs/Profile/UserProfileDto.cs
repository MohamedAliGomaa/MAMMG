using System;

namespace HealthyPlatform.Application.DTOs.Profile
{
    /// <summary>بيانات الملف الشخصي (GET /api/Profile).</summary>
    public class UserProfileDto
    {
        public string FullName { get; set; } = string.Empty;

        /// <summary>الاسم الأول (أول كلمة في الاسم الكامل).</summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>باقي الاسم بعد أول كلمة.</summary>
        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        /// <summary>رقم التليفون المسجل في الحساب (ممكن يكون null).</summary>
        public string? PhoneNumber { get; set; }

        /// <summary>تاريخ الميلاد (نفس BirthDate باسم أوضح).</summary>
        public DateTime DateOfBirth { get; set; }

        public string? ImageUrl { get; set; }

        public DateTime BirthDate { get; set; }

        public int Age { get; set; }

        /// <summary>Male أو Female.</summary>
        public string Gender { get; set; } = string.Empty;

        public decimal HeightCm { get; set; }
        public decimal? CurrentWeightKg { get; set; }

        /// <summary>الوزن المستهدف بالكيلوجرام.</summary>
        public decimal TargetWeightKg { get; set; }

        /// <summary>Sedentary أو LightlyActive أو ModeratelyActive أو VeryActive أو ExtraActive.</summary>
        public string ActivityLevel { get; set; } = string.Empty;

        /// <summary>WeightLoss أو Maintenance أو WeightGain.</summary>
        public string Goal { get; set; } = string.Empty;

        public int DailyWaterGoalMl { get; set; }
        public int DailyCalorieGoal { get; set; }
    }
}
