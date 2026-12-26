#nullable enable

namespace LabelStudio
{
    public partial interface IBlueprintsClient
    {
        /// <summary>
        /// Confirm creating project from blueprint<br/>
        /// Render a CSRF-protected confirmation page for creating a project from a blueprint, or redirect unauthenticated visitors to trial signup. Never mutates server state.
        /// </summary>
        /// <param name="shareId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LabelStudio.ApiException"></exception>
        global::System.Threading.Tasks.Task ApiBlueprintsCreateProjectRetrieveAsync(
            string shareId,
            global::LabelStudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Confirm creating project from blueprint<br/>
        /// Render a CSRF-protected confirmation page for creating a project from a blueprint, or redirect unauthenticated visitors to trial signup. Never mutates server state.
        /// </summary>
        /// <param name="shareId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LabelStudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LabelStudio.AutoSDKHttpResponse> ApiBlueprintsCreateProjectRetrieveAsResponseAsync(
            string shareId,
            global::LabelStudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}