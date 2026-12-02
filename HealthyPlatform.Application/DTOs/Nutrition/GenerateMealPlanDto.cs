using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.DTOs.Nutrition
{

    public class MealSelectionDto
    {
        // أرقام الأكلات اللي اختارها، ولازم يختار واحدة على الأقل
        [Required(ErrorMessage = "برجاء اختيار صنف واحد على الأقل لكل وجبة")]
        [MinLength(1, ErrorMessage = "برجاء اختيار صنف واحد على الأقل لكل وجبة")]
        public List<int> FoodItemIds { get; set; } = new();

        // ميعاد الوجبة (الافتراضي 8 الصبح)
        public TimeSpan MealTime { get; set; } = new TimeSpan(8, 0, 0);

        // هل يفعل التذكير ولا لأ
        public bool IsReminderEnabled { get; set; }

    }


    public class GenerateMealPlanDto
    {
        [Required] public MealSelectionDto Breakfast { get; set; } = default!;
        [Required] public MealSelectionDto Lunch { get; set; } = default!;
        [Required] public MealSelectionDto Dinner { get; set; } = default!;
        public MealSelectionDto? Snack { get; set; }

    }


}
