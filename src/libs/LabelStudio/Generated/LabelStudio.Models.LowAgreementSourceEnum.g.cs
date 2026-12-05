
#nullable enable

namespace LabelStudio
{
    /// <summary>
    /// * `overall` - Overall agreement<br/>
    /// * `any_dimension` - Any dimension<br/>
    /// * `specific_dimensions` - Specific dimensions
    /// </summary>
    public enum LowAgreementSourceEnum
    {
        /// <summary>
        ///
        /// </summary>
        AnyDimension,
        /// <summary>
        ///
        /// </summary>
        Overall,
        /// <summary>
        ///
        /// </summary>
        SpecificDimensions,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class LowAgreementSourceEnumExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this LowAgreementSourceEnum value)
        {
            return value switch
            {
                LowAgreementSourceEnum.AnyDimension => "any_dimension",
                LowAgreementSourceEnum.Overall => "overall",
                LowAgreementSourceEnum.SpecificDimensions => "specific_dimensions",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static LowAgreementSourceEnum? ToEnum(string value)
        {
            return value switch
            {
                "any_dimension" => LowAgreementSourceEnum.AnyDimension,
                "overall" => LowAgreementSourceEnum.Overall,
                "specific_dimensions" => LowAgreementSourceEnum.SpecificDimensions,
                _ => null,
            };
        }
    }
}