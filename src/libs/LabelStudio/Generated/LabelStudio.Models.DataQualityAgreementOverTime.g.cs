
#nullable enable

namespace LabelStudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DataQualityAgreementOverTime
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agreement_threshold")]
        public double? AgreementThreshold { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("buckets")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::System.DateTime> Buckets { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dimensions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::LabelStudio.DataQualityAgreementOverTimeDimension> Dimensions { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime End { get; set; }

        /// <summary>
        /// * `hourly` - hourly<br/>
        /// * `daily` - daily<br/>
        /// * `weekly` - weekly<br/>
        /// * `monthly` - monthly<br/>
        /// * `yearly` - yearly
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("granularity")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LabelStudio.JsonConverters.GranularityEnumJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LabelStudio.GranularityEnum Granularity { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("overall")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LabelStudio.DataQualityAgreementOverTimeSeries Overall { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime Start { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("task_counts")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<int> TaskCounts { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DataQualityAgreementOverTime" /> class.
        /// </summary>
        /// <param name="buckets"></param>
        /// <param name="dimensions"></param>
        /// <param name="end"></param>
        /// <param name="granularity">
        /// * `hourly` - hourly<br/>
        /// * `daily` - daily<br/>
        /// * `weekly` - weekly<br/>
        /// * `monthly` - monthly<br/>
        /// * `yearly` - yearly
        /// </param>
        /// <param name="overall"></param>
        /// <param name="start"></param>
        /// <param name="taskCounts"></param>
        /// <param name="agreementThreshold"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DataQualityAgreementOverTime(
            global::System.Collections.Generic.IList<global::System.DateTime> buckets,
            global::System.Collections.Generic.IList<global::LabelStudio.DataQualityAgreementOverTimeDimension> dimensions,
            global::System.DateTime end,
            global::LabelStudio.GranularityEnum granularity,
            global::LabelStudio.DataQualityAgreementOverTimeSeries overall,
            global::System.DateTime start,
            global::System.Collections.Generic.IList<int> taskCounts,
            double? agreementThreshold)
        {
            this.AgreementThreshold = agreementThreshold;
            this.Buckets = buckets ?? throw new global::System.ArgumentNullException(nameof(buckets));
            this.Dimensions = dimensions ?? throw new global::System.ArgumentNullException(nameof(dimensions));
            this.End = end;
            this.Granularity = granularity;
            this.Overall = overall ?? throw new global::System.ArgumentNullException(nameof(overall));
            this.Start = start;
            this.TaskCounts = taskCounts ?? throw new global::System.ArgumentNullException(nameof(taskCounts));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataQualityAgreementOverTime" /> class.
        /// </summary>
        public DataQualityAgreementOverTime()
        {
        }

    }
}