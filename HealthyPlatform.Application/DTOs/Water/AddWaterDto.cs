using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.DTOs.Water
{
    public class AddWaterDto
    {
        [Required(ErrorMessage ="الكمية مطلوبة")]
        [Range(50 , 2000 ,ErrorMessage = "الكمية يجب ان تكون بين 50 و 2000 مل")]
        public int ? AmountMl { get; set; }
    }
}
