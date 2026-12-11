using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Sleep;
using HealthyPlatform.Application.Interfaces.ISleep;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;

namespace HealthyPlatform.WebAPI.Controllers.Sleep
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SleepController : ControllerBase
    {
        private readonly ISleepService _sleepService;

        public SleepController(ISleepService sleepService)
        {
            _sleepService = sleepService;   
        }

        #region GetSummary
        /// <summary>ملخص النوم: متوسط المدة، الهدف بالدقايق (goalMinutes)، عدد السجلات والنسبة.</summary>
        [HttpGet("summary")]
        [ProducesResponseType(typeof(ApiResponse<SleepSummaryDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetSummary()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized();
            }

           var result = await _sleepService.GetSummaryAsync(userId);
            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }
        #endregion

        #region PostLogSleep
        /// <summary>
        /// حفظ سجل نوم جديد (مع ملاحظات اختيارية). بيرجع السجل اللي اتسجل برقمه والمدة اللي السيرفر حسبها.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<SleepLogDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> LogSleep([FromBody] LogSleepDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _sleepService.LogSleepAsync(userId, dto);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }
        #endregion

        #region GetWeekly
        /// <summary>آخر 7 أيام: المتوسط والأعمدة السبعة.</summary>
        [HttpGet("weekly")]
        [ProducesResponseType(typeof(ApiResponse<SleepWeeklyDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetWeekly()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _sleepService.GetWeeklyAsync(userId);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

        #endregion

        #region GetAll
        /// <summary>
        /// كل سجلات النوم (الأحدث الأول): id, sleepDate, bedtime, wakeTime, quality, note, durationMinutes.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<SleepLogDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetAll()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _sleepService.GetAllAsync(userId);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }
        #endregion

        #region UpdateSleep
        /// <summary>تعديل سجل نوم موجود (نفس حقول الإضافة، بما فيها الملاحظات).</summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<SleepLogDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateSleep(int id, [FromBody] LogSleepDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _sleepService.UpdateSleepAsync(userId, id, dto);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }
        #endregion

        #region DeleteSleep
        /// <summary>حذف سجل نوم.</summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> DeleteSleep(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _sleepService.DeleteSleepAsync(userId, id);

            if (!result.Succeeded) return NotFound(result);
            return Ok(result);
        }
        #endregion

        #region GetLatest
        /// <summary>آخر نومة (النهاردة أو امبارح) ونسبتها من الهدف.</summary>
        [HttpGet("latest")]
        [ProducesResponseType(typeof(ApiResponse<SleepLatestDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetLatest()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _sleepService.GetLatestAsync(userId);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

        #endregion

    }
}
