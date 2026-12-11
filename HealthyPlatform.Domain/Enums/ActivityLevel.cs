namespace HealthyPlatform.Domain.Enums
{
    /// <summary>
    /// مستوى النشاط: 1 = Sedentary، 2 = LightlyActive، 3 = ModeratelyActive، 4 = VeryActive، 5 = ExtraActive.
    /// </summary>
    public enum ActivityLevel
    {
        /// <summary>1 = Sedentary (قليل الحركة)</summary>
        Sedentary = 1,

        /// <summary>2 = LightlyActive (نشاط خفيف)</summary>
        LightlyActive = 2,

        /// <summary>3 = ModeratelyActive (نشاط متوسط)</summary>
        ModeratelyActive = 3,

        /// <summary>4 = VeryActive (نشاط عالي)</summary>
        VeryActive = 4,

        /// <summary>5 = ExtraActive (رياضي)</summary>
        ExtraActive = 5
    }
}
