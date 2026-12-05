
#nullable enable

namespace LabelStudio
{
    /// <summary>
    /// Serializer for updating AWS Lambda custom metric function.
    /// </summary>
    public sealed partial class AWSCustomFunctionUpdateRequest
    {
        /// <summary>
        /// The Python code for the custom metric function.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Code { get; set; }

        /// <summary>
        /// Ignored. The Lambda region is the server-configured custom-metric region.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("region")]
        public string? Region { get; set; }

        /// <summary>
        /// Ignored. The Lambda execution role is the server-configured custom-metric role.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        public string? Role { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AWSCustomFunctionUpdateRequest" /> class.
        /// </summary>
        /// <param name="code">
        /// The Python code for the custom metric function.
        /// </param>
        /// <param name="region">
        /// Ignored. The Lambda region is the server-configured custom-metric region.
        /// </param>
        /// <param name="role">
        /// Ignored. The Lambda execution role is the server-configured custom-metric role.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AWSCustomFunctionUpdateRequest(
            string code,
            string? region,
            string? role)
        {
            this.Code = code ?? throw new global::System.ArgumentNullException(nameof(code));
            this.Region = region;
            this.Role = role;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AWSCustomFunctionUpdateRequest" /> class.
        /// </summary>
        public AWSCustomFunctionUpdateRequest()
        {
        }

    }
}