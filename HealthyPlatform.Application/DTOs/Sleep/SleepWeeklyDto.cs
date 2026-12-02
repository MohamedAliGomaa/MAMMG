using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.DTOs.Sleep
{
    public class SleepWeeklyDto
    {
        public int? AverageMinutes { get; set; }

        public List<SleepDayDto> Days { get; set; } = new();


    }
}
