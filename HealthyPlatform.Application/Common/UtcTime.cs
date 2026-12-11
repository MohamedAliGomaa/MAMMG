namespace HealthyPlatform.Application.Common
{
    // توحيد الأوقات: بنخزن UTC دايماً، ولو الوقت جاي من الفرونت من غير توقيت بنعتبره UTC
    public static class UtcTime
    {
        public static DateTime ToUtc(DateTime value)
        {
            return value.Kind switch
            {
                DateTimeKind.Utc => value,
                DateTimeKind.Local => value.ToUniversalTime(),
                _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
            };
        }
    }
}
