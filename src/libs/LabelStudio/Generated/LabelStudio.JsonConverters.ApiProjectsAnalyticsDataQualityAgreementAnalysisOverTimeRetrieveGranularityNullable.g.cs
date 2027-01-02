#nullable enable

namespace LabelStudio.JsonConverters
{
    /// <inheritdoc />
    public sealed class ApiProjectsAnalyticsDataQualityAgreementAnalysisOverTimeRetrieveGranularityNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::LabelStudio.ApiProjectsAnalyticsDataQualityAgreementAnalysisOverTimeRetrieveGranularity?>
    {
        /// <inheritdoc />
        public override global::LabelStudio.ApiProjectsAnalyticsDataQualityAgreementAnalysisOverTimeRetrieveGranularity? Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case global::System.Text.Json.JsonTokenType.String:
                {
                    var stringValue = reader.GetString();
                    if (stringValue != null)
                    {
                        return global::LabelStudio.ApiProjectsAnalyticsDataQualityAgreementAnalysisOverTimeRetrieveGranularityExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::LabelStudio.ApiProjectsAnalyticsDataQualityAgreementAnalysisOverTimeRetrieveGranularity)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::LabelStudio.ApiProjectsAnalyticsDataQualityAgreementAnalysisOverTimeRetrieveGranularity?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::LabelStudio.ApiProjectsAnalyticsDataQualityAgreementAnalysisOverTimeRetrieveGranularity? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::LabelStudio.ApiProjectsAnalyticsDataQualityAgreementAnalysisOverTimeRetrieveGranularityExtensions.ToValueString(value.Value));
            }
        }
    }
}
