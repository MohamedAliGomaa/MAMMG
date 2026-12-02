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
        [HttpGet("today")]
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
        [HttpPost]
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

        #region DeleteWater

        [HttpDelete("{id}")]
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
        [HttpGet("weekly")]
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
