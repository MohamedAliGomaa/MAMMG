using HealthyPlatform.Application.DTOs.Medical.BloodPressure;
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
        [HttpGet("latest")]
        public async Task<IActionResult> GetLatest()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _bloodPressureService.GetLatestAsync(userId);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }
    }
}
