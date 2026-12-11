using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.Interfaces
{
    public interface IAuthService
      {
        Task<ApiResponse<string>> RegisterAsync(RegisterDto dto);
        Task<ApiResponse<AuthResponseDto>> VerifyRegistrationOtpAsync(VerifyRegistrationOtpDto dto);

        Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto);

        Task<ApiResponse<string>> ForgotPasswordAsync(ForgotPasswordDto dto);
        Task<ApiResponse<string>> VerifyOtpAsync(VerifyOtpDto dto);
        Task<ApiResponse<string>> ResetPasswordAsync(ResetPasswordDto dto);

        Task<ApiResponse<AuthResponseDto>> GoogleLoginAsync(GoogleLoginDto dto);

        // تغيير كلمة السر للمستخدم المسجل دخول
        Task<ApiResponse<string>> ChangePasswordAsync(string userId, ChangePasswordDto dto);

    }
}
