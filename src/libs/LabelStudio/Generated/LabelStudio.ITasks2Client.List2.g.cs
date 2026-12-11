#nullable enable

namespace LabelStudio
{
    public partial interface ITasks2Client
    {
        /// <summary>
        /// List tasks<br/>
        /// Retrieve a paginated list of tasks. The response format varies based on the user's role in the organization:<br/>
        /// - **Admin/Owner**: Full task details with all annotations, reviews, and metadata<br/>
        /// - **Reviewer**: Task details optimized for review workflow<br/>
        /// - **Annotator**: Task details filtered to show only user's own annotations and assignments<br/>
        /// To poll large projects, use `fields=status` (or `fields=results`) with a large `page_size` and `project` (not `view`: the filters stored on a view replace `query`). Always request `page=1` with a `query` filter on `filter:tasks:id` `greater` than the last id returned, and stop when a page comes back empty (the server may cap `page_size`, so a short page is not the end). Add `filter:tasks:updated_at` filters (`greater_or_equal` / `less`) to fetch only tasks changed in a time window; start each window slightly before the previous one ended and deduplicate by id, since timestamps are set before the write commits. Deleted tasks never appear in such a window. A page-number scan ends with a 404 for the page after the last. Servers without the presets treat `fields=status` / `fields=results` as `task_only`, which has no `annotations` key.
        /// </summary>
        /// <param name="fields"></param>
        /// <param name="include"></param>
        /// <param name="onlyAnnotated"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="project"></param>
        /// <param name="query"></param>
        /// <param name="resolveUri"></param>
        /// <param name="review"></param>
        /// <param name="selectedItems"></param>
        /// <param name="view"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LabelStudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LabelStudio.PaginatedRoleBasedTaskList> List2Async(
            global::LabelStudio.ApiTasksListFields? fields = default,
            string? include = default,
            bool? onlyAnnotated = default,
            int? page = default,
            int? pageSize = default,
            int? project = default,
            string? query = default,
            bool? resolveUri = default,
            bool? review = default,
            string? selectedItems = default,
            int? view = default,
            global::LabelStudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List tasks<br/>
        /// Retrieve a paginated list of tasks. The response format varies based on the user's role in the organization:<br/>
        /// - **Admin/Owner**: Full task details with all annotations, reviews, and metadata<br/>
        /// - **Reviewer**: Task details optimized for review workflow<br/>
        /// - **Annotator**: Task details filtered to show only user's own annotations and assignments<br/>
        /// To poll large projects, use `fields=status` (or `fields=results`) with a large `page_size` and `project` (not `view`: the filters stored on a view replace `query`). Always request `page=1` with a `query` filter on `filter:tasks:id` `greater` than the last id returned, and stop when a page comes back empty (the server may cap `page_size`, so a short page is not the end). Add `filter:tasks:updated_at` filters (`greater_or_equal` / `less`) to fetch only tasks changed in a time window; start each window slightly before the previous one ended and deduplicate by id, since timestamps are set before the write commits. Deleted tasks never appear in such a window. A page-number scan ends with a 404 for the page after the last. Servers without the presets treat `fields=status` / `fields=results` as `task_only`, which has no `annotations` key.
        /// </summary>
        /// <param name="fields"></param>
        /// <param name="include"></param>
        /// <param name="onlyAnnotated"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="project"></param>
        /// <param name="query"></param>
        /// <param name="resolveUri"></param>
        /// <param name="review"></param>
        /// <param name="selectedItems"></param>
        /// <param name="view"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LabelStudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LabelStudio.AutoSDKHttpResponse<global::LabelStudio.PaginatedRoleBasedTaskList>> List2AsResponseAsync(
            global::LabelStudio.ApiTasksListFields? fields = default,
            string? include = default,
            bool? onlyAnnotated = default,
            int? page = default,
            int? pageSize = default,
            int? project = default,
            string? query = default,
            bool? resolveUri = default,
            bool? review = default,
            string? selectedItems = default,
            int? view = default,
            global::LabelStudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}