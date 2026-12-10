using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Sleep;
using HealthyPlatform.Application.Interfaces.ISleep;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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
        // GET /api/sleep/summary
        // بيرجع الكروت التلاتة وSleep Goal Progress
        [HttpGet("summary")]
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
        // POST /api/sleep
        // بيحفظ سجل نوم جديد (فورم Log Your Sleep) ويرجع السجل بالمدة اللي السيرفر حسبها
        [HttpPost]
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
        // GET /api/sleep/weekly
        // بيرجع كارت Your Weekly Sleep: Weekly average والأعمدة السبعة
        [HttpGet("weekly")]
        public async Task<IActionResult> GetWeekly()
        {
            // رقم المستخدم من الـ Token (مش من الفرونت، عشان محدش يتلاعب)
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _sleepService.GetWeeklyAsync(userId);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

        #endregion

        #region GetAll
        // GET /api/sleep
        // بيرجع كل سجلات المستخدم لجدول Sleep History، الأحدث الأول
        [HttpGet]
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
        // PUT /api/sleep/{id}
        // زرار Edit: بيعدّل سجل موجود بنفس حقول الفورم ونفس قواعد الفحص
        [HttpPut("{id}")]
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
        // DELETE /api/sleep/{id}
        // زرار Delete: بيحذف سجل المستخدم نفسه
        [HttpDelete("{id}")]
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
        // GET /api/sleep/latest
        // بيرجع آخر نومة (النهاردة أو امبارح) ونسبتها من الهدف
        [HttpGet("latest")]
        public async Task<IActionResult> GetLatest()
        {
            // رقم المستخدم من الـ Token (مش من الفرونت، عشان محدش يتلاعب)
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _sleepService.GetLatestAsync(userId);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

        #endregion

    }
}
