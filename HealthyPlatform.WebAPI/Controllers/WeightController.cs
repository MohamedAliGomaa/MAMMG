using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Nutrition.Weight;
using HealthyPlatform.Application.Interfaces;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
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

        /// <summary>تسجيل وزن جديد (وبيعيد حساب أهداف المياه والسعرات).</summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<WeightResultDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> LogWeight([FromBody] LogWeightDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _weightService.LogWeightAsync(userId, dto);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

        /// <summary>
        /// سجلات الوزن في الفترة (from و to اختياريين): [{id, weightKg, recordedAt}].
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<WeightLogDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetRange([FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _weightService.GetRangeAsync(userId, from, to);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

        /// <summary>تعديل سجل وزن موجود.</summary>
        /// <remarks>
        /// البودي: { "weightKg": 78.5 }. الرد 200 بالظرف وفي data السجل بعد التعديل.
        /// 400 بـ succeeded = false لو السجل مش موجود أو بتاع مستخدم تاني.
        /// لو السجل المعدّل هو الأحدث، البروفايل وأهداف المياه والسعرات وخطة الوجبات بيتحسبوا من جديد.
        /// </remarks>
        /// <param name="id">رقم السجل اللي راجع في id من GET /api/weight.</param>
        /// <param name="dto">الوزن الجديد في weightKg.</param>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<WeightLogDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateWeightLogDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _weightService.UpdateAsync(userId, id, dto);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

        /// <summary>حذف سجل وزن.</summary>
        /// <remarks>
        /// الرد 200 بالظرف وفي data القيمة true.
        /// 400 بـ succeeded = false لو السجل مش موجود أو بتاع مستخدم تاني.
        /// لو السجل المحذوف هو الأحدث، البروفايل بيرجع لآخر وزن قبله.
        /// </remarks>
        /// <param name="id">رقم السجل اللي راجع في id من GET /api/weight.</param>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _weightService.DeleteAsync(userId, id);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }
    }
}
