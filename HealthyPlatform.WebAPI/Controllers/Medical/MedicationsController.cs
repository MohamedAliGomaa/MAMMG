using HealthyPlatform.Application.DTOs.Medical.Medications;
using HealthyPlatform.Application.Interfaces.IMedicalService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HealthyPlatform.WebAPI.Controllers.Medical
{
    [Route("api/medications")]
    [ApiController]
    [Authorize]
    public class MedicationsController : ControllerBase
    {
        private readonly IMedicationService _medicationService;

        public MedicationsController(IMedicationService medicationService)
        {
            _medicationService = medicationService;
        }

        // GET /api/medications
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _medicationService.GetAllAsync(userId);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

        // POST /api/medications
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SaveMedicationDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _medicationService.CreateAsync(userId, dto);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

        // PUT /api/medications/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] SaveMedicationDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _medicationService.UpdateAsync(userId, id, dto);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

        // DELETE /api/medications/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _medicationService.DeleteAsync(userId, id);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

        // POST /api/medications/{id}/doses
        // تعليم جرعة إنها اتاخدت
        [HttpPost("{id}/doses")]
        public async Task<IActionResult> LogDose(int id, [FromBody] LogDoseDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _medicationService.LogDoseAsync(userId, id, dto);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }
    }
}
