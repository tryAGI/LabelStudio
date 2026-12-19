
#nullable enable

namespace LabelStudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DataQualityAgreementOverTimeDimension
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("average")]
        public double? Average { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("control_tag")]
        public string? ControlTag { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("from_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string FromName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("trend_delta")]
        public double? TrendDelta { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("values")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<double?> Values { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DataQualityAgreementOverTimeDimension" /> class.
        /// </summary>
        /// <param name="fromName"></param>
        /// <param name="name"></param>
        /// <param name="values"></param>
        /// <param name="average"></param>
        /// <param name="controlTag"></param>
        /// <param name="trendDelta"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DataQualityAgreementOverTimeDimension(
            string fromName,
            string name,
            global::System.Collections.Generic.IList<double?> values,
            double? average,
            string? controlTag,
            double? trendDelta)
        {
            this.Average = average;
            this.ControlTag = controlTag;
            this.FromName = fromName ?? throw new global::System.ArgumentNullException(nameof(fromName));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.TrendDelta = trendDelta;
            this.Values = values ?? throw new global::System.ArgumentNullException(nameof(values));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataQualityAgreementOverTimeDimension" /> class.
        /// </summary>
        public DataQualityAgreementOverTimeDimension()
        {
        }

    }
}