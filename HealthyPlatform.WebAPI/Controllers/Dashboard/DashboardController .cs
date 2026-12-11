using HealthyPlatform.Application.Interfaces.Dashboard;
using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HealthyPlatform.WebAPI.Controllers.Dashboard
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]   // لازم المستخدم يكون مسجل دخول (Token)
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        // GET /api/dashboard
        // بيرجع الداشبورد كلها في رد واحد
        [ProducesResponseType(typeof(ApiResponse<DashboardDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpGet]
        public async Task<IActionResult> GetDashboard()
        {
            // رقم المستخدم من الـ Token (مش من الفرونت، عشان محدش يتلاعب)
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _dashboardService.GetDashboardAsync(userId);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

    }

}
