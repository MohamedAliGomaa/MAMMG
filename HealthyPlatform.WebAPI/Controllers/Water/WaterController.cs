using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Water;
using HealthyPlatform.Application.Interfaces.IWater;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HealthyPlatform.WebAPI.Controllers.Water
{

    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class WaterController : ControllerBase
    {

        private readonly IWaterService _waterService;
        public WaterController(IWaterService waterService)
        {
            _waterService = waterService;   
        }

        #region GetToday
        /// <summary>
        /// ملخص مياه النهاردة: الهدف (goalMl) والمشروب (totalMl) والمتبقي، وقايمة السجلات
        /// [{id, amountMl, recordedAt}].
        /// </summary>
        [HttpGet("today")]
        [ProducesResponseType(typeof(ApiResponse<WaterTodayDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetToday()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _waterService.GetTodayAsync(userId);
            if (!result.Succeeded)
            {
                return BadRequest(result);
            }

            return Ok(result);

        }
        #endregion

        #region AddWater
        /// <summary>
        /// تسجيل كمية مياه (وقت اختياري بصيغة ISO 8601 UTC). بيرجع السجل اللي اتسجل برقمه + ملخص اليوم.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<AddWaterResultDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> AddWater([FromBody] AddWaterDto dto)
        {
            var userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userID == null)
            {
                return Unauthorized();
            }

            var result = await _waterService.AddWaterAsync(userID, dto);
            if (!result.Succeeded) return BadRequest(result);

            return Ok(result);

        }

        #endregion

        #region UpdateWater
        /// <summary>تعديل كمية أو وقت سجل مياه موجود (بالرقم اللي رجع من الإضافة).</summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<AddWaterResultDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateWater(int id, [FromBody] UpdateWaterDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _waterService.UpdateWaterAsync(userId, id, dto);
            if (!result.Succeeded) return BadRequest(result);

            return Ok(result);
        }
        #endregion

        #region DeleteWater

        /// <summary>حذف سجل مياه. بيرجع ملخص اليوم بعد الحذف.</summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<WaterTodayDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> DeleteWater(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _waterService.DeleteWaterAsync(userId, id);
            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }
        #endregion

        #region GetWeekly 
        /// <summary>إحصائيات آخر 7 أيام: المتوسط وعدد الأيام اللي وصلت للهدف والأعمدة السبعة.</summary>
        [HttpGet("weekly")]
        [ProducesResponseType(typeof(ApiResponse<WaterWeeklyDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult>GetWeekly()
        {
            var userId =  User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();  

            var result = await _waterService.GetWeeklyAsync(userId);
            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);  
        }




        #endregion

    }
}
