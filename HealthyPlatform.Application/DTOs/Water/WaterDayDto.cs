using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.DTOs.Water
{
    public class WaterDayDto
    {

        public string Date { get; set; } = string.Empty;    

        public int TotalMl { get; set; }

        // ارتفاع العمود: نسبة اليوم من الهدف اليومي
        // ممكن تعدي 100 لو شرب أكتر من الهدف، والفرونت يقص العمود على 100%
        public double PercentOfGoal { get; set; }



    }
}
