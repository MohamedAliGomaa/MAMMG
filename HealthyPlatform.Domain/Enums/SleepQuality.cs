namespace HealthyPlatform.Domain.Enums
{
    /// <summary>
    /// جودة النوم. الأرقام دي هي اللي بتتبعت في الطلب وبتترجع في الرد وبتتخزن في الداتابيز:
    /// 1 = Poor، 2 = Average، 3 = Good، 4 = Excellent.
    /// </summary>
    public enum SleepQuality
    {
        /// <summary>1 = Poor (سيئ)</summary>
        Poor = 1,

        /// <summary>2 = Average (متوسط)</summary>
        Average = 2,

        /// <summary>3 = Good (جيد)</summary>
        Good = 3,

        /// <summary>4 = Excellent (ممتاز)</summary>
        Excellent = 4,
    }
}
