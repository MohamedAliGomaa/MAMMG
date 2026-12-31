using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.Interfaces.NotificationService;
using HealthyPlatform.Infrastructure;
using HealthyPlatform.Infrastructure.Settings;
using HealthyPlatform.WebAPI.Hubs;
using HealthyPlatform.WebAPI.Middleware;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;
using System.IO;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);

//كود الـ CORS وظيفته ببساطة إنه يسمح للـ Angular Frontend بالتواصل مع الـ Backend من خلال المتصفح.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.WithOrigins("http://localhost:4200","http://127.0.0.1:5500"  , "https://healthylifefe2026.z1.web.core.windows.net")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});



var jwtKeyCheck = builder.Configuration["JwtSettings:Key"];

// كام Google Client ID اتقري من الإعدادات (العدد بس، الأسماء مش سر بس مش محتاجينها في اللوج).
// لو الرقم صفر يبقى google-login هيرفض كل التوكنات، فاللوج هنا بيوري المشكلة بدري.
var googleClientIds = GoogleAuthSettings.ResolveClientIds(builder.Configuration);

// Add services to the container.

// ظرف واحد لكل الأخطاء: نفس شكل الرد (succeeded / message / error / data) لكل 400
// بما فيها أخطاء التحقق التلقائية من الـ DTOs، عشان العميل يقرا شكل واحد بس
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(entry => entry.Value != null && entry.Value.Errors.Count > 0)
                .SelectMany(entry => entry.Value!.Errors.Select(error =>
                    string.IsNullOrWhiteSpace(error.ErrorMessage)
                        ? $"{entry.Key} غير صحيح"
                        : error.ErrorMessage))
                .ToList();

            var body = ApiResponse<object>.Failure(errors, "بيانات الطلب غير صحيحة");

            return new BadRequestObjectResult(body);
        };
    });

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

//تسجيل SignalR
builder.Services.AddSignalR();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "HealthyPlatform API",
        Version = "v1",
        Description = @"كل ردود الـ endpoints اللي بترجع بيانات بتكون جوه ظرف واحد:
{ ""succeeded"": bool, ""message"": string, ""error"": string[] | null, ""data"": T | null }.

أخطاء 400 (بما فيها أخطاء التحقق من الحقول) بترجع نفس الظرف بـ succeeded=false و error فيها الرسائل.
أخطاء 401 (توكن ناقص أو منتهي) بترجع 401 بدون بودي.
أرقام الـ enums: SleepQuality 1=Poor, 2=Average, 3=Good, 4=Excellent — Gender 1=Male, 2=Female —
ActivityLevel 1=Sedentary, 2=LightlyActive, 3=ModeratelyActive, 4=VeryActive, 5=ExtraActive —
Goal 1=WeightLoss, 2=Maintenance, 3=WeightGain — MealType 1=Breakfast, 2=Lunch, 3=Dinner, 4=Snack —
CardioActivityType 1=Indoor, 2=Outdoor, 3=Bodyweight."
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "أدخل JWT Token هنا."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });

    // تعليقات المشاريع (أوصاف الـ endpoints والـ DTOs والـ enums) بتتحول لوصف في الـ swagger.json
    foreach (var project in new[] { "HealthyPlatform.WebAPI", "HealthyPlatform.Application", "HealthyPlatform.Domain" })
    {
        var xmlPath = Path.Combine(AppContext.BaseDirectory, $"{project}.xml");
        if (File.Exists(xmlPath))
            options.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
    }
});
// Register Infrastructure Services (DbContext & Identity)
builder.Services.AddInfrastructureServices(builder.Configuration);
//signalar 
builder.Services.AddScoped<INotificationPusher, SignalRNotificationPusher>();




var app = builder.Build();

// نفس معلومات التشخيص اللي كانت بتتطبع بـ Console.WriteLine، بقت على ILogger
// عشان تدخل في نفس اللوج اللي Azure بيجمعه، وبنفس التنسيق مع باقي رسايل التطبيق.
app.Logger.LogInformation(
    "JWT Key loaded: {Loaded}, length {Length}",
    !string.IsNullOrWhiteSpace(jwtKeyCheck),
    jwtKeyCheck?.Length ?? 0);

app.Logger.LogInformation("Google client IDs loaded: {Count}", googleClientIds.Length);

app.UseCors("AllowAll");

// ميدلوير الأخطاء: بيمسك أي exception مش متعالج في أي endpoint ويرجع ظرف ApiResponse.
// مكانه بعد الـ CORS عشان رد الخطأ يطلع ومعاه هيدرز الـ CORS، ويقدر الـ Angular يقراه.
app.UseMiddleware<GlobalExceptionMiddleware>();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
    app.UseSwagger();
    app.UseSwaggerUI();
//}

//app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapHub<NotificationHub>("/hubs/notifications");

app.MapControllers();

app.Run();
