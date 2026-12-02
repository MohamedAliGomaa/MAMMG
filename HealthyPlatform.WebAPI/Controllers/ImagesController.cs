using HealthyPlatform.Application.Interfaces.IBlobStorageService;
using HealthyPlatform.Application.Interfaces;
using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthyPlatform.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ImagesController : ControllerBase
    {
        private readonly IProfileService _profileService;

        public ImagesController(IProfileService profileService)
        {
            _profileService = profileService;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Please Select an image.");

            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User not found.");

            using var stream = file.OpenReadStream();

            var result = await _profileService.UploadProfileImageAsync(
                userId,
                stream,
                file.FileName,
                file.ContentType);

            if (!result.Succeeded)
                return BadRequest(result);

            return Ok(result);
        }




        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteImage()
        {
            var userId = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User not found.");

            var result = await _profileService.DeleteProfileImageAsync(userId);

            if (!result.Succeeded)
                return BadRequest(result);

            return Ok(result);
        }

    }
}
