using HealthyPlatform.Application.DTOs.Nutrition;
using HealthyPlatform.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HealthyPlatform.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FoodSearchController : ControllerBase
    {

        private readonly IFoodSearchService _foodSearchService;

        public FoodSearchController(IFoodSearchService foodSearchService)
        {
            _foodSearchService = foodSearchService; 
        }

        #region Search
        /// <summary>
        /// بحث في جدول الأكلات. بيرجع قايمة [{id, name, nameAr, category, caloriesPer100g, ...}].
        /// لو lang=ar بيرجع الاسم العربي في name (لو موجود) وبيبحث فيه كمان.
        /// </summary>
        [HttpGet("foods")]
        [ProducesResponseType(typeof(IEnumerable<FoodItemDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> SearchFoods([FromQuery] string? query, [FromQuery] string? category, [FromQuery] string? lang)
        {
            var foods = await _foodSearchService.SearchFoodsAsync(query ?? "", category, lang);
            return Ok(foods);
        }
        #endregion

    }
}
