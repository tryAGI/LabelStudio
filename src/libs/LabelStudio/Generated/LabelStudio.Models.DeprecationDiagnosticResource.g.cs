
#nullable enable

namespace LabelStudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DeprecationDiagnosticResource
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("legacy_aliases")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> LegacyAliases { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("organization_id")]
        public int? OrganizationId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("runtime_contract_era")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int RuntimeContractEra { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("style_hazards")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> StyleHazards { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Title { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unstamped")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Unstamped { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DeprecationDiagnosticResource" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="legacyAliases"></param>
        /// <param name="runtimeContractEra"></param>
        /// <param name="styleHazards"></param>
        /// <param name="title"></param>
        /// <param name="unstamped"></param>
        /// <param name="organizationId"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DeprecationDiagnosticResource(
            int id,
            global::System.Collections.Generic.IList<string> legacyAliases,
            int runtimeContractEra,
            global::System.Collections.Generic.IList<string> styleHazards,
            string title,
            bool unstamped,
            int? organizationId)
        {
            this.Id = id;
            this.LegacyAliases = legacyAliases ?? throw new global::System.ArgumentNullException(nameof(legacyAliases));
            this.OrganizationId = organizationId;
            this.RuntimeContractEra = runtimeContractEra;
            this.StyleHazards = styleHazards ?? throw new global::System.ArgumentNullException(nameof(styleHazards));
            this.Title = title ?? throw new global::System.ArgumentNullException(nameof(title));
            this.Unstamped = unstamped;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeprecationDiagnosticResource" /> class.
        /// </summary>
        public DeprecationDiagnosticResource()
        {
        }

    }
}