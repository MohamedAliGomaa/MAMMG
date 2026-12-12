using HealthyPlatform.Application.DTOs.Medical.BloodSugar;
using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.Interfaces.IMedicalService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HealthyPlatform.WebAPI.Controllers.Medical
{
    [Route("api/blood-sugar")]
    [ApiController]
    [Authorize]
    public class BloodSugarController : ControllerBase
    {
        private readonly IBloodSugarService _bloodSugarService;

        public BloodSugarController(IBloodSugarService bloodSugarService)
        {
            _bloodSugarService = bloodSugarService;
        }

        // POST /api/blood-sugar
        // تسجيل قراءة سكر جديدة
        [ProducesResponseType(typeof(ApiResponse<BloodSugarDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpPost]
        public async Task<IActionResult> Log([FromBody] LogBloodSugarDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _bloodSugarService.LogAsync(userId, dto);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

        // GET /api/blood-sugar?from=&to=
        [ProducesResponseType(typeof(ApiResponse<List<BloodSugarDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpGet]
        public async Task<IActionResult> GetRange([FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _bloodSugarService.GetRangeAsync(userId, from, to);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

        // GET /api/blood-sugar/latest
        [ProducesResponseType(typeof(ApiResponse<BloodSugarDto?>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpGet("latest")]
        public async Task<IActionResult> GetLatest()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _bloodSugarService.GetLatestAsync(userId);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }
    }
}
