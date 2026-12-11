using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Auth;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.Interfaces
{
    public interface IAuthService
    {
        Task<ApiResponse<string>> RegisterAsync(RegisterDto dto);

        // إعادة إرسال كود التحقق للتسجيل المؤقت
        Task<ApiResponse<string>> ResendRegistrationOtpAsync(ResendRegistrationOtpDto dto);

        Task<ApiResponse<AuthResponseDto>> VerifyRegistrationOtpAsync(VerifyRegistrationOtpDto dto);

        Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto);

        // تجديد توكن الوصول بتوكن تجديد صالح
        Task<ApiResponse<RefreshTokenResponseDto>> RefreshAsync(RefreshTokenRequestDto dto);

        Task<ApiResponse<string>> ForgotPasswordAsync(ForgotPasswordDto dto);
        Task<ApiResponse<string>> VerifyOtpAsync(VerifyOtpDto dto);
        Task<ApiResponse<string>> ResetPasswordAsync(ResetPasswordDto dto);

        Task<ApiResponse<AuthResponseDto>> GoogleLoginAsync(GoogleLoginDto dto);

        // تغيير كلمة السر للمستخدم المسجل دخول
        Task<ApiResponse<string>> ChangePasswordAsync(string userId, ChangePasswordDto dto);

        // تسجيل الخروج: إلغاء توكن التجديد
        Task<ApiResponse<bool>> LogoutAsync(string userId, LogoutRequestDto dto);

        // حذف الحساب وكل بياناته (بعد التأكد من كلمة السر)
        Task<ApiResponse<bool>> DeleteAccountAsync(string userId, DeleteAccountDto dto);
    }
}
