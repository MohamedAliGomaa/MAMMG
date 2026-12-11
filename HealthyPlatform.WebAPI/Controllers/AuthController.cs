using HealthyPlatform.Application.DTOs.Auth;
using HealthyPlatform.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HealthyPlatform.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        #region Register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var result = await _authService.RegisterAsync(dto);
            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }
        #endregion

        #region VerifyRegistrationOtp
        [HttpPost("verify-registration-otp")]
        public async Task<IActionResult> VerifyRegistrationOtp(
            [FromBody] VerifyRegistrationOtpDto dto)
        {
            var result = await _authService.VerifyRegistrationOtpAsync(dto);

            if (!result.Succeeded)
                return BadRequest(result);

            return Ok(result);
        }
        #endregion

        #region Login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);
            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }
        #endregion


        #region GoogleLogin
        [HttpPost("google-login")]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginDto dto)
        {
            var result = await _authService.GoogleLoginAsync(dto);

            if (!result.Succeeded)
                return BadRequest(result);

            return Ok(result);
        }
        #endregion


        #region ForgotPassword
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
        {
            var result = await _authService.ForgotPasswordAsync(dto);
            return result.Succeeded ? Ok(result) : BadRequest(result);
        }
        #endregion

        #region VerifyOtp
        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpDto dto)
        {
            var result = await _authService.VerifyOtpAsync(dto);
            return result.Succeeded ? Ok(result) : BadRequest(result);
        }
        #endregion

        #region ResetPassword
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            var result = await _authService.ResetPasswordAsync(dto);
            return result.Succeeded ? Ok(result) : BadRequest(result);
        }
        #endregion

        #region ChangePassword
        // POST /api/Auth/change-password
        // تغيير كلمة السر للمستخدم المسجل دخول (بيتأكد من كلمة السر الحالية)
        [Authorize]
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            // رقم المستخدم من الـ Token (مش من الفرونت)
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _authService.ChangePasswordAsync(userId, dto);
            return result.Succeeded ? Ok(result) : BadRequest(result);
        }
        #endregion

    }
}
