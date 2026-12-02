using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Auth;
using HealthyPlatform.Application.Interfaces;
using HealthyPlatform.Domain.Entities;
using HealthyPlatform.Infrastructure.Identity;
using HealthyPlatform.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Infrastructure.Services
{
    public class AuthService : IAuthService
    {

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context; 
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;

        public AuthService(UserManager<ApplicationUser> userManager , RoleManager<IdentityRole> roleManger, ApplicationDbContext context, IConfiguration configuration , IEmailService emailService)
        {
            _userManager = userManager; 
            _roleManager = roleManger;
            _context = context;
            _configuration = configuration; 
            _emailService = emailService;   

        }

        #region RegisterAsync
        public async Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterDto dto)
        {
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null)
            {
                return ApiResponse<AuthResponseDto>.Failure("البريد الإلكتروني مُسجّل بالفعل");
            }


            var user = new ApplicationUser
            {
                FulllName = $"{dto.FirstName.Trim()} {dto.LastName.Trim()}",
                Email = dto.Email,
                UserName = dto.Email,
                PhoneNumber = dto.PhoneNumber
            };

            var result = await _userManager.CreateAsync(user , dto.Password);
            if (!result.Succeeded)
            {
                var error = result.Errors.Select(e => e.Description).ToList();
                return ApiResponse<AuthResponseDto>.Failure(error, "فشل انشاء الحساب.");
            }


            //  حفظ تاريخ الميلاد أوليًا في جدول UserProfiles
            var initialProfile = new UserProfile
            {
                UserId = user.Id,
                BirthDate = dto.DateOfBirth
            };
            await _context.UserProfiles.AddAsync(initialProfile);
            await _context.SaveChangesAsync();


            // Assign Default Role "User"
            if (!await _roleManager.RoleExistsAsync("User"))
            {
                await _roleManager.CreateAsync(new IdentityRole("User"));
            }
            await _userManager.AddToRoleAsync(user, "User");

            var token = await GenerateJwtTokenAsync(user);
            var response = new AuthResponseDto
            {
                Token = token ,
                UserId = user.Id ,
                UserName = user.FulllName,
                Email = user.Email,
                Role = "User"
            };

            return ApiResponse<AuthResponseDto>.Success(response, "تم إنشاء الحساب بنجاح");

        }
        #endregion

        #region LoginAsync
        public async Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
            {
                return ApiResponse<AuthResponseDto>.Failure("البريد الإلكتروني أو كلمة السر غير صحيحة");
            }

            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault() ?? "User";

            var token = await GenerateJwtTokenAsync(user);

            var response = new AuthResponseDto
            {
                Token = token,
                UserId = user.Id,
                UserName = user.FulllName ,
                Email = user.Email!,
                Role = role
            };

            return ApiResponse<AuthResponseDto>.Success(response, "تم تسجيل الدخول بنجاح");
        }

        #endregion

        #region GenerateJwtTokenAsync
        private async Task<string> GenerateJwtTokenAsync(ApplicationUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);

            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Email, user.Email!),
            new Claim(ClaimTypes.Name, user.FulllName),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtSettings:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.UtcNow.AddDays(double.Parse(_configuration["JwtSettings:DurationInDays"]!));

            var token = new JwtSecurityToken(
                issuer: _configuration["JwtSettings:Issuer"],
                audience: _configuration["JwtSettings:Audience"],
                claims: claims,
                expires: expires,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        #endregion

        #region ForgotPasswordAsync
        public async Task<ApiResponse<string>> ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                // لحماية أمن الحسابات نرجع نجاح حتى لو الإيميل غير موجود
                return ApiResponse<string>.Success("إذا كان البريد إلكتروني مسجلاً لدينا، تم إرسال كود التعيين بنجاح");
            }

            var otp = Random.Shared.Next(100000 , 999999).ToString();
            user.ResetOtp = otp;
            user.ResetOtpExpiry = DateTime.UtcNow.AddMinutes(15);
            await _userManager.UpdateAsync(user);

            var htmlBody = $"<h3>كود تعيين كلمة السر الخاص بك هو: <b style='color:green;'>{otp}</b></h3>";
            await _emailService.SendEmailAsync(user.Email!, "رمز التحقق - Healthy Life", htmlBody);

            return ApiResponse<string>.Success("تم إرسال كود التحقق بنجاح");

        }
        #endregion

        #region VerifyOtpAsync
        // 2. التأكد من صحة كود الـ 6 أرقام
        public async Task<ApiResponse<string>> VerifyOtpAsync(VerifyOtpDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null || user.ResetOtp != dto.Otp || user.ResetOtpExpiry < DateTime.UtcNow)
                return ApiResponse<string>.Failure("رمز التحقق غير صحيح أو انتهت صلاحيته");

            var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
            user.ResetOtp = null;
            user.ResetOtpExpiry = null;
            await _userManager.UpdateAsync(user);

            return ApiResponse<string>.Success(resetToken, "رمز التحقق صحيح");
        }
        #endregion

        #region ResetPasswordAsync
        // 3. تعيين كلمة السر الجديدة
        public async Task<ApiResponse<string>> ResetPasswordAsync(ResetPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                return ApiResponse<string>.Failure("حدث خطأ أثناء العملية");

            var result = await _userManager.ResetPasswordAsync(user, dto.Token , dto.NewPassword);

            if (!result.Succeeded)
                return ApiResponse<string>.Failure(result.Errors.Select(e => e.Description).ToList(), "فشل تغيير كلمة السر");

            user.ResetOtp = null;
            user.ResetOtpExpiry = null;
            await _userManager.UpdateAsync(user);

            return ApiResponse<string>.Success("تم تغيير كلمة السر بنجاح");
        }

        #endregion


    }
}
