namespace HealthyPlatform.Infrastructure.Settings
{
    // إعدادات خدمة الذكاء الاصطناعي (بتتقرأ من appsettings أو من Azure App Settings)
    public class AiServiceSettings
    {
        // عنوان الخدمة الأساسي من غير / في الآخر، مثال: https://xxx.azurecontainerapps.io
        public string BaseUrl { get; set; } = string.Empty;

        // مفتاح الـ X-API-Key، مينفعش يتسجل في الريبو ولا في اللوج
        public string ApiKey { get; set; } = string.Empty;

        // نداءات الـ LLM والصور بطيئة، فالمهلة أطول من الافتراضي (100 ثانية)
        public int TimeoutSeconds { get; set; } = 180;
    }
}
