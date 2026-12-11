using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Nutrition;
using HealthyPlatform.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Security.Claims;

namespace HealthyPlatform.API.Controllers
{
    [ApiController]
    [Route("api/nutrition")]
    [Authorize]   // لازم المستخدم يكون مسجل دخول (Token)
    public class NutritionController : ControllerBase
    {
        private readonly INutritionService _nutritionService;

        public NutritionController(INutritionService nutritionService)
        {
            _nutritionService = nutritionService;
        }

        /// <summary>توليد خطة وجبات من اختيارات المستخدم.</summary>
        [HttpPost("meal-plan/generate")]
        [ProducesResponseType(typeof(ApiResponse<MealPlanDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GenerateMealPlan([FromBody] GenerateMealPlanDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _nutritionService.GenerateMealPlanAsync(userId, dto);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

        /// <summary>الخطة النشطة الحالية بملخص السعرات والماكروز.</summary>
        [HttpGet("meal-plan")]
        [ProducesResponseType(typeof(ApiResponse<MealPlanDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetCurrentMealPlan()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _nutritionService.GetCurrentMealPlanAsync(userId);

            if (!result.Succeeded) return NotFound(result);
            return Ok(result);
        }


        /// <summary>تعليم صنف في الخطة إنه اتاكل (أو إلغاء العلامة).</summary>
        [HttpPut("meal-plan/items/{id}/eaten")]
        [ProducesResponseType(typeof(ApiResponse<MealPlanDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> SetItemEaten(int id, [FromBody] SetEatenDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _nutritionService.SetItemEatenAsync(userId, id, dto.IsEaten!.Value);

            if (!result.Succeeded) return NotFound(result);
            return Ok(result);
        }


        /// <summary>سعرات آخر 7 أيام وإجمالي الأسبوع.</summary>
        [HttpGet("weekly")]
        [ProducesResponseType(typeof(ApiResponse<NutritionWeeklyDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetWeeklyCalories()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _nutritionService.GetWeeklyCaloriesAsync(userId);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }


        /// <summary>ملخص أكل النهاردة: السعرات والماكروز وقايمة الأصناف.</summary>
        [HttpGet("today-summary")]
        [ProducesResponseType(typeof(ApiResponse<NutritionTodayDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetTodaySummary()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _nutritionService.GetTodaySummaryAsync(userId);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }


        /// <summary>
        /// تسجيل وجبة: {foodId, grams, mealType, eatenAt}. بيرجع السجل اللي اتسجل برقمه.
        /// لو نفس الصنف في نفس الوجبة ونفس اليوم مسجل قبل كده، بيعمل تحديث للكمية.
        /// </summary>
        [HttpPost("entries")]
        [ProducesResponseType(typeof(ApiResponse<NutritionEntryResultDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> LogEntry([FromBody] LogNutritionEntryDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _nutritionService.LogEntryAsync(userId, dto);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

        /// <summary>
        /// سجلات الأكل في يوم (?date=yyyy-MM-dd)، ولو مش مبعوت بيرجع سجلات النهاردة.
        /// </summary>
        [HttpGet("entries")]
        [ProducesResponseType(typeof(ApiResponse<List<NutritionEntryResultDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetEntries([FromQuery] DateTime? date)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _nutritionService.GetEntriesAsync(userId, date);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

        /// <summary>حذف سجل أكل.</summary>
        [HttpDelete("entries/{id}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> DeleteEntry(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _nutritionService.DeleteEntryAsync(userId, id);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

    }
}
