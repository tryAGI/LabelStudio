#nullable enable

namespace LabelStudio
{
    public partial interface IStatsClient
    {
        /// <summary>
        /// ✨ Data quality: agreement over time<br/>
        /// &lt;Card href="https://humansignal.com/goenterprise"&gt;<br/>
        ///         &lt;img style="pointer-events: none; margin-left: 0px; margin-right: 0px;" src="https://docs.humansignal.com/images/badge.svg" alt="Label Studio Enterprise badge"/&gt;<br/>
        ///         &lt;p style="margin-top: 10px; font-size: 14px;"&gt;<br/>
        ///             This endpoint is not available in Label Studio Community Edition. [Learn more about Label Studio Enterprise](https://humansignal.com/goenterprise)<br/>
        ///         &lt;/p&gt;<br/>
        ///     &lt;/Card&gt;<br/>
        /// Returns bucketed overall and per-dimension agreement time series across completed tasks (is_labeled=True, having met their overlap requirement) with at least two non-cancelled annotations. Tasks are placed into the time bucket of their latest non-cancelled annotation update (falling back to Task.updated_at). Empty buckets return null so charts can distinguish missing activity from 0% agreement.
        /// </summary>
        /// <param name="end"></param>
        /// <param name="granularity"></param>
        /// <param name="id"></param>
        /// <param name="start"></param>
        /// <param name="tz"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LabelStudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LabelStudio.DataQualityAgreementOverTime> ApiProjectsAnalyticsDataQualityAgreementAnalysisOverTimeRetrieveAsync(
            int id,
            global::System.DateTime? end = default,
            global::LabelStudio.ApiProjectsAnalyticsDataQualityAgreementAnalysisOverTimeRetrieveGranularity? granularity = default,
            global::System.DateTime? start = default,
            string? tz = default,
            global::LabelStudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// ✨ Data quality: agreement over time<br/>
        /// &lt;Card href="https://humansignal.com/goenterprise"&gt;<br/>
        ///         &lt;img style="pointer-events: none; margin-left: 0px; margin-right: 0px;" src="https://docs.humansignal.com/images/badge.svg" alt="Label Studio Enterprise badge"/&gt;<br/>
        ///         &lt;p style="margin-top: 10px; font-size: 14px;"&gt;<br/>
        ///             This endpoint is not available in Label Studio Community Edition. [Learn more about Label Studio Enterprise](https://humansignal.com/goenterprise)<br/>
        ///         &lt;/p&gt;<br/>
        ///     &lt;/Card&gt;<br/>
        /// Returns bucketed overall and per-dimension agreement time series across completed tasks (is_labeled=True, having met their overlap requirement) with at least two non-cancelled annotations. Tasks are placed into the time bucket of their latest non-cancelled annotation update (falling back to Task.updated_at). Empty buckets return null so charts can distinguish missing activity from 0% agreement.
        /// </summary>
        /// <param name="end"></param>
        /// <param name="granularity"></param>
        /// <param name="id"></param>
        /// <param name="start"></param>
        /// <param name="tz"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LabelStudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LabelStudio.AutoSDKHttpResponse<global::LabelStudio.DataQualityAgreementOverTime>> ApiProjectsAnalyticsDataQualityAgreementAnalysisOverTimeRetrieveAsResponseAsync(
            int id,
            global::System.DateTime? end = default,
            global::LabelStudio.ApiProjectsAnalyticsDataQualityAgreementAnalysisOverTimeRetrieveGranularity? granularity = default,
            global::System.DateTime? start = default,
            string? tz = default,
            global::LabelStudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}