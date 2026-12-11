using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Cardio;
using HealthyPlatform.Application.Interfaces.ICardioService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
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

        /// <summary>حالة كارديو النهاردة: Done ولا لأ، المدة، ونوع النشاط والمسافة والسعرات.</summary>
        [HttpGet("today")]
        [ProducesResponseType(typeof(ApiResponse<CardioTodayDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetToday()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _cardioService.GetTodayAsync(userId);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }


        /// <summary>
        /// تسجيل/تعديل كارديو النهاردة (upsert): المدة مطلوبة، ونوع النشاط (indoor/outdoor/bodyweight)
        /// والمسافة والسعرات اختياريين.
        /// </summary>
        [HttpPut("today")]
        [ProducesResponseType(typeof(ApiResponse<CardioTodayDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> SaveToday([FromBody] LogCardioDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _cardioService.SaveTodayAsync(userId, dto);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }


        /// <summary>إلغاء علامة Done: بيمسح جلسة النهاردة.</summary>
        [HttpDelete("today")]
        [ProducesResponseType(typeof(ApiResponse<CardioTodayDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> ClearToday()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _cardioService.ClearTodayAsync(userId);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }


        /// <summary>آخر 7 أيام: عمود كل يوم ومجموع الأسبوع.</summary>
        [HttpGet("weekly")]
        [ProducesResponseType(typeof(ApiResponse<CardioWeeklyDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetWeekly()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _cardioService.GetWeeklyAsync(userId);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

        /// <summary>
        /// سجل جلسات الكارديو في فترة (from و to اختياريين بصيغة yyyy-MM-dd)، من الأقدم للأحدث.
        /// </summary>
        [HttpGet("history")]
        [ProducesResponseType(typeof(ApiResponse<List<CardioHistoryDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetHistory([FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _cardioService.GetHistoryAsync(userId, from, to);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }
    }
}
