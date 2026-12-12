using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Profile;
using HealthyPlatform.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HealthyPlatform.WebAPI.Controllers
{

    [Authorize] // محمي بالـ JWT Token
    [Route("api/[controller]")]
    [ApiController]
    public class ProfileController : ControllerBase
    {

        private readonly IProfileService _profileService;
        public ProfileController(IProfileService profileService)
        {
             _profileService = profileService;
        }

        #region GetProfile
        /// <summary>
        /// الملف الشخصي: الاسم الأول واسم العائلة والإيميل والتليفون وتاريخ الميلاد،
        /// بالإضافة للطول والوزن الحالي والمستهدف والأهداف اليومية.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<UserProfileDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult>GetProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(userId == null)
            {
                return Unauthorized();
            }

            var result = await _profileService.GetProfileAsync(userId);
            if (!result.Succeeded)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
        #endregion

        #region UpdateProfile
        /// <summary>تعديل بيانات الملف الشخصي (الجنس، الطول، الوزن الحالي والمستهدف، النشاط، الهدف).</summary>
        [HttpPut]
        [ProducesResponseType(typeof(ApiResponse<UserProfileDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto )
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _profileService.UpdateProfileAsync(userId, dto);
            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }
        #endregion


    }
}
