#nullable enable

namespace LabelStudio
{
    public partial interface IOrganizationsClient
    {
        /// <summary>
        /// ✨ Create service account<br/>
        /// &lt;Card href="https://humansignal.com/goenterprise"&gt;<br/>
        ///         &lt;img style="pointer-events: none; margin-left: 0px; margin-right: 0px;" src="https://docs.humansignal.com/images/badge.svg" alt="Label Studio Enterprise badge"/&gt;<br/>
        ///         &lt;p style="margin-top: 10px; font-size: 14px;"&gt;<br/>
        ///             This endpoint is not available in Label Studio Community Edition. [Learn more about Label Studio Enterprise](https://humansignal.com/goenterprise)<br/>
        ///         &lt;/p&gt;<br/>
        ///     &lt;/Card&gt;<br/>
        /// Create a service account in an organization. A service account has API access only and cannot log in to the app. Requires the Owner or Administrator role, and the caller must be allowed to assign the requested role. A service account cannot create other service accounts.<br/>
        /// Service accounts with the Manager, Reviewer or Annotator role only reach the workspaces and projects they are members of: pass `workspace_ids` and `project_ids`, or add the account as a member later. IDs that do not exist in the organization are ignored.<br/>
        /// The number of service accounts is limited by the license (1 by default). In Label Studio Enterprise Cloud the limit applies to the organization; on-prem it applies to the whole deployment.<br/>
        /// The response carries two credentials. `token` is the long-lived personal access token: it is returned only in this response, so store it securely. `access_token` is a short-lived token to send as `Authorization: Bearer &lt;access_token&gt;`. When it expires, get a new one by posting the personal access token as `refresh` to `/api/token/refresh/`.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LabelStudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LabelStudio.ServiceAccountCreated> Create3Async(
            int id,

            global::LabelStudio.CreateServiceAccountRequest request,
            global::LabelStudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// ✨ Create service account<br/>
        /// &lt;Card href="https://humansignal.com/goenterprise"&gt;<br/>
        ///         &lt;img style="pointer-events: none; margin-left: 0px; margin-right: 0px;" src="https://docs.humansignal.com/images/badge.svg" alt="Label Studio Enterprise badge"/&gt;<br/>
        ///         &lt;p style="margin-top: 10px; font-size: 14px;"&gt;<br/>
        ///             This endpoint is not available in Label Studio Community Edition. [Learn more about Label Studio Enterprise](https://humansignal.com/goenterprise)<br/>
        ///         &lt;/p&gt;<br/>
        ///     &lt;/Card&gt;<br/>
        /// Create a service account in an organization. A service account has API access only and cannot log in to the app. Requires the Owner or Administrator role, and the caller must be allowed to assign the requested role. A service account cannot create other service accounts.<br/>
        /// Service accounts with the Manager, Reviewer or Annotator role only reach the workspaces and projects they are members of: pass `workspace_ids` and `project_ids`, or add the account as a member later. IDs that do not exist in the organization are ignored.<br/>
        /// The number of service accounts is limited by the license (1 by default). In Label Studio Enterprise Cloud the limit applies to the organization; on-prem it applies to the whole deployment.<br/>
        /// The response carries two credentials. `token` is the long-lived personal access token: it is returned only in this response, so store it securely. `access_token` is a short-lived token to send as `Authorization: Bearer &lt;access_token&gt;`. When it expires, get a new one by posting the personal access token as `refresh` to `/api/token/refresh/`.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LabelStudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LabelStudio.AutoSDKHttpResponse<global::LabelStudio.ServiceAccountCreated>> Create3AsResponseAsync(
            int id,

            global::LabelStudio.CreateServiceAccountRequest request,
            global::LabelStudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// ✨ Create service account<br/>
        /// &lt;Card href="https://humansignal.com/goenterprise"&gt;<br/>
        ///         &lt;img style="pointer-events: none; margin-left: 0px; margin-right: 0px;" src="https://docs.humansignal.com/images/badge.svg" alt="Label Studio Enterprise badge"/&gt;<br/>
        ///         &lt;p style="margin-top: 10px; font-size: 14px;"&gt;<br/>
        ///             This endpoint is not available in Label Studio Community Edition. [Learn more about Label Studio Enterprise](https://humansignal.com/goenterprise)<br/>
        ///         &lt;/p&gt;<br/>
        ///     &lt;/Card&gt;<br/>
        /// Create a service account in an organization. A service account has API access only and cannot log in to the app. Requires the Owner or Administrator role, and the caller must be allowed to assign the requested role. A service account cannot create other service accounts.<br/>
        /// Service accounts with the Manager, Reviewer or Annotator role only reach the workspaces and projects they are members of: pass `workspace_ids` and `project_ids`, or add the account as a member later. IDs that do not exist in the organization are ignored.<br/>
        /// The number of service accounts is limited by the license (1 by default). In Label Studio Enterprise Cloud the limit applies to the organization; on-prem it applies to the whole deployment.<br/>
        /// The response carries two credentials. `token` is the long-lived personal access token: it is returned only in this response, so store it securely. `access_token` is a short-lived token to send as `Authorization: Bearer &lt;access_token&gt;`. When it expires, get a new one by posting the personal access token as `refresh` to `/api/token/refresh/`.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name">
        /// Display name for the service account
        /// </param>
        /// <param name="projectIds">
        /// Project IDs to grant access to
        /// </param>
        /// <param name="role">
        /// Organization role<br/>
        /// * `AD` - Administrator<br/>
        /// * `MA` - Manager<br/>
        /// * `RE` - Reviewer<br/>
        /// * `AN` - Annotator
        /// </param>
        /// <param name="workspaceIds">
        /// Workspace IDs to grant access to
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LabelStudio.ServiceAccountCreated> Create3Async(
            int id,
            string name,
            global::LabelStudio.ServiceAccountRoleEnum role,
            global::System.Collections.Generic.IList<int>? projectIds = default,
            global::System.Collections.Generic.IList<int>? workspaceIds = default,
            global::LabelStudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}