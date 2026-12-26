
#nullable enable

namespace LabelStudio
{
    /// <summary>
    /// Explore only. AN is the Annotators own column order; absent or empty inherits order.
    /// </summary>
    public sealed partial class PatchedLseProjectUpdateRequestDmColumnDefaultsLabelingOrderByRole
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("AN")]
        public global::System.Collections.Generic.IList<string>? An { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchedLseProjectUpdateRequestDmColumnDefaultsLabelingOrderByRole" /> class.
        /// </summary>
        /// <param name="an"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PatchedLseProjectUpdateRequestDmColumnDefaultsLabelingOrderByRole(
            global::System.Collections.Generic.IList<string>? an)
        {
            this.An = an;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchedLseProjectUpdateRequestDmColumnDefaultsLabelingOrderByRole" /> class.
        /// </summary>
        public PatchedLseProjectUpdateRequestDmColumnDefaultsLabelingOrderByRole()
        {
        }

    }
}