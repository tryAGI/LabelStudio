
#nullable enable

namespace LabelStudio
{
    /// <summary>
    /// The new tokens of a service account.
    /// </summary>
    public sealed partial class ServiceAccountTokenReset
    {
        /// <summary>
        /// Short-lived access token to send as `Authorization: Bearer &lt;access_token&gt;`<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("access_token")]
        public string AccessToken { get; set; } = default!;

        /// <summary>
        /// When the access token expires (ISO 8601)<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("access_token_expires_at")]
        public global::System.DateTime AccessTokenExpiresAt { get; set; } = default!;

        /// <summary>
        /// When the personal access token expires (ISO 8601)<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_at")]
        public global::System.DateTime ExpiresAt { get; set; } = default!;

        /// <summary>
        /// Long-lived personal access token. Returned only in this response<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("token")]
        public string Token { get; set; } = default!;

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceAccountTokenReset" /> class.
        /// </summary>
        /// <param name="accessToken">
        /// Short-lived access token to send as `Authorization: Bearer &lt;access_token&gt;`<br/>
        /// Included only in responses
        /// </param>
        /// <param name="accessTokenExpiresAt">
        /// When the access token expires (ISO 8601)<br/>
        /// Included only in responses
        /// </param>
        /// <param name="expiresAt">
        /// When the personal access token expires (ISO 8601)<br/>
        /// Included only in responses
        /// </param>
        /// <param name="token">
        /// Long-lived personal access token. Returned only in this response<br/>
        /// Included only in responses
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ServiceAccountTokenReset(
            string accessToken = default!,
            global::System.DateTime accessTokenExpiresAt = default!,
            global::System.DateTime expiresAt = default!,
            string token = default!)
        {
            this.AccessToken = accessToken;
            this.AccessTokenExpiresAt = accessTokenExpiresAt;
            this.ExpiresAt = expiresAt;
            this.Token = token;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceAccountTokenReset" /> class.
        /// </summary>
        public ServiceAccountTokenReset()
        {
        }

    }
}