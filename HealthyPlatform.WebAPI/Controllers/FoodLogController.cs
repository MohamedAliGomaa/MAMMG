using HealthyPlatform.Application.DTOs.Nutrition.FoodLog;
using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HealthyPlatform.API.Controllers
{
    [ApiController]
    [Route("api/food-log")]
    [Authorize]
    public class FoodLogController : ControllerBase
    {
        private readonly IFoodLogService _foodLogService;

        public FoodLogController(IFoodLogService foodLogService)
        {
            _foodLogService = foodLogService;
        }

        // GET /api/food-log?from=&to=
        // سجلات الأكل في الفترة (الطرفين اختياريين)
        [ProducesResponseType(typeof(ApiResponse<List<FoodLogDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpGet]
        public async Task<IActionResult> GetRange([FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _foodLogService.GetRangeAsync(userId, from, to);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

        // POST /api/food-log
        [ProducesResponseType(typeof(ApiResponse<FoodLogDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpPost]
        public async Task<IActionResult> Log([FromBody] LogFoodLogDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _foodLogService.LogAsync(userId, dto);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

        /// <summary>
        /// حذف سجل أكل بالرقم (DELETE /api/food-log/{id}). بيرجع data = true لو اتحذف،
        /// و400 بنفس الظرف لو السجل مش موجود أو مش بتاع المستخدم الحالي.
        /// </summary>
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _foodLogService.DeleteAsync(userId, id);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }
    }
}
