using Google.Apis.Auth;
using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Auth;
using HealthyPlatform.Application.Interfaces;
using HealthyPlatform.Domain.Entities;
using HealthyPlatform.Domain.Entities.Auth;
using HealthyPlatform.Infrastructure.Identity;
using HealthyPlatform.Infrastructure.Persistence;
using HealthyPlatform.Infrastructure.Settings;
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
using System.Security.Cryptography;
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
        public async Task<ApiResponse<string>> RegisterAsync(RegisterDto dto)
        {
            var email = dto.Email.Trim().ToLower();

            var existingUser = await _userManager.FindByEmailAsync(email);

            if (existingUser != null)
            {
                return ApiResponse<string>.Failure(
                    "البريد الإلكتروني مُسجّل بالفعل"
                );
            }

            // التأكد من عدم وجود تسجيل مؤقت سابق بنفس الإيميل
            var pendingRegistration = await _context.PendingRegistrations
                .FirstOrDefaultAsync(p => p.Email == email);

            // هل ده تسجيل جديد؟
            var isNewRegistration = pendingRegistration == null;

            // إنشاء مستخدم مؤقت لحساب Hash كلمة المرور
            var tempUser = new ApplicationUser
            {
                UserName = email,
                Email = email
            };

            var passwordHash = _userManager.PasswordHasher
                .HashPassword(tempUser, dto.Password);

            // إنشاء كود تحقق من 6 أرقام
            var otp = Random.Shared.Next(100000, 1000000).ToString();

            if (isNewRegistration)
            {
                pendingRegistration = new PendingRegistration();
                await _context.PendingRegistrations.AddAsync(pendingRegistration);
            }

            pendingRegistration!.FirstName = dto.FirstName.Trim();
            pendingRegistration.LastName = dto.LastName.Trim();
            pendingRegistration.Email = email;
            pendingRegistration.PhoneNumber = dto.PhoneNumber;
            pendingRegistration.PasswordHash = passwordHash;
            pendingRegistration.DateOfBirth = dto.DateOfBirth;
            pendingRegistration.Otp = otp;
            pendingRegistration.OtpExpiry = DateTime.UtcNow.AddMinutes(10);
            pendingRegistration.CreatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            try
            {
                // إرسال كود التحقق إلى البريد الإلكتروني
                var htmlBody = $@"
            <h3>مرحباً بك في Healthy Life</h3>
            <p>كود تأكيد البريد الإلكتروني الخاص بك:</p>
            <h2 style='color:green;'>{otp}</h2>
            <p>الكود صالح لمدة 10 دقائق.</p>";

                await _emailService.SendEmailAsync(
                    email,
                    "تأكيد البريد الإلكتروني - Healthy Life",
                    htmlBody
                );

                return ApiResponse<string>.Success(
                    "تم إرسال كود التحقق إلى بريدك الإلكتروني"
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Email sending failed: {ex.Message}");

                if (isNewRegistration)
                {
                    // حذف طلب التسجيل الجديد إذا فشل الإرسال
                    _context.PendingRegistrations.Remove(pendingRegistration);
                }
                else
                {
                    // الاحتفاظ بالبيانات السابقة وإبطال الكود الجديد
                    pendingRegistration.Otp = string.Empty;
                    pendingRegistration.OtpExpiry = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();

                return ApiResponse<string>.Failure(
                    "تعذر إرسال كود التحقق. راجع البريد الإلكتروني وحاول مرة أخرى."
                );
            }
        }
        #endregion

        #region VerifyRegistrationOtpAsync
        public async Task<ApiResponse<AuthResponseDto>> VerifyRegistrationOtpAsync(
            VerifyRegistrationOtpDto dto)
        {
            var email = dto.Email.Trim().ToLower();

            var pending = await _context.PendingRegistrations
                .FirstOrDefaultAsync(p => p.Email == email);

            if (pending == null)
            {
                return ApiResponse<AuthResponseDto>.Failure(
                    "لا يوجد طلب تسجيل بهذا البريد الإلكتروني"
                );
            }

            if (pending.Otp != dto.Otp || pending.OtpExpiry < DateTime.UtcNow)
            {
                return ApiResponse<AuthResponseDto>.Failure(
                    "رمز التحقق غير صحيح أو انتهت صلاحيته"
                );
            }

            // التأكد أن الإيميل لم يتم تسجيله بالفعل
            var existingUser = await _userManager.FindByEmailAsync(email);

            if (existingUser != null)
            {
                _context.PendingRegistrations.Remove(pending);
                await _context.SaveChangesAsync();

                return ApiResponse<AuthResponseDto>.Failure(
                    "البريد الإلكتروني مُسجّل بالفعل"
                );
            }

            // إنشاء الحساب بعد نجاح التحقق
            var user = new ApplicationUser
            {
                FulllName = $"{pending.FirstName} {pending.LastName}",
                Email = pending.Email,
                UserName = pending.Email,
                PhoneNumber = pending.PhoneNumber,
                PasswordHash = pending.PasswordHash,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user);

            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();

                return ApiResponse<AuthResponseDto>.Failure(
                    errors,
                    "فشل إنشاء الحساب"
                );
            }

            // حفظ تاريخ الميلاد في UserProfiles
            var initialProfile = new UserProfile
            {
                UserId = user.Id,
                BirthDate = pending.DateOfBirth
            };

            await _context.UserProfiles.AddAsync(initialProfile);

            // إضافة دور User
            if (!await _roleManager.RoleExistsAsync("User"))
            {
                await _roleManager.CreateAsync(new IdentityRole("User"));
            }

            await _userManager.AddToRoleAsync(user, "User");

            // حذف بيانات التسجيل المؤقت
            _context.PendingRegistrations.Remove(pending);
            await _context.SaveChangesAsync();

            // إنشاء JWT
            var token = await GenerateJwtTokenAsync(user);

            var refreshToken = await IssueRefreshTokenAsync(user.Id);

            var response = new AuthResponseDto
            {
                Token = token,
                RefreshToken = refreshToken.Token,
                RefreshTokenExpiresAt = refreshToken.ExpiresAt,
                UserId = user.Id,
                UserName = user.FulllName,
                Email = user.Email!,
                Role = "User"
            };

            return ApiResponse<AuthResponseDto>.Success(
                response,
                "تم تأكيد البريد الإلكتروني وإنشاء الحساب بنجاح"
            );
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
            var refreshToken = await IssueRefreshTokenAsync(user.Id);

            var response = new AuthResponseDto
            {
                Token = token,
                RefreshToken = refreshToken.Token,
                RefreshTokenExpiresAt = refreshToken.ExpiresAt,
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


        #region GoogleLoginAsync
        public async Task<ApiResponse<AuthResponseDto>> GoogleLoginAsync(GoogleLoginDto dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.IdToken))
                {
                    return ApiResponse<AuthResponseDto>.Failure(
                        "Google Token مطلوب"
                    );
                }

                // التحقق من صحة التوكن باستخدام Google
                //
                // إصلاح: كان فيه Client ID واحد بس، فأي توكن من عميل تاني كان بيترفض
                // بـ "Google Token غير صالح أو منتهي الصلاحية" (الرسالة اللي بتطلع
                // لما الـ aud مش في قائمة الجمهور المسموح).
                //
                // دلوقتي بنقبل قائمة: GoogleAuth:ClientId القديم + GoogleAuth:ClientIds،
                // فالفرونت القديم (Angular) والجديد بيشتغلوا على نفس الـ API.
                var audiences = GoogleAuthSettings.ResolveClientIds(_configuration);

                // مفيش ولا Client ID متضبط: بنرفض هنا. لازم نرفض قبل ما ننده ValidateAsync،
                // لأن Google.Apis.Auth بيتخطى التحقق من الـ aud خالص لو القائمة فاضية،
                // وساعتها أي توكن جوجل من أي تطبيق هيتقبل.
                if (audiences.Length == 0)
                {
                    Console.WriteLine(
                        "Google login rejected: neither GoogleAuth:ClientId nor GoogleAuth:ClientIds is configured");

                    return ApiResponse<AuthResponseDto>.Failure(
                        "Google Token غير صالح أو منتهي الصلاحية"
                    );
                }

                var settings = new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = audiences
                };

                var payload = await GoogleJsonWebSignature.ValidateAsync(
                    dto.IdToken,
                    settings
                );

                // التأكد من أن البريد الإلكتروني موثق من Google
                if (string.IsNullOrWhiteSpace(payload.Email) ||
                    !payload.EmailVerified)
                {
                    return ApiResponse<AuthResponseDto>.Failure(
                        "تعذر التحقق من البريد الإلكتروني باستخدام Google"
                    );
                }

                var email = payload.Email.Trim().ToLower();

                // البحث عن المستخدم
                var user = await _userManager.FindByEmailAsync(email);

                bool isNewUser = false;

                // لو المستخدم مش موجود ننشئ حساب جديد
                if (user == null)
                {
                    var fullName = !string.IsNullOrWhiteSpace(payload.Name)
                        ? payload.Name
                        : email.Split('@')[0];

                    user = new ApplicationUser
                    {
                        FulllName = fullName,
                        Email = email,
                        UserName = email,
                        EmailConfirmed = true
                    };

                    var createResult = await _userManager.CreateAsync(user);

                    if (!createResult.Succeeded)
                    {
                        return ApiResponse<AuthResponseDto>.Failure(
                            createResult.Errors.Select(e => e.Description).ToList(),
                            "فشل إنشاء حساب Google"
                        );
                    }

                    // التأكد من وجود دور User
                    if (!await _roleManager.RoleExistsAsync("User"))
                    {
                        await _roleManager.CreateAsync(new IdentityRole("User"));
                    }

                    var roleResult = await _userManager.AddToRoleAsync(user, "User");

                    if (!roleResult.Succeeded)
                    {
                        await _userManager.DeleteAsync(user);

                        return ApiResponse<AuthResponseDto>.Failure(
                            roleResult.Errors.Select(e => e.Description).ToList(),
                            "فشل إضافة دور المستخدم"
                        );
                    }

                    isNewUser = true;
                }

                // لو الحساب موجود بالفعل نستخدم دوره الحالي
                var roles = await _userManager.GetRolesAsync(user);
                var role = roles.FirstOrDefault() ?? "User";

                // إنشاء JWT الخاص بتطبيقنا
                var token = await GenerateJwtTokenAsync(user);

                var refreshToken = await IssueRefreshTokenAsync(user.Id);

                var response = new AuthResponseDto
                {
                    Token = token,
                    RefreshToken = refreshToken.Token,
                    RefreshTokenExpiresAt = refreshToken.ExpiresAt,
                    UserId = user.Id,
                    UserName = user.FulllName,
                    Email = user.Email!,
                    Role = role,
                    IsNewUser = isNewUser
                };

                return ApiResponse<AuthResponseDto>.Success(
                    response,
                    isNewUser
                        ? "تم إنشاء الحساب باستخدام Google بنجاح"
                        : "تم تسجيل الدخول باستخدام Google بنجاح"
                );
            }
            catch (InvalidJwtException)
            {
                return ApiResponse<AuthResponseDto>.Failure(
                    "Google Token غير صالح أو منتهي الصلاحية"
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Google Login Error: {ex}");

                return ApiResponse<AuthResponseDto>.Failure(
                    "حدث خطأ أثناء تسجيل الدخول باستخدام Google"
                );
            }
        }
        #endregion

#region ChangePasswordAsync
        // تغيير كلمة السر: بنتأكد من كلمة السر الحالية الأول، وبعدين بنحفظ الجديدة
        //
        // إصلاح: كان بيرجع "Incorrect password." مع كلمة سر صح في تلات حالات:
        //   1. كلمة السر مبعوتة وفيها مسافة أو سطر جديد على الآخر (كيبورد/autofill)، وIdentity
        //      بيقارن النص زي ما هو، فبنتأكد من النص زي ما اتبعت وبعدين من النص من غير مسافات.
        //   2. الحساب متسجل بجوجل ومفيش عليه كلمة سر خالص، فـ UserManager بيرجع PasswordMismatch
        //      لأي كلمة سر؛ بقى بيقول للمستخدم الحقيقة بدل "كلمة السر غلط".
        //   3. كلمة السر الجديدة مرفوضة من قواعد Identity، وكان بيرجع نفس رسالة "فشل تغيير
        //      كلمة السر" بدون تفريق؛ بقى بيرجع رسالة إن الجديدة هي المرفوضة.
        public async Task<ApiResponse<string>> ChangePasswordAsync(string userId, ChangePasswordDto dto)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return ApiResponse<string>.Failure("المستخدم غير موجود", "المستخدم غير موجود");

            // حساب جوجل: مفيش كلمة سر متخزنة، فمفيش "كلمة سر حالية" تتأكد أصلاً
            if (string.IsNullOrEmpty(user.PasswordHash))
                return ApiResponse<string>.Failure(
                    "الحساب ده متسجل بجوجل ومفيش عليه كلمة سر، سجّل الدخول بجوجل",
                    "الحساب ده متسجل بجوجل ومفيش عليه كلمة سر");

            var currentPassword = dto.CurrentPassword;

            // بنقبل كلمة السر زي ما اتبعت، ولو فشلت بنجرب من غير المسافات اللي على الطرفين
            // (مش بنغيّر كلمة السر المتخزنة، ومش بنقبل كلمة سر غلط: المقارنة بتتعاد بالهاش)
            if (!await _userManager.CheckPasswordAsync(user, currentPassword))
            {
                var trimmed = currentPassword?.Trim();

                if (string.IsNullOrEmpty(trimmed) || trimmed == currentPassword ||
                    !await _userManager.CheckPasswordAsync(user, trimmed))
                {
                    return ApiResponse<string>.Failure(
                        "كلمة السر الحالية غير صحيحة",
                        "كلمة السر الحالية غير صحيحة");
                }

                currentPassword = trimmed;
            }

            var result = await _userManager.ChangePasswordAsync(user, currentPassword, dto.NewPassword);

            if (!result.Succeeded)
                return ApiResponse<string>.Failure(
                    result.Errors.Select(e => e.Description).ToList(),
                    "كلمة السر الجديدة مرفوضة");

            return ApiResponse<string>.Success("تم تغيير كلمة السر بنجاح");
        }
        #endregion

        #region ResendRegistrationOtpAsync
        // إعادة إرسال كود التحقق للتسجيل المؤقت (6 أرقام، صلاحية 10 دقايق)
        public async Task<ApiResponse<string>> ResendRegistrationOtpAsync(ResendRegistrationOtpDto dto)
        {
            var email = dto.Email.Trim().ToLower();

            var pending = await _context.PendingRegistrations
                .FirstOrDefaultAsync(p => p.Email == email);

            if (pending == null)
            {
                return ApiResponse<string>.Failure(
                    "لا يوجد طلب تسجيل بهذا البريد الإلكتروني، ابدأ التسجيل من جديد"
                );
            }

            var otp = Random.Shared.Next(100000, 1000000).ToString();
            pending.Otp = otp;
            pending.OtpExpiry = DateTime.UtcNow.AddMinutes(10);

            await _context.SaveChangesAsync();

            try
            {
                var htmlBody = $@"
            <h3>مرحباً بك في Healthy Life</h3>
            <p>كود تأكيد البريد الإلكتروني الخاص بك:</p>
            <h2 style='color:green;'>{otp}</h2>
            <p>الكود صالح لمدة 10 دقائق.</p>";

                await _emailService.SendEmailAsync(
                    email,
                    "تأكيد البريد الإلكتروني - Healthy Life",
                    htmlBody
                );

                return ApiResponse<string>.Success("تم إرسال كود تحقق جديد إلى بريدك الإلكتروني");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Email sending failed: {ex.Message}");

                pending.Otp = string.Empty;
                pending.OtpExpiry = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                return ApiResponse<string>.Failure(
                    "تعذر إرسال كود التحقق. راجع البريد الإلكتروني وحاول مرة أخرى."
                );
            }
        }
        #endregion

        #region RefreshAsync
        // تجديد توكن الوصول: بنقرا توكن التجديد من الداتابيز (بالـ hash)، وبنلغيه ونطلع واحد جديد
        public async Task<ApiResponse<RefreshTokenResponseDto>> RefreshAsync(RefreshTokenRequestDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.RefreshToken))
                return ApiResponse<RefreshTokenResponseDto>.Failure("توكن التجديد مطلوب");

            var hash = HashToken(dto.RefreshToken.Trim());

            var stored = await _context.RefreshTokens
                .FirstOrDefaultAsync(t => t.TokenHash == hash);

            if (stored == null || stored.RevokedAt != null || stored.ExpiresAt <= DateTime.UtcNow)
                return ApiResponse<RefreshTokenResponseDto>.Failure("توكن التجديد غير صالح أو انتهت صلاحيته");

            var user = await _userManager.FindByIdAsync(stored.UserId);
            if (user == null)
                return ApiResponse<RefreshTokenResponseDto>.Failure("توكن التجديد غير صالح أو انتهت صلاحيته");

            var accessToken = await GenerateJwtTokenAsync(user);

            // تدوير التوكن: القديم بيتلغي والجديد بيتسجل في نفس الحفظة
            var newToken = GenerateRefreshTokenValue();
            var expiresAt = DateTime.UtcNow.AddDays(RefreshTokenLifetimeDays);

            stored.RevokedAt = DateTime.UtcNow;
            stored.ReplacedByTokenHash = HashToken(newToken);

            _context.RefreshTokens.Add(new RefreshToken
            {
                UserId = user.Id,
                TokenHash = HashToken(newToken),
                ExpiresAt = expiresAt,
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();

            return ApiResponse<RefreshTokenResponseDto>.Success(new RefreshTokenResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = newToken,
                RefreshTokenExpiresAt = expiresAt
            }, "تم تجديد التوكن بنجاح");
        }
        #endregion

        #region LogoutAsync
        // تسجيل الخروج: بنلغي توكن التجديد اللي اتبعت (لو بتاع المستخدم ده)
        public async Task<ApiResponse<bool>> LogoutAsync(string userId, LogoutRequestDto dto)
        {
            if (!string.IsNullOrWhiteSpace(dto.RefreshToken))
            {
                var hash = HashToken(dto.RefreshToken.Trim());

                var stored = await _context.RefreshTokens
                    .FirstOrDefaultAsync(t => t.TokenHash == hash && t.UserId == userId);

                if (stored != null && stored.RevokedAt == null)
                {
                    stored.RevokedAt = DateTime.UtcNow;
                    await _context.SaveChangesAsync();
                }
            }

            // الرد واحد سواء التوكن موجود أو لأ: تسجيل الخروج مش بيكشف حاجة
            return ApiResponse<bool>.Success(true, "تم تسجيل الخروج بنجاح");
        }
        #endregion

        #region DeleteAccountAsync
        // حذف الحساب: بنتأكد من كلمة السر، وبعدين بنمسح بيانات المستخدم كلها وبعده الحساب نفسه
        public async Task<ApiResponse<bool>> DeleteAccountAsync(string userId, DeleteAccountDto dto)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return ApiResponse<bool>.Failure("المستخدم غير موجود");

            var passwordOk = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!passwordOk)
                return ApiResponse<bool>.Failure("كلمة السر غير صحيحة");

            // 1. بيانات الصحة والملف الشخصي والتوكنات
            _context.WaterLogs.RemoveRange(_context.WaterLogs.Where(w => w.UserId == userId));
            _context.SleepLogs.RemoveRange(_context.SleepLogs.Where(s => s.UserId == userId));
            _context.CardioLogs.RemoveRange(_context.CardioLogs.Where(c => c.UserId == userId));
            _context.WeightLogs.RemoveRange(_context.WeightLogs.Where(w => w.UserId == userId));
            _context.MealLogs.RemoveRange(_context.MealLogs.Where(m => m.UserId == userId));
            _context.FoodLogEntries.RemoveRange(_context.FoodLogEntries.Where(f => f.UserId == userId));
            _context.Notifications.RemoveRange(_context.Notifications.Where(n => n.UserId == userId));
            _context.BloodPressureLogs.RemoveRange(_context.BloodPressureLogs.Where(b => b.UserId == userId));
            _context.BloodSugarLogs.RemoveRange(_context.BloodSugarLogs.Where(b => b.UserId == userId));
            _context.MedicalHistories.RemoveRange(_context.MedicalHistories.Where(m => m.UserId == userId));
            _context.Medications.RemoveRange(_context.Medications.Where(m => m.UserId == userId));
            _context.UserProfiles.RemoveRange(_context.UserProfiles.Where(p => p.UserId == userId));
            _context.RefreshTokens.RemoveRange(_context.RefreshTokens.Where(t => t.UserId == userId));

            // خطط الوجبات وأصنافها (الأصناف بتتمسح مع الخطة بالـ Cascade)
            var plans = await _context.MealPlans
                .Where(p => p.UserId == userId)
                .ToListAsync();
            _context.MealPlans.RemoveRange(plans);

            // طلبات التسجيل المؤقتة بنفس الإيميل
            if (!string.IsNullOrWhiteSpace(user.Email))
            {
                var email = user.Email.Trim().ToLower();
                _context.PendingRegistrations.RemoveRange(
                    _context.PendingRegistrations.Where(p => p.Email == email));
            }

            await _context.SaveChangesAsync();

            // 2. الحساب نفسه
            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                return ApiResponse<bool>.Failure(
                    result.Errors.Select(e => e.Description).ToList(),
                    "تعذر حذف الحساب");
            }

            return ApiResponse<bool>.Success(true, "تم حذف الحساب بنجاح");
        }
        #endregion

        #region Refresh token helpers
        // مدة صلاحية توكن التجديد بالأيام
        private const int RefreshTokenLifetimeDays = 30;

        // توكن عشوائي آمن (48 بايت ← نص base64url)
        private static string GenerateRefreshTokenValue()
        {
            var bytes = RandomNumberGenerator.GetBytes(48);
            return Convert.ToBase64String(bytes)
                .Replace("+", "-")
                .Replace("/", "_")
                .TrimEnd('=');
        }

        // بنخزن SHA-256 للتوكن (hex) مش التوكن نفسه
        private static string HashToken(string token) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

        // بتعمل توكن تجديد جديد للمستخدم وبتحفظه
        private async Task<(string Token, DateTime ExpiresAt)> IssueRefreshTokenAsync(string userId)
        {
            var token = GenerateRefreshTokenValue();
            var expiresAt = DateTime.UtcNow.AddDays(RefreshTokenLifetimeDays);

            _context.RefreshTokens.Add(new RefreshToken
            {
                UserId = userId,
                TokenHash = HashToken(token),
                ExpiresAt = expiresAt,
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();

            return (token, expiresAt);
        }
        #endregion
    }
}
