#nullable enable

namespace LabelStudio
{
    public partial interface ITasks2Client
    {
        /// <summary>
        /// List the people of a task<br/>
        /// Everyone behind one people column of the Data Manager for a task: annotators (who annotated or is assigned), reviewers (who reviewed or is assigned) or comment authors. The Data Manager task list returns only the first of them per task; this returns all, in the same shape.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="kind"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LabelStudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LabelStudio.TaskPeople> ListPeopleAsync(
            int id,
            global::LabelStudio.ApiTasksPeopleRetrieveKind kind,
            global::LabelStudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List the people of a task<br/>
        /// Everyone behind one people column of the Data Manager for a task: annotators (who annotated or is assigned), reviewers (who reviewed or is assigned) or comment authors. The Data Manager task list returns only the first of them per task; this returns all, in the same shape.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="kind"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LabelStudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LabelStudio.AutoSDKHttpResponse<global::LabelStudio.TaskPeople>> ListPeopleAsResponseAsync(
            int id,
            global::LabelStudio.ApiTasksPeopleRetrieveKind kind,
            global::LabelStudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}