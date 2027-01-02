
#nullable enable

namespace LabelStudio
{
    /// <summary>
    /// A newly created service account and its tokens.
    /// </summary>
    public sealed partial class ServiceAccountCreated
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
        /// Generated placeholder address; it does not receive email
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Email { get; set; }

        /// <summary>
        /// When the personal access token expires (ISO 8601)<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_at")]
        public global::System.DateTime ExpiresAt { get; set; } = default!;

        /// <summary>
        /// User ID of the service account
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Organization role<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        public string Role { get; set; } = default!;

        /// <summary>
        /// Long-lived personal access token. Returned only in this response<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("token")]
        public string Token { get; set; } = default!;

        /// <summary>
        /// Always `service`<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_type")]
        public string UserType { get; set; } = default!;

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceAccountCreated" /> class.
        /// </summary>
        /// <param name="email">
        /// Generated placeholder address; it does not receive email
        /// </param>
        /// <param name="id">
        /// User ID of the service account
        /// </param>
        /// <param name="name"></param>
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
        /// <param name="role">
        /// Organization role<br/>
        /// Included only in responses
        /// </param>
        /// <param name="token">
        /// Long-lived personal access token. Returned only in this response<br/>
        /// Included only in responses
        /// </param>
        /// <param name="userType">
        /// Always `service`<br/>
        /// Included only in responses
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ServiceAccountCreated(
            string email,
            int id,
            string name,
            string accessToken = default!,
            global::System.DateTime accessTokenExpiresAt = default!,
            global::System.DateTime expiresAt = default!,
            string role = default!,
            string token = default!,
            string userType = default!)
        {
            this.AccessToken = accessToken;
            this.AccessTokenExpiresAt = accessTokenExpiresAt;
            this.Email = email ?? throw new global::System.ArgumentNullException(nameof(email));
            this.ExpiresAt = expiresAt;
            this.Id = id;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Role = role;
            this.Token = token;
            this.UserType = userType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceAccountCreated" /> class.
        /// </summary>
        public ServiceAccountCreated()
        {
        }

    }
}