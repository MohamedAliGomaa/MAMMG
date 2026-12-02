using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Domain.Entities
{
    public class WeightLog
    {
        public int Id { get; set; }
        public string UserId { get; set; } = default!;
        public decimal WeightKg { get; set; }
        public DateTime LoggedAt { get; set; } = DateTime.UtcNow;
    }
}
