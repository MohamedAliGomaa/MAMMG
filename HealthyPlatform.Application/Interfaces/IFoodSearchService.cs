using HealthyPlatform.Application.DTOs.Nutrition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.Interfaces
{
    public interface IFoodSearchService
    {
        Task<IEnumerable<FoodItemDto>> SearchFoodsAsync(string query, string? category = null);
    }
}
