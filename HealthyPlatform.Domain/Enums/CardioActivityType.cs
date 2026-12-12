namespace HealthyPlatform.Domain.Enums
{
    /// <summary>
    /// نوع نشاط الكارديو: 1 = Indoor، 2 = Outdoor، 3 = Bodyweight.
    /// </summary>
    public enum CardioActivityType
    {
        /// <summary>1 = Indoor (جيم أو مشاية داخل البيت)</summary>
        Indoor = 1,

        /// <summary>2 = Outdoor (جري أو مشي بره)</summary>
        Outdoor = 2,

        /// <summary>3 = Bodyweight (تمارين وزن الجسم)</summary>
        Bodyweight = 3
    }
}
