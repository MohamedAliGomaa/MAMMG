using HealthyPlatform.Application.Interfaces;
using HealthyPlatform.Application.Interfaces.Dashboard;
using HealthyPlatform.Application.Interfaces.IBlobStorageService;
using HealthyPlatform.Application.Interfaces.ICardioService;
using HealthyPlatform.Application.Interfaces.IMedicalService;
using HealthyPlatform.Application.Interfaces.ISleep;
using HealthyPlatform.Application.Interfaces.IWater;
using HealthyPlatform.Application.Interfaces.NotificationService;
using HealthyPlatform.Infrastructure.BackgroundJobs;
using HealthyPlatform.Infrastructure.Identity;
using HealthyPlatform.Infrastructure.Persistence;
using HealthyPlatform.Infrastructure.Services;
using HealthyPlatform.Infrastructure.Services.Ai;
using HealthyPlatform.Infrastructure.Services.BlobStorageService;
using HealthyPlatform.Infrastructure.Services.CardioService;
using HealthyPlatform.Infrastructure.Services.Dashbord;
using HealthyPlatform.Infrastructure.Services.FoodLog;
using HealthyPlatform.Infrastructure.Services.Medical;
using HealthyPlatform.Infrastructure.Services.NotificationService;
using HealthyPlatform.Infrastructure.Services.Sleep;
using HealthyPlatform.Infrastructure.Services.Water;
using HealthyPlatform.Infrastructure.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            // DbContext Configuration
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));

            services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequiredLength = 8;
                options.User.RequireUniqueEmail = true;

            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();


            // JWT Authentication Configuration
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidIssuer = configuration["JwtSettings:Issuer"],
                    ValidAudience = configuration["JwtSettings:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JwtSettings:Key"]!))
                };


                // علشان SignalR يقدر يبعت التوكن في الـ query string
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];
                        var path = context.HttpContext.Request.Path;

                        if (!string.IsNullOrEmpty(accessToken) &&
                            path.StartsWithSegments("/hubs/notifications"))
                        {
                            context.Token = accessToken;
                        }

                        return Task.CompletedTask;
                    }
                };
            });


            // Blob Storage Configuration
            services.Configure<BlobStorageSettings>(
                configuration.GetSection("AzureBlobStorage"));



            // Register Application Services
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IProfileService, ProfileService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IFoodSearchService, FoodSearchService>();
            services.AddScoped<IWeightService, WeightService>();
            services.AddScoped<INutritionService, NutritionService>();
            services.AddScoped<IWaterService,  WaterService>();
            services.AddScoped<ISleepService, SleepService>();
            services.AddScoped<IBlobStorageService, BlobStorageService>();
            services.AddScoped<ICardioService, CardioService>();
            services.AddScoped<INotificationService, NotificationService>();
            //
            services.AddHostedService<WaterReminderWorker>();
            services.AddHostedService<VitalsReminderWorker>();
            services.AddHostedService<MedicationReminderWorker>();
            //
            services.AddScoped<IDashboardService, DashboardService>();

            // الجزء الطبي: الضغط والسكر والتاريخ المرضي والأدوية
            services.AddScoped<IBloodPressureService, BloodPressureService>();
            services.AddScoped<IBloodSugarService, BloodSugarService>();
            services.AddScoped<IMedicalService, MedicalService>();
            services.AddScoped<IMedicalHistoryService, MedicalHistoryService>();
            services.AddScoped<IMedicationService, MedicationService>();

            // سجل الأكل
            services.AddScoped<IFoodLogService, FoodLogService>();

            // بروكسي خدمة الذكاء الاصطناعي: HttpClient واحد بيتعاد استخدامه، والمفتاح بيتقرأ وقت الطلب
            services.Configure<AiServiceSettings>(configuration.GetSection("AiService"));
            services.AddHttpClient<IAiService, AiService>((provider, client) =>
            {
                var aiSettings = provider.GetRequiredService<IOptions<AiServiceSettings>>().Value;

                // لو العنوان مش متسجل أو مش صالح، التطبيق بيقوم عادي والطلب هو اللي بيرجع 503 برسالة واضحة
                if (Uri.TryCreate(aiSettings.BaseUrl?.TrimEnd('/') + "/", UriKind.Absolute, out var baseUri))
                    client.BaseAddress = baseUri;

                client.Timeout = TimeSpan.FromSeconds(
                    aiSettings.TimeoutSeconds > 0 ? aiSettings.TimeoutSeconds : 180);
            });
            return services;





        }
    }
}