using HealthyPlatform.Application.DTOs.Medical.Medications;
using HealthyPlatform.Application.Common;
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

        /// <summary>
        /// كل أدوية المستخدم. كل دواء بيجي معاه takenDoses: الجرعات اللي اتاخدت في يوم واحد
        /// (?date=yyyy-MM-dd، ولو مش مبعوت بيرجع جرعات النهاردة بتوقيت مصر).
        /// </summary>
        [ProducesResponseType(typeof(ApiResponse<List<MedicationDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] DateTime? date)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _medicationService.GetAllAsync(userId, date);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

        // POST /api/medications
        [ProducesResponseType(typeof(ApiResponse<MedicationDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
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
        [ProducesResponseType(typeof(ApiResponse<MedicationDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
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
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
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
        [ProducesResponseType(typeof(ApiResponse<MedicationDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpPost("{id}/doses")]
        public async Task<IActionResult> LogDose(int id, [FromBody] LogDoseDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _medicationService.LogDoseAsync(userId, id, dto);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

        /// <summary>
        /// إلغاء تعليم جرعة اتسجلت بالغلط (DELETE /api/medications/{id}/doses/{doseId}).
        /// بيحذف صف الجرعة وبيرجع الدواء بجرعات نفس اليوم بعد الحذف، عشان العميل
        /// يستبدل الكارت بالرد من غير ما يعمل قراءة تانية. جرعة مش بتاعة المستخدم أو
        /// مش بتاعة الدواء ده بترجع 400 بنفس الظرف.
        /// </summary>
        [ProducesResponseType(typeof(ApiResponse<MedicationDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpDelete("{id}/doses/{doseId}")]
        public async Task<IActionResult> DeleteDose(int id, int doseId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _medicationService.DeleteDoseAsync(userId, id, doseId);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

        /// <summary>
        /// جرعات الدواء اللي المستخدم علّم عليها إنه خدها في فترة
        /// (?from= و ?to= بصيغة yyyy-MM-dd، واليومين داخلين في الفترة)، من الأقدم للأحدث.
        /// من غير from و to بيرجع جرعات النهاردة (بتوقيت مصر). دواء مش بتاع المستخدم بيرجع 400.
        /// </summary>
        [ProducesResponseType(typeof(ApiResponse<List<MedicationDoseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpGet("{id}/doses")]
        public async Task<IActionResult> GetDoses(int id, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _medicationService.GetDosesAsync(userId, id, from, to);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }
    }
}
