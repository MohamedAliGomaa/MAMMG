using HealthyPlatform.Application.DTOs.Nutrition;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.Interfaces
{
    public interface IFoodSearchService
    {
        // lang = "ar" بيرجع الاسم العربي في Name لو موجود
        Task<IEnumerable<FoodItemDto>> SearchFoodsAsync(string query, string? category = null, string? lang = null);
    }
}
