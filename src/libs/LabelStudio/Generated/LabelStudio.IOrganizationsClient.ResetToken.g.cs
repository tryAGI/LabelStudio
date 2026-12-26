#nullable enable

namespace LabelStudio
{
    public partial interface IOrganizationsClient
    {
        /// <summary>
        /// ✨ Reset service account token<br/>
        /// &lt;Card href="https://humansignal.com/goenterprise"&gt;<br/>
        ///         &lt;img style="pointer-events: none; margin-left: 0px; margin-right: 0px;" src="https://docs.humansignal.com/images/badge.svg" alt="Label Studio Enterprise badge"/&gt;<br/>
        ///         &lt;p style="margin-top: 10px; font-size: 14px;"&gt;<br/>
        ///             This endpoint is not available in Label Studio Community Edition. [Learn more about Label Studio Enterprise](https://humansignal.com/goenterprise)<br/>
        ///         &lt;/p&gt;<br/>
        ///     &lt;/Card&gt;<br/>
        /// Revoke every token of a service account and issue a new one. Requires the Owner or Administrator role. A service account cannot reset service account tokens, its own included: to rotate its own token, a service account uses `/api/token/rotate/`. An access token issued before the reset can keep working until it expires, a few minutes at most.<br/>
        /// The response carries two credentials. `token` is the long-lived personal access token: it is returned only in this response, so store it securely. `access_token` is a short-lived token to send as `Authorization: Bearer &lt;access_token&gt;`. When it expires, get a new one by posting the personal access token as `refresh` to `/api/token/refresh/`.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userPk"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LabelStudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LabelStudio.ServiceAccountTokenReset> ResetTokenAsync(
            int id,
            int userPk,
            global::LabelStudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// ✨ Reset service account token<br/>
        /// &lt;Card href="https://humansignal.com/goenterprise"&gt;<br/>
        ///         &lt;img style="pointer-events: none; margin-left: 0px; margin-right: 0px;" src="https://docs.humansignal.com/images/badge.svg" alt="Label Studio Enterprise badge"/&gt;<br/>
        ///         &lt;p style="margin-top: 10px; font-size: 14px;"&gt;<br/>
        ///             This endpoint is not available in Label Studio Community Edition. [Learn more about Label Studio Enterprise](https://humansignal.com/goenterprise)<br/>
        ///         &lt;/p&gt;<br/>
        ///     &lt;/Card&gt;<br/>
        /// Revoke every token of a service account and issue a new one. Requires the Owner or Administrator role. A service account cannot reset service account tokens, its own included: to rotate its own token, a service account uses `/api/token/rotate/`. An access token issued before the reset can keep working until it expires, a few minutes at most.<br/>
        /// The response carries two credentials. `token` is the long-lived personal access token: it is returned only in this response, so store it securely. `access_token` is a short-lived token to send as `Authorization: Bearer &lt;access_token&gt;`. When it expires, get a new one by posting the personal access token as `refresh` to `/api/token/refresh/`.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userPk"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LabelStudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LabelStudio.AutoSDKHttpResponse<global::LabelStudio.ServiceAccountTokenReset>> ResetTokenAsResponseAsync(
            int id,
            int userPk,
            global::LabelStudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}