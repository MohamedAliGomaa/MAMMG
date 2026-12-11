namespace HealthyPlatform.Application.Common
{
    // نتيجة تمرير الطلب لخدمة الذكاء الاصطناعي:
    // الحالة والبودي زي ما الخدمة رجعتهم بالظبط، من غير أي تغليف في ApiResponse
    public class AiProxyResult
    {
        public int StatusCode { get; set; }

        public string Body { get; set; } = string.Empty;

        public string ContentType { get; set; } = "application/json";
    }
}
