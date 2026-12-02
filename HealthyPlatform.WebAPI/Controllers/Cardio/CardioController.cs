using HealthyPlatform.Application.DTOs.Cardio;
using HealthyPlatform.Application.Interfaces.ICardioService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HealthyPlatform.WebAPI.Controllers.Cardio
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CardioController : ControllerBase
    {
        private readonly ICardioService _cardioService;

        public CardioController(ICardioService cardioService)
        {
            _cardioService = cardioService;
        }

        // GET /api/cardio/today
        // بيرجع حالة الكارديو النهاردة (Done ولا لأ والمدة)
        [HttpGet("today")]
        public async Task<IActionResult> GetToday()
        {
            // رقم المستخدم من الـ Token (مش من الفرونت، عشان محدش يتلاعب)
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _cardioService.GetTodayAsync(userId);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }


        // PUT /api/cardio/today
        // بيعلّم Done: بينشئ جلسة النهاردة أو بيعدّل مدتها لو موجودة
        [HttpPut("today")]
        public async Task<IActionResult> SaveToday([FromBody] LogCardioDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _cardioService.SaveTodayAsync(userId, dto);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }


        // DELETE /api/cardio/today
        // بيشيل علامة Done: بيمسح جلسة النهاردة (ومبيرفضش لو مفيش)
        [HttpDelete("today")]
        public async Task<IActionResult> ClearToday()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _cardioService.ClearTodayAsync(userId);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }


        // GET /api/cardio/weekly
        // بيرجع آخر 7 أيام (عمود الكارديو في Weekly Activity وCardio total)
        [HttpGet("weekly")]
        public async Task<IActionResult> GetWeekly()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _cardioService.GetWeeklyAsync(userId);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }
    }
}
