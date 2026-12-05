
#nullable enable

namespace LabelStudio
{
    /// <summary>
    /// Quick View (reserved).
    /// </summary>
    public sealed partial class PatchedLseProjectUpdateRequestDmColumnDefaultsLabeling
    {
        /// <summary>
        /// Column id order for this surface (Managers+ and Reviewers on explore).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("order")]
        public global::System.Collections.Generic.IList<string>? Order { get; set; }

        /// <summary>
        /// Explore only. AN is the Annotators own column order; absent or empty inherits order.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("order_by_role")]
        public global::LabelStudio.PatchedLseProjectUpdateRequestDmColumnDefaultsLabelingOrderByRole? OrderByRole { get; set; }

        /// <summary>
        /// Public organization role to visible column ids.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("visible")]
        public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<string>>? Visible { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchedLseProjectUpdateRequestDmColumnDefaultsLabeling" /> class.
        /// </summary>
        /// <param name="order">
        /// Column id order for this surface (Managers+ and Reviewers on explore).
        /// </param>
        /// <param name="orderByRole">
        /// Explore only. AN is the Annotators own column order; absent or empty inherits order.
        /// </param>
        /// <param name="visible">
        /// Public organization role to visible column ids.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PatchedLseProjectUpdateRequestDmColumnDefaultsLabeling(
            global::System.Collections.Generic.IList<string>? order,
            global::LabelStudio.PatchedLseProjectUpdateRequestDmColumnDefaultsLabelingOrderByRole? orderByRole,
            global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<string>>? visible)
        {
            this.Order = order;
            this.OrderByRole = orderByRole;
            this.Visible = visible;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchedLseProjectUpdateRequestDmColumnDefaultsLabeling" /> class.
        /// </summary>
        public PatchedLseProjectUpdateRequestDmColumnDefaultsLabeling()
        {
        }

    }
}