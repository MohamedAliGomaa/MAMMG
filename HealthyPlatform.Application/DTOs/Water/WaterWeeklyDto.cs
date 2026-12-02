using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.DTOs.Water
{
    public class WaterWeeklyDto
    {

        public int AverageMl { get; set; }

        public int GoalsReached { get; set; }   

        public int DailyGoalMl { get; set; }

        public List<WaterDayDto> Days { get; set; } = new();


    }
}
