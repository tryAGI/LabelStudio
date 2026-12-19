
#nullable enable

namespace LabelStudio
{
    /// <summary>
    /// * `AD` - Administrator<br/>
    /// * `MA` - Manager<br/>
    /// * `RE` - Reviewer<br/>
    /// * `AN` - Annotator
    /// </summary>
    public enum ServiceAccountRoleEnum
    {
        /// <summary>
        ///
        /// </summary>
        Ad,
        /// <summary>
        ///
        /// </summary>
        An,
        /// <summary>
        ///
        /// </summary>
        Ma,
        /// <summary>
        ///
        /// </summary>
        Re,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ServiceAccountRoleEnumExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ServiceAccountRoleEnum value)
        {
            return value switch
            {
                ServiceAccountRoleEnum.Ad => "AD",
                ServiceAccountRoleEnum.An => "AN",
                ServiceAccountRoleEnum.Ma => "MA",
                ServiceAccountRoleEnum.Re => "RE",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ServiceAccountRoleEnum? ToEnum(string value)
        {
            return value switch
            {
                "AD" => ServiceAccountRoleEnum.Ad,
                "AN" => ServiceAccountRoleEnum.An,
                "MA" => ServiceAccountRoleEnum.Ma,
                "RE" => ServiceAccountRoleEnum.Re,
                _ => null,
            };
        }
    }
}