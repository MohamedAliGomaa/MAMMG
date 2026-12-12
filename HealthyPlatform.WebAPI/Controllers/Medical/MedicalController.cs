using HealthyPlatform.Application.Interfaces.IMedicalService;
using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Medical;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HealthyPlatform.WebAPI.Controllers.Medical
{
    [Route("api/medical")]
    [ApiController]
    [Authorize]
    public class MedicalController : ControllerBase
    {
        private readonly IMedicalService _medicalService;

        public MedicalController(IMedicalService medicalService)
        {
            _medicalService = medicalService;
        }

        // GET /api/medical/today
        // بيرجع هل فيه ضغط/سكر النهاردة + آخر قراءة لكل واحد
        [ProducesResponseType(typeof(ApiResponse<MedicalTodayDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpGet("today")]
        public async Task<IActionResult> GetToday()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _medicalService.GetTodayAsync(userId);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }
    }
}
