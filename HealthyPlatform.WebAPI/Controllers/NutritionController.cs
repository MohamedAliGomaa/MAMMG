using HealthyPlatform.Application.DTOs.Nutrition;
using HealthyPlatform.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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

        // POST /api/nutrition/meal-plan/generate
        // بيستقبل اختيارات الوجبات ويرجع الخطة بالجرامات
        [HttpPost("meal-plan/generate")]
        public async Task<IActionResult> GenerateMealPlan([FromBody] GenerateMealPlanDto dto)
        {
            // رقم المستخدم من الـ Token (مش من الفرونت، عشان محدش يتلاعب)
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _nutritionService.GenerateMealPlanAsync(userId, dto);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

        // GET /api/nutrition/meal-plan
        // بيرجع الخطة النشطة الحالية بملخص السعرات والماكروز
        [HttpGet("meal-plan")]
        public async Task<IActionResult> GetCurrentMealPlan()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _nutritionService.GetCurrentMealPlanAsync(userId);

            if (!result.Succeeded) return NotFound(result);
            return Ok(result);
        }


        // PUT /api/nutrition/meal-plan/items/{id}/eaten
        // بيعلّم صنف إنه اتاكل (أو يلغي العلامة) ويرجع الخطة المحدّثة
        [HttpPut("meal-plan/items/{id}/eaten")]
        public async Task<IActionResult> SetItemEaten(int id, [FromBody] SetEatenDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _nutritionService.SetItemEatenAsync(userId, id, dto.IsEaten!.Value);

            if (!result.Succeeded) return NotFound(result);
            return Ok(result);
        }




        // GET /api/nutrition/weekly
        // بيرجع سعرات آخر 7 أيام (Weekly Calories) وإجمالي الأسبوع
        [HttpGet("weekly")]
        public async Task<IActionResult> GetWeeklyCalories()
        {
            // رقم المستخدم من الـ Token (مش من الفرونت، عشان محدش يتلاعب)
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _nutritionService.GetWeeklyCaloriesAsync(userId);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }


        // GET /api/nutrition/today-summary
        // بيرجع ملخص أكل النهاردة: السعرات والماكروز وقايمة الأصناف اللي اتاكلت
        [HttpGet("today-summary")]
        public async Task<IActionResult> GetTodaySummary()
        {
            // رقم المستخدم من الـ Token (مش من الفرونت، عشان محدش يتلاعب)
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _nutritionService.GetTodaySummaryAsync(userId);

            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }

    }
}


