
#nullable enable

namespace LabelStudio
{
    /// <summary>
    /// * `hourly` - hourly<br/>
    /// * `daily` - daily<br/>
    /// * `weekly` - weekly<br/>
    /// * `monthly` - monthly<br/>
    /// * `yearly` - yearly
    /// </summary>
    public enum GranularityEnum
    {
        /// <summary>
        ///
        /// </summary>
        Daily,
        /// <summary>
        ///
        /// </summary>
        Hourly,
        /// <summary>
        ///
        /// </summary>
        Monthly,
        /// <summary>
        ///
        /// </summary>
        Weekly,
        /// <summary>
        ///
        /// </summary>
        Yearly,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GranularityEnumExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GranularityEnum value)
        {
            return value switch
            {
                GranularityEnum.Daily => "daily",
                GranularityEnum.Hourly => "hourly",
                GranularityEnum.Monthly => "monthly",
                GranularityEnum.Weekly => "weekly",
                GranularityEnum.Yearly => "yearly",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GranularityEnum? ToEnum(string value)
        {
            return value switch
            {
                "daily" => GranularityEnum.Daily,
                "hourly" => GranularityEnum.Hourly,
                "monthly" => GranularityEnum.Monthly,
                "weekly" => GranularityEnum.Weekly,
                "yearly" => GranularityEnum.Yearly,
                _ => null,
            };
        }
    }
}