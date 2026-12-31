using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using HealthyPlatform.Application.Common;

namespace HealthyPlatform.WebAPI.Middleware
{
    /// <summary>
    /// ميدلوير واحد بيمسك أي exception مش متعالج جوه أي endpoint.
    /// بيسجله بـ ILogger (بالتفاصيل الكاملة)، وبيرجع للعميل نفس ظرف ApiResponse
    /// اللي الـ controllers بترجعه، عشان الـ Angular والـ Flutter يفضلوا يقرأوا شكل واحد.
    /// </summary>
    public class GlobalExceptionMiddleware
    {
        // نفس إعدادات الـ JSON اللي ASP.NET بيستخدمها في الـ controllers (camelCase)،
        // عشان شكل الرد يفضل متطابق: succeeded / message / error / data.
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;
        private readonly IHostEnvironment _environment;

        public GlobalExceptionMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger,
            IHostEnvironment environment)
        {
            _next = next;
            _logger = logger;
            _environment = environment;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
            {
                // العميل قفل الاتصال قبل ما الطلب يخلص. ده مش خطأ في السيرفر،
                // فبنسجله Information بس ومش بنحاول نرد على اتصال مقفول.
                _logger.LogInformation(
                    "Request cancelled by the client: {Method} {Path}",
                    context.Request.Method,
                    context.Request.Path);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var (statusCode, message, error) = MapException(exception);

            // التفاصيل الكاملة (مع الـ stack trace) بتروح للوج بس.
            _logger.LogError(
                exception,
                "Unhandled exception for {Method} {Path} (returned {StatusCode})",
                context.Request.Method,
                context.Request.Path,
                statusCode);

            if (context.Response.HasStarted)
            {
                // الرد بدأ يتكتب خلاص ومش ممكن نغيره، فاللوج اللي فوق هو اللي فاضل.
                _logger.LogWarning(
                    "Response already started, could not write the error body for {Method} {Path}",
                    context.Request.Method,
                    context.Request.Path);
                return;
            }

            var errors = new List<string> { error };

            // في التطوير بس بنضيف تفاصيل الاستثناء، عشان يبقى سهل يتابع المشكلة.
            if (_environment.IsDevelopment())
            {
                errors.Add(exception.ToString());
            }

            var body = ApiResponse<object>.Failure(errors, message);

            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json; charset=utf-8";

            await context.Response.WriteAsync(JsonSerializer.Serialize(body, JsonOptions));
        }

        private static (int StatusCode, string Message, string Error) MapException(Exception exception) =>
            exception switch
            {
                // ArgumentNullException و ArgumentOutOfRangeException وارثين من ArgumentException.
                ArgumentException => (
                    StatusCodes.Status400BadRequest,
                    "بيانات الطلب غير صحيحة",
                    exception.Message),

                ValidationException => (
                    StatusCodes.Status400BadRequest,
                    "بيانات الطلب غير صحيحة",
                    exception.Message),

                UnauthorizedAccessException => (
                    StatusCodes.Status401Unauthorized,
                    "غير مصرح لك بالوصول",
                    "غير مصرح لك بالوصول"),

                KeyNotFoundException => (
                    StatusCodes.Status404NotFound,
                    "العنصر المطلوب غير موجود",
                    "العنصر المطلوب غير موجود"),

                _ => (
                    StatusCodes.Status500InternalServerError,
                    "حدث خطأ أثناء معالجة الطلب",
                    "حدث خطأ غير متوقع في الخادم")
            };
    }
}
