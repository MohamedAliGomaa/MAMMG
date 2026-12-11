using HealthyPlatform.Application.Common;

namespace HealthyPlatform.Application.Interfaces
{
    // العقد: بروكسي خدمة الذكاء الاصطناعي
    // بياخد الطلب زي ما جاله من الفرونت (بودي + content type) ويرجّع رد الخدمة زي ما هو
    public interface IAiService
    {
        Task<AiProxyResult> ForwardAsync(
            HttpMethod method,
            string path,
            string? queryString,
            Stream? body,
            string? contentType,
            long? contentLength,
            string? userId,
            CancellationToken cancellationToken = default);
    }
}
