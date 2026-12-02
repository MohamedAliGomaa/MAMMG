using HealthyPlatform.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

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
        [HttpGet("foods")]
        public async Task<IActionResult> SearchFoods([FromQuery] string? query, [FromQuery] string? category)
        {
            var foods = await _foodSearchService.SearchFoodsAsync(query ?? "", category);
            return Ok(foods);
        }
        #endregion

    }
}
