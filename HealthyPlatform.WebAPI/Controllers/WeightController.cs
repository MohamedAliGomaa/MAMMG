using HealthyPlatform.Application.DTOs.Nutrition.Weight;
using HealthyPlatform.Application.Interfaces;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HealthyPlatform.API.Controllers
{
    [ApiController]
    [Route("api/weight")]
    [Authorize]
    public class WeightController : ControllerBase
    {
        private readonly IWeightService _weightService;

        public WeightController(IWeightService weightService)
        {
            _weightService = weightService;
        }

        // POST /api/weight
        [HttpPost]
        public async Task<IActionResult> LogWeight(LogWeightDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _weightService.LogWeightAsync(userId, dto);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

        // GET /api/weight?from=&to=
        // سجلات الوزن في الفترة (الطرفين اختياريين) عشان شاشة تطور الوزن
        [HttpGet]
        public async Task<IActionResult> GetRange([FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _weightService.GetRangeAsync(userId, from, to);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }
    }
}