
#nullable enable

namespace LabelStudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DeprecationDiagnosticSummary
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("current_era")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int CurrentEra { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("era1_blueprints")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Era1Blueprints { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("era1_interfaces")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Era1Interfaces { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("era1_projects")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Era1Projects { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("era2_blueprints")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Era2Blueprints { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("era2_interfaces")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Era2Interfaces { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("era2_projects")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Era2Projects { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("recommended_min_onprem_releases")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int RecommendedMinOnpremReleases { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("shim_counts")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, int> ShimCounts { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total_era1_resources")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int TotalEra1Resources { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DeprecationDiagnosticSummary" /> class.
        /// </summary>
        /// <param name="currentEra"></param>
        /// <param name="era1Blueprints"></param>
        /// <param name="era1Interfaces"></param>
        /// <param name="era1Projects"></param>
        /// <param name="era2Blueprints"></param>
        /// <param name="era2Interfaces"></param>
        /// <param name="era2Projects"></param>
        /// <param name="recommendedMinOnpremReleases"></param>
        /// <param name="shimCounts"></param>
        /// <param name="totalEra1Resources"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DeprecationDiagnosticSummary(
            int currentEra,
            int era1Blueprints,
            int era1Interfaces,
            int era1Projects,
            int era2Blueprints,
            int era2Interfaces,
            int era2Projects,
            int recommendedMinOnpremReleases,
            global::System.Collections.Generic.Dictionary<string, int> shimCounts,
            int totalEra1Resources)
        {
            this.CurrentEra = currentEra;
            this.Era1Blueprints = era1Blueprints;
            this.Era1Interfaces = era1Interfaces;
            this.Era1Projects = era1Projects;
            this.Era2Blueprints = era2Blueprints;
            this.Era2Interfaces = era2Interfaces;
            this.Era2Projects = era2Projects;
            this.RecommendedMinOnpremReleases = recommendedMinOnpremReleases;
            this.ShimCounts = shimCounts ?? throw new global::System.ArgumentNullException(nameof(shimCounts));
            this.TotalEra1Resources = totalEra1Resources;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeprecationDiagnosticSummary" /> class.
        /// </summary>
        public DeprecationDiagnosticSummary()
        {
        }

    }
}