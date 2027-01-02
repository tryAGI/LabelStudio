
#nullable enable

namespace LabelStudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateServiceAccountRequest
    {
        /// <summary>
        /// Display name for the service account
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Project IDs to grant access to
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_ids")]
        public global::System.Collections.Generic.IList<int>? ProjectIds { get; set; }

        /// <summary>
        /// Organization role<br/>
        /// * `AD` - Administrator<br/>
        /// * `MA` - Manager<br/>
        /// * `RE` - Reviewer<br/>
        /// * `AN` - Annotator
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LabelStudio.JsonConverters.ServiceAccountRoleEnumJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LabelStudio.ServiceAccountRoleEnum Role { get; set; }

        /// <summary>
        /// Workspace IDs to grant access to
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_ids")]
        public global::System.Collections.Generic.IList<int>? WorkspaceIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateServiceAccountRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// Display name for the service account
        /// </param>
        /// <param name="role">
        /// Organization role<br/>
        /// * `AD` - Administrator<br/>
        /// * `MA` - Manager<br/>
        /// * `RE` - Reviewer<br/>
        /// * `AN` - Annotator
        /// </param>
        /// <param name="projectIds">
        /// Project IDs to grant access to
        /// </param>
        /// <param name="workspaceIds">
        /// Workspace IDs to grant access to
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateServiceAccountRequest(
            string name,
            global::LabelStudio.ServiceAccountRoleEnum role,
            global::System.Collections.Generic.IList<int>? projectIds,
            global::System.Collections.Generic.IList<int>? workspaceIds)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.ProjectIds = projectIds;
            this.Role = role;
            this.WorkspaceIds = workspaceIds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateServiceAccountRequest" /> class.
        /// </summary>
        public CreateServiceAccountRequest()
        {
        }

    }
}