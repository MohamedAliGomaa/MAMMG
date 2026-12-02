using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.DTOs.Nutrition.Weight
{
    public class LogWeightDto
    {

        [Required(ErrorMessage = "الوزن مطلوب")]
        [Range(30, 300, ErrorMessage = "الوزن لازم يكون بين 30 و300 كجم")]
        public decimal? WeightKg { get; set; }




    }
}
