using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.DTOs.Nutrition
{
    public class SetEatenDto
    {
        [Required(ErrorMessage = "القيمة مطلوبة")]
        public bool? IsEaten { get; set; }
    }
}
