using HealthyPlatform.Application.DTOs.Medical.BloodPressure;
using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.Interfaces.IMedicalService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HealthyPlatform.WebAPI.Controllers.Medical
{
    [Route("api/blood-pressure")]
    [ApiController]
    [Authorize]
    public class BloodPressureController : ControllerBase
    {
        private readonly IBloodPressureService _bloodPressureService;

        public BloodPressureController(IBloodPressureService bloodPressureService)
        {
            _bloodPressureService = bloodPressureService;
        }

        // POST /api/blood-pressure
        // تسجيل قراءة ضغط جديدة
        [ProducesResponseType(typeof(ApiResponse<BloodPressureDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpPost]
        public async Task<IActionResult> Log([FromBody] LogBloodPressureDto dto)
        {
            // رقم المستخدم من الـ Token (مش من الفرونت، عشان محدش يتلاعب)
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _bloodPressureService.LogAsync(userId, dto);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

        // GET /api/blood-pressure?from=&to=
        // قراءات الفترة (الطرفين اختياريين)
        [ProducesResponseType(typeof(ApiResponse<List<BloodPressureDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpGet]
        public async Task<IActionResult> GetRange([FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _bloodPressureService.GetRangeAsync(userId, from, to);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

        // GET /api/blood-pressure/latest
        // آخر قراءة ضغط
        [ProducesResponseType(typeof(ApiResponse<BloodPressureDto?>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpGet("latest")]
        public async Task<IActionResult> GetLatest()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _bloodPressureService.GetLatestAsync(userId);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

        // DELETE /api/blood-pressure/{id}
        // حذف قراءة ضغط للمستخدم الحالي
        /// <summary>حذف قراءة ضغط.</summary>
        /// <remarks>
        /// نفس سلوك DELETE /api/weight/{id} بالظبط: 200 بالظرف وفي data القيمة true،
        /// و400 بـ succeeded = false لو القراءة مش موجودة أو بتاعة مستخدم تاني.
        /// </remarks>
        /// <param name="id">رقم القراءة اللي راجع في id من GET /api/blood-pressure.</param>
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _bloodPressureService.DeleteAsync(userId, id);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }
    }
}
