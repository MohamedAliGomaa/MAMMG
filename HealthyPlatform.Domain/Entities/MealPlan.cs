using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Domain.Entities
{
    // خطة الوجبات: كل مرة المستخدم يولد خطة بيتعمل صف هنا
    public class MealPlan
    {
        public int Id { get; set; }

        // صاحب الخطة
        public string UserId { get; set; } = default!;

        // السعرات اليومية المستهدفة وقت إنشاء الخطة
        public int TotalCalories { get; set; }

        // true = دي الخطة الحالية، والقديمة بتتحول false
        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // الأصناف اللي جوه الخطة
        public List<MealPlanItem> Items { get; set; } = new();
    }
}
