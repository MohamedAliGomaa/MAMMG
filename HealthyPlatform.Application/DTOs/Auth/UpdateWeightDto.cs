using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.DTOs.Auth
{
    public record UpdateWeightDto
        (
        [Required(ErrorMessage = "الوزن مطلوب")]
        [Range(30 ,300 , ErrorMessage ="برجاء ادخال وزن صحيح بالكيلو جرام ")]
         decimal Weight 
        );
        


    
}
