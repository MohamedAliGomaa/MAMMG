using HealthyPlatform.Application.Common;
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
        /// <summary>
        /// خطوة 1 من التسجيل: بيعمل طلب تسجيل مؤقت ويبعت كود تحقق 6 أرقام على الإيميل (صلاحيته 10 دقايق).
        /// الحساب مش بيتعمل غير بعد تأكيد الكود في verify-registration-otp.
        /// </summary>
        [HttpPost("register")]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var result = await _authService.RegisterAsync(dto);
            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }
        #endregion

        #region ResendRegistrationOtp
        /// <summary>
        /// إعادة إرسال كود تحقق جديد لنفس طلب التسجيل المؤقت (بدل كود انتهت صلاحيته).
        /// </summary>
        [HttpPost("resend-registration-otp")]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ResendRegistrationOtp([FromBody] ResendRegistrationOtpDto dto)
        {
            var result = await _authService.ResendRegistrationOtpAsync(dto);
            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }
        #endregion

        #region VerifyRegistrationOtp
        /// <summary>
        /// خطوة 2 من التسجيل: بيأكد الكود، بيعمل الحساب، وبيرجع توكن الوصول + توكن تجديد.
        /// </summary>
        [HttpPost("verify-registration-otp")]
        [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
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
        /// <summary>تسجيل الدخول: بيرجع توكن الوصول + توكن التجديد.</summary>
        [HttpPost("login")]
        [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);
            if (!result.Succeeded) return BadRequest(result);
            return Ok(result);
        }
        #endregion

        #region Refresh
        /// <summary>
        /// تجديد توكن الوصول بتوكن التجديد. بيرجع توكن وصول جديد وتوكن تجديد جديد،
        /// والتوكن القديم بيتلغي بعد الاستخدام. 401 لو التوكن غير صالح أو منتهي.
        /// </summary>
        [HttpPost("refresh")]
        [ProducesResponseType(typeof(ApiResponse<RefreshTokenResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequestDto dto)
        {
            var result = await _authService.RefreshAsync(dto);
            if (!result.Succeeded) return Unauthorized(result);
            return Ok(result);
        }
        #endregion

        #region GoogleLogin
        /// <summary>تسجيل الدخول بـ Google: بيرجع توكن الوصول + توكن التجديد.</summary>
        [HttpPost("google-login")]
        [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginDto dto)
        {
            var result = await _authService.GoogleLoginAsync(dto);

            if (!result.Succeeded)
                return BadRequest(result);

            return Ok(result);
        }
        #endregion


        #region ForgotPassword
        /// <summary>إرسال كود إعادة تعيين كلمة السر على الإيميل.</summary>
        [HttpPost("forgot-password")]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
        {
            var result = await _authService.ForgotPasswordAsync(dto);
            return result.Succeeded ? Ok(result) : BadRequest(result);
        }
        #endregion

        #region VerifyOtp
        /// <summary>تأكيد كود إعادة التعيين، وبيرجع توكن مؤقت لخطوة reset-password.</summary>
        [HttpPost("verify-otp")]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpDto dto)
        {
            var result = await _authService.VerifyOtpAsync(dto);
            return result.Succeeded ? Ok(result) : BadRequest(result);
        }
        #endregion

        #region ResetPassword
        /// <summary>تعيين كلمة السر الجديدة بالتوكن اللي رجع من verify-otp.</summary>
        [HttpPost("reset-password")]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            var result = await _authService.ResetPasswordAsync(dto);
            return result.Succeeded ? Ok(result) : BadRequest(result);
        }
        #endregion

        #region ChangePassword
        /// <summary>
        /// تغيير كلمة السر للمستخدم المسجل دخول (بيتأكد من كلمة السر الحالية).
        /// 200 بالظرف المعتاد بس لما كلمة السر تتغير فعلاً؛ كل حالات الفشل بترجع 400 بنفس الظرف
        /// (كلمة السر الحالية غلط، كلمة السر الجديدة مرفوضة من قواعد الحساب، أو الحساب متسجل
        /// بجوجل ومفيش عليه كلمة سر) — مش 200 وجواه فشل.
        /// </summary>
        [Authorize]
        [HttpPost("change-password")]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            // رقم المستخدم من الـ Token (مش من الفرونت)
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _authService.ChangePasswordAsync(userId, dto);
            return result.Succeeded ? Ok(result) : BadRequest(result);
        }
        #endregion

        #region Logout
        /// <summary>تسجيل الخروج: بيلغي توكن التجديد. 204 بدون بودي.</summary>
        [Authorize]
        [HttpPost("logout")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Logout([FromBody] LogoutRequestDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _authService.LogoutAsync(userId, dto);
            if (!result.Succeeded) return BadRequest(result);

            return NoContent();
        }
        #endregion

        #region DeleteAccount
        /// <summary>
        /// حذف الحساب وكل بياناته نهائيًا (بعد التأكد من كلمة السر). 204 بدون بودي.
        /// </summary>
        [Authorize]
        [HttpDelete("account")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> DeleteAccount([FromBody] DeleteAccountDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _authService.DeleteAccountAsync(userId, dto);
            if (!result.Succeeded) return BadRequest(result);

            return NoContent();
        }
        #endregion

    }
}
