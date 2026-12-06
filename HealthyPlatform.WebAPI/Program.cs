using HealthyPlatform.Application.Interfaces.NotificationService;
using HealthyPlatform.Infrastructure;
using HealthyPlatform.WebAPI.Hubs;
using Microsoft.OpenApi.Models;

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

Console.WriteLine(
    $"JWT Key loaded: {!string.IsNullOrWhiteSpace(jwtKeyCheck)}");

Console.WriteLine(
    $"JWT Key length: {jwtKeyCheck?.Length ?? 0}");

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

//تسجيل SignalR
builder.Services.AddSignalR();

builder.Services.AddSwaggerGen(options =>
{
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
});
// Register Infrastructure Services (DbContext & Identity)
builder.Services.AddInfrastructureServices(builder.Configuration);
//signalar 
builder.Services.AddScoped<INotificationPusher, SignalRNotificationPusher>();




var app = builder.Build();

app.UseCors("AllowAll");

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
