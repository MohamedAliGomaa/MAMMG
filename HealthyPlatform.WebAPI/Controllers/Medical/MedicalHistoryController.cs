using HealthyPlatform.Application.DTOs.Medical.MedicalHistory;
using HealthyPlatform.Application.Interfaces.IMedicalService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HealthyPlatform.WebAPI.Controllers.Medical
{
    [Route("api/medical-history")]
    [ApiController]
    [Authorize]
    public class MedicalHistoryController : ControllerBase
    {
        private readonly IMedicalHistoryService _medicalHistoryService;

        public MedicalHistoryController(IMedicalHistoryService medicalHistoryService)
        {
            _medicalHistoryService = medicalHistoryService;
        }

        // GET /api/medical-history
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _medicalHistoryService.GetAsync(userId);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

        // PUT /api/medical-history
        // بيستبدل القوايم كلها (حساسية / أمراض / عمليات / تاريخ عائلي)
        [HttpPut]
        public async Task<IActionResult> Save([FromBody] UpdateMedicalHistoryDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _medicalHistoryService.SaveAsync(userId, dto);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }
    }
}
