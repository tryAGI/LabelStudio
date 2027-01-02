
#nullable enable

namespace LabelStudio
{
    /// <summary>
    ///
    /// </summary>
    public enum ApiProjectsAnalyticsDataQualityAgreementAnalysisOverTimeRetrieveGranularity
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
    public static class ApiProjectsAnalyticsDataQualityAgreementAnalysisOverTimeRetrieveGranularityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ApiProjectsAnalyticsDataQualityAgreementAnalysisOverTimeRetrieveGranularity value)
        {
            return value switch
            {
                ApiProjectsAnalyticsDataQualityAgreementAnalysisOverTimeRetrieveGranularity.Daily => "daily",
                ApiProjectsAnalyticsDataQualityAgreementAnalysisOverTimeRetrieveGranularity.Hourly => "hourly",
                ApiProjectsAnalyticsDataQualityAgreementAnalysisOverTimeRetrieveGranularity.Monthly => "monthly",
                ApiProjectsAnalyticsDataQualityAgreementAnalysisOverTimeRetrieveGranularity.Weekly => "weekly",
                ApiProjectsAnalyticsDataQualityAgreementAnalysisOverTimeRetrieveGranularity.Yearly => "yearly",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ApiProjectsAnalyticsDataQualityAgreementAnalysisOverTimeRetrieveGranularity? ToEnum(string value)
        {
            return value switch
            {
                "daily" => ApiProjectsAnalyticsDataQualityAgreementAnalysisOverTimeRetrieveGranularity.Daily,
                "hourly" => ApiProjectsAnalyticsDataQualityAgreementAnalysisOverTimeRetrieveGranularity.Hourly,
                "monthly" => ApiProjectsAnalyticsDataQualityAgreementAnalysisOverTimeRetrieveGranularity.Monthly,
                "weekly" => ApiProjectsAnalyticsDataQualityAgreementAnalysisOverTimeRetrieveGranularity.Weekly,
                "yearly" => ApiProjectsAnalyticsDataQualityAgreementAnalysisOverTimeRetrieveGranularity.Yearly,
                _ => null,
            };
        }
    }
}