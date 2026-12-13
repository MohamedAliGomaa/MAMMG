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

        /// <summary>
        /// حالة كارديو النهاردة: إجمالي كل جلسات النهاردة (المدة والمسافة والسعرات وعدد الجلسات).
        /// نوع النشاط بيرجع لو كل جلسات اليوم من نفس النوع، وغير كده null.
        /// </summary>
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
        /// تسجيل كارديو النهاردة كرقم واحد (للداشبورد القديم): المدة مطلوبة، ونوع النشاط
        /// (indoor/outdoor/bodyweight) ومعرّف النشاط والمسافة والسعرات اختياريين.
        /// بيستبدل كل جلسات النهاردة بجلسة واحدة - العميل الجديد يسجل جلسة جلسة بـ POST /api/Cardio.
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


        /// <summary>إلغاء علامة Done: بيمسح كل جلسات النهاردة.</summary>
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
        /// صف لكل جلسة. نفس GET /api/Cardio من غير حقول الوقت.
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

        #region Sessions

        /// <summary>
        /// تسجيل جلسة كارديو جديدة: النوع والمدة والمسافة والسعرات ووقت الجلسة (ISO 8601 UTC).
        /// بيرجع الجلسة اللي اتسجلت برقمها. أكتر من جلسة في نفس اليوم مسموح.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<CardioSessionDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> CreateSession([FromBody] CreateCardioSessionDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _cardioService.CreateSessionAsync(userId, dto);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }


        /// <summary>
        /// كل جلسات الكارديو في فترة (from و to اختياريين بصيغة yyyy-MM-dd، وبيشملوا اليومين)،
        /// من الأقدم للأحدث. من غير باراميترز بيرجع كل الجلسات.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<CardioSessionDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetSessions([FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _cardioService.GetSessionsAsync(userId, from, to);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }


        /// <summary>
        /// تعديل جلسة موجودة بالرقم اللي رجع من الإضافة. التعديل بيستبدل الجلسة بالكامل
        /// (أي حقل اختياري مبعوت null بيتشال من الجلسة).
        /// </summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<CardioSessionDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateSession(int id, [FromBody] CreateCardioSessionDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _cardioService.UpdateSessionAsync(userId, id, dto);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }


        /// <summary>حذف جلسة بالرقم. بيرجع الجلسة اللي اتمسحت.</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<CardioSessionDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> DeleteSession(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _cardioService.DeleteSessionAsync(userId, id);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

        #endregion
    }
}
