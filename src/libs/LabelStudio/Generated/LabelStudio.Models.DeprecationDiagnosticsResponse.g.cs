
#nullable enable

namespace LabelStudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DeprecationDiagnosticsResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("blueprints")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::LabelStudio.DeprecationDiagnosticResource> Blueprints { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("interfaces")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::LabelStudio.DeprecationDiagnosticResource> Interfaces { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("organization_id")]
        public int? OrganizationId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("projects")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::LabelStudio.DeprecationDiagnosticResource> Projects { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("summary")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LabelStudio.DeprecationDiagnosticSummary Summary { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DeprecationDiagnosticsResponse" /> class.
        /// </summary>
        /// <param name="blueprints"></param>
        /// <param name="interfaces"></param>
        /// <param name="projects"></param>
        /// <param name="summary"></param>
        /// <param name="organizationId"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DeprecationDiagnosticsResponse(
            global::System.Collections.Generic.IList<global::LabelStudio.DeprecationDiagnosticResource> blueprints,
            global::System.Collections.Generic.IList<global::LabelStudio.DeprecationDiagnosticResource> interfaces,
            global::System.Collections.Generic.IList<global::LabelStudio.DeprecationDiagnosticResource> projects,
            global::LabelStudio.DeprecationDiagnosticSummary summary,
            int? organizationId)
        {
            this.Blueprints = blueprints ?? throw new global::System.ArgumentNullException(nameof(blueprints));
            this.Interfaces = interfaces ?? throw new global::System.ArgumentNullException(nameof(interfaces));
            this.OrganizationId = organizationId;
            this.Projects = projects ?? throw new global::System.ArgumentNullException(nameof(projects));
            this.Summary = summary ?? throw new global::System.ArgumentNullException(nameof(summary));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeprecationDiagnosticsResponse" /> class.
        /// </summary>
        public DeprecationDiagnosticsResponse()
        {
        }

    }
}