using System.Diagnostics;
using System.Text.Json;
using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.Interfaces;
using HealthyPlatform.Infrastructure.Settings;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HealthyPlatform.Infrastructure.Services.Ai
{
    // البروكسي: بيبعت الطلب لخدمة الذكاء الاصطناعي ومعه X-API-Key من الإعدادات
    // ومش بيسجل لا البودي ولا الهيدرز ولا المفتاح
    public class AiService : IAiService
    {
        private readonly HttpClient _httpClient;
        private readonly AiServiceSettings _settings;
        private readonly ILogger<AiService> _logger;

        public AiService(HttpClient httpClient, IOptions<AiServiceSettings> settings, ILogger<AiService> logger)
        {
            _httpClient = httpClient;
            _settings = settings.Value;
            _logger = logger;
        }

        public async Task<AiProxyResult> ForwardAsync(
            HttpMethod method,
            string path,
            string? queryString,
            Stream? body,
            string? contentType,
            long? contentLength,
            string? userId,
            CancellationToken cancellationToken = default)
        {
            // الإعدادات ناقصة؟ التطبيق بيفضل شغال عادي، والطلب هو اللي بيفشل برسالة واضحة
            if (string.IsNullOrWhiteSpace(_settings.BaseUrl) || _httpClient.BaseAddress == null)
                return Error(503, "ai_service_not_configured", "AiService:BaseUrl مش متسجل في إعدادات السيرفر.");

            if (string.IsNullOrWhiteSpace(_settings.ApiKey))
                return Error(503, "ai_service_not_configured", "AiService:ApiKey مش متسجل في إعدادات السيرفر.");

            var requestUri = path.TrimStart('/') + (queryString ?? string.Empty);
            using var request = new HttpRequestMessage(method, requestUri);

            // المفتاح بيتحط هنا على السيرفر، وعمره ما بييجي من الفرونت
            request.Headers.TryAddWithoutValidation("X-API-Key", _settings.ApiKey);

            // X-User-Id بيتاخد من الـ JWT بس، ولو فاضي الهيدر بيتبعت من غير ما يتحط خالص
            if (!string.IsNullOrWhiteSpace(userId))
                request.Headers.TryAddWithoutValidation("X-User-Id", userId);

            if (body != null && method != HttpMethod.Get && method != HttpMethod.Head)
            {
                // البودي بيتمرر بايتس زي ما هو، والـ Content-Type (بما فيه boundary الـ multipart) بيتنقل زي ما هو
                // عشان كده مفيش [FromForm] ولا MultipartFormDataContent في أي مكان: أي إعادة بناء للفورم بتغيّر البايتس
                var content = new StreamContent(body);
                if (!string.IsNullOrWhiteSpace(contentType))
                    content.Headers.TryAddWithoutValidation("Content-Type", contentType);
                if (contentLength.HasValue && contentLength.Value > 0)
                    content.Headers.ContentLength = contentLength.Value;

                request.Content = content;
            }

            var stopwatch = Stopwatch.StartNew();

            try
            {
                using var response = await _httpClient.SendAsync(
                    request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);

                var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
                var responseContentType = response.Content.Headers.ContentType?.ToString();

                // بنسجل المسار والحالة والوقت بس
                _logger.LogInformation(
                    "AI proxy {Method} {Path} -> {StatusCode} in {ElapsedMs} ms",
                    method.Method, path, (int)response.StatusCode, stopwatch.ElapsedMilliseconds);

                return new AiProxyResult
                {
                    StatusCode = (int)response.StatusCode,
                    Body = responseBody,
                    ContentType = string.IsNullOrWhiteSpace(responseContentType) ? "application/json" : responseContentType
                };
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                // مهلة الـ HttpClient خلصت والخدمة لسه بترد
                _logger.LogWarning(
                    "AI proxy timed out after {ElapsedMs} ms: {Method} {Path}",
                    stopwatch.ElapsedMilliseconds, method.Method, path);

                return Error(504, "ai_service_timeout", "خدمة الذكاء الاصطناعي اتأخرت في الرد، جرب تاني.");
            }
            catch (Exception ex) when (IsRequestBodyTooLarge(ex))
            {
                // HttpClient can wrap the Kestrel error while copying the incoming stream.
                _logger.LogInformation("AI proxy request body too large: {Method} {Path}", method.Method, path);

                return Error(StatusCodes.Status413PayloadTooLarge, "request_body_too_large",
                    "حجم الطلب أكبر من الحد المسموح به.");
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "AI proxy request failed: {Method} {Path}", method.Method, path);

                return Error(502, "ai_service_unreachable", "مش قادرين نوصل لخدمة الذكاء الاصطناعي دلوقتي.");
            }
        }

        private static bool IsRequestBodyTooLarge(Exception exception)
        {
            for (Exception? current = exception; current != null; current = current.InnerException)
            {
                if (current is BadHttpRequestException { StatusCode: StatusCodes.Status413PayloadTooLarge })
                    return true;
            }

            return false;
        }

        private static AiProxyResult Error(int statusCode, string code, string message)
        {
            return new AiProxyResult
            {
                StatusCode = statusCode,
                ContentType = "application/json",
                Body = JsonSerializer.Serialize(new { error = code, message })
            };
        }
    }
}
