using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.DTOs.Nutrition
{
    public record FoodItemDto(
      int Id,
      string Name,
      string Category ,
      double CaloriesPer100g,
      double ProteinPer100g,
      double CarbsPer100g,
      double FatPer100g
    );
    
    
}
