#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace LabelStudio
{
    public partial interface IProjects2Client
    {
        /// <summary>
        /// Update project details<br/>
        /// Update the details of a specific project.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="membersLimit">
        /// Default Value: 10
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LabelStudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LabelStudio.LseProjectResponse> UpdateAsync(
            int id,

            global::LabelStudio.PatchedLseProjectUpdateRequest request,
            int? membersLimit = default,
            global::LabelStudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update project details<br/>
        /// Update the details of a specific project.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="membersLimit">
        /// Default Value: 10
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LabelStudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LabelStudio.AutoSDKHttpResponse<global::LabelStudio.LseProjectResponse>> UpdateAsResponseAsync(
            int id,

            global::LabelStudio.PatchedLseProjectUpdateRequest request,
            int? membersLimit = default,
            global::LabelStudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update project details<br/>
        /// Update the details of a specific project.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="membersLimit">
        /// Default Value: 10
        /// </param>
        /// <param name="agreementMethodology">
        /// Methodology (Consensus / Pairwise Averaging)<br/>
        /// * `consensus` - Consensus<br/>
        /// * `pairwise` - Pairwise Averaging<br/>
        /// Default Value: pairwise
        /// </param>
        /// <param name="agreementThreshold">
        /// Agreement threshold
        /// </param>
        /// <param name="annotationLimitCount">
        /// Limit by number of tasks
        /// </param>
        /// <param name="annotationLimitPercent">
        /// Limit by percentage of tasks
        /// </param>
        /// <param name="annotatorColumnAccessGrant">
        /// Bulk column ids to grant or revoke Annotator/Reviewer Data Manager access in one request. Omitted or empty arrays are no-ops. Unknown ids are ignored. Managers+ only.<br/>
        /// Included only in requests
        /// </param>
        /// <param name="annotatorColumnAccessRevoke">
        /// Bulk column ids to grant or revoke Annotator/Reviewer Data Manager access in one request. Omitted or empty arrays are no-ops. Unknown ids are ignored. Managers+ only.<br/>
        /// Included only in requests
        /// </param>
        /// <param name="annotatorEvaluationContinuousTasks">
        /// Continuous Evaluation: Required tasks<br/>
        /// Default Value: 0
        /// </param>
        /// <param name="annotatorEvaluationEnabled">
        /// Evaluate all annotators against ground truth
        /// </param>
        /// <param name="annotatorEvaluationMetric">
        /// Metric used to evaluate annotators. Defaults to gt_agreement.<br/>
        /// * `gt_agreement` - Ground truth agreement<br/>
        /// * `acceptance_score` - Acceptance score<br/>
        /// * `rejection_rate` - Rejection rate<br/>
        /// Default Value: gt_agreement
        /// </param>
        /// <param name="annotatorEvaluationMinimumScore">
        /// Score required to pass evaluation<br/>
        /// Default Value: 95.00
        /// </param>
        /// <param name="annotatorEvaluationMinimumTasks">
        /// Number of tasks for evaluation<br/>
        /// Default Value: 10
        /// </param>
        /// <param name="annotatorEvaluationOnboardingTasks">
        /// Onboarding Evaluation: Required tasks<br/>
        /// Default Value: 0
        /// </param>
        /// <param name="assignmentSettings"></param>
        /// <param name="color">
        /// Color
        /// </param>
        /// <param name="commentClassificationConfig"></param>
        /// <param name="controlWeights">
        /// Dict of weights for each control tag in metric calculation. Keys are control tag names from the labeling config. At least one tag must have a non-zero overall weight.
        /// </param>
        /// <param name="createdBy">
        /// Project owner
        /// </param>
        /// <param name="customInterfaceCode"></param>
        /// <param name="customInterfaceCompiled"></param>
        /// <param name="customInterfaceParams"></param>
        /// <param name="customScript">
        /// Plugins
        /// </param>
        /// <param name="customTaskLockTtl">
        /// Task reservation time. TTL in seconds (UI displays and edits this value in minutes).
        /// </param>
        /// <param name="description">
        /// Description (Public)
        /// </param>
        /// <param name="dmColumnDefaults">
        /// Soft Data Manager column visibility and order defaults. Returned on project reads for every role so Data Manager can apply them at runtime; Managers and above may set this. explore is the main grid (order for Managers+ and Reviewers, optional order_by_role.AN for Annotators, role-keyed visible lists). labeling is reserved for independent Quick View defaults. On update, omitted surfaces keep their stored values; send null to clear both surfaces.
        /// </param>
        /// <param name="enableEmptyAnnotation">
        /// Allow empty annotations
        /// </param>
        /// <param name="evaluatePredictionsAutomatically">
        /// Retrieve and display predictions when loading a task
        /// </param>
        /// <param name="expertInstruction">
        /// Instructions
        /// </param>
        /// <param name="inputSchema"></param>
        /// <param name="internalDescription">
        /// Description (Internal)
        /// </param>
        /// <param name="isDraft">
        /// Whether or not the project is in the middle of being created
        /// </param>
        /// <param name="isPublished">
        /// Whether or not the project is published to annotators
        /// </param>
        /// <param name="isSkillAssessment">
        /// Skill assessment: tests contributors instead of producing work
        /// </param>
        /// <param name="labelConfig">
        /// Labeling Configuration
        /// </param>
        /// <param name="lowAgreementDimensions">
        /// Names of the dimensions Low Agreement Resolution counts when low_agreement_source is specific_dimensions.
        /// </param>
        /// <param name="lowAgreementPartialAnnotations">
        /// On Interfaces projects with a dimension source, an additional annotator from Low Agreement Resolution is asked only the dimensions still below agreement_threshold. Off: they answer every question. Only applies when the interface code uses the partialScope prop.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="lowAgreementSource">
        /// Which agreement Low Agreement Resolution compares with agreement_threshold: overall agreement, the lowest of any dimension, or the lowest of the dimensions in low_agreement_dimensions.<br/>
        /// * `overall` - Overall agreement<br/>
        /// * `any_dimension` - Any dimension<br/>
        /// * `specific_dimensions` - Specific dimensions<br/>
        /// Default Value: overall
        /// </param>
        /// <param name="maxAdditionalAnnotatorsAssignable">
        /// Maximum additional annotators
        /// </param>
        /// <param name="maxExtraAnnotations">
        /// Maximum extra annotations Low Agreement Resolution can add to the project, beyond each task's Annotations per task. Null means no limit.
        /// </param>
        /// <param name="maximumAnnotations">
        /// Annotations per task
        /// </param>
        /// <param name="minAnnotationsToStartTraining">
        /// Minimum number of completed tasks after which model training is started
        /// </param>
        /// <param name="modelVersion">
        /// Machine learning model version
        /// </param>
        /// <param name="outputSchema"></param>
        /// <param name="overlapCohortPercentage">
        /// Annotations per task coverage
        /// </param>
        /// <param name="pauseOnFailedAnnotatorEvaluation">
        /// Pause annotator on failed evaluation<br/>
        /// Default Value: false
        /// </param>
        /// <param name="pinnedAt">
        /// Pinned date and time
        /// </param>
        /// <param name="requireCommentOnSkip">
        /// Require comment to skip<br/>
        /// Default Value: false
        /// </param>
        /// <param name="revealPreannotationsInteractively">
        /// Reveal pre-annotations interactively
        /// </param>
        /// <param name="reviewSettings"></param>
        /// <param name="reviewerColumnAccessGrant">
        /// Bulk column ids to grant or revoke Annotator/Reviewer Data Manager access in one request. Omitted or empty arrays are no-ops. Unknown ids are ignored. Managers+ only.<br/>
        /// Included only in requests
        /// </param>
        /// <param name="reviewerColumnAccessRevoke">
        /// Bulk column ids to grant or revoke Annotator/Reviewer Data Manager access in one request. Omitted or empty arrays are no-ops. Unknown ids are ignored. Managers+ only.<br/>
        /// Included only in requests
        /// </param>
        /// <param name="sampling"></param>
        /// <param name="showAnnotationHistory">
        /// Show Data Manager to Annotators
        /// </param>
        /// <param name="showCollabPredictions">
        /// Use predictions to pre-label Tasks
        /// </param>
        /// <param name="showInstruction">
        /// Show instructions before labeling
        /// </param>
        /// <param name="showOverlapFirst">
        /// Show tasks with overlap first
        /// </param>
        /// <param name="showSkipButton">
        /// Allow skipping tasks
        /// </param>
        /// <param name="showUnusedDataColumnsToAnnotators">
        /// Show only columns used in labeling configuration to Annotators. API uses inverse field semantics here: set false to show only used columns, set true to show all task.data columns.
        /// </param>
        /// <param name="skipQueue"></param>
        /// <param name="sourceInterfaceId"></param>
        /// <param name="sourceInterfaceVersion">
        /// Stable version ID of the saved interface snapshot used by this project.
        /// </param>
        /// <param name="strictTaskOverlap">
        /// Enforce strict overlap limit<br/>
        /// Default Value: true
        /// </param>
        /// <param name="taskDataLogin">
        /// Login
        /// </param>
        /// <param name="taskDataPassword">
        /// Password
        /// </param>
        /// <param name="title">
        /// Project Name
        /// </param>
        /// <param name="useCustomInterface">
        /// Default Value: false
        /// </param>
        /// <param name="workspace">
        /// Workspace
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LabelStudio.LseProjectResponse> UpdateAsync(
            int id,
            int? membersLimit = default,
            global::LabelStudio.AgreementMethodologyEnum? agreementMethodology = default,
            string? agreementThreshold = default,
            int? annotationLimitCount = default,
            string? annotationLimitPercent = default,
            global::System.Collections.Generic.IList<string>? annotatorColumnAccessGrant = default,
            global::System.Collections.Generic.IList<string>? annotatorColumnAccessRevoke = default,
            int? annotatorEvaluationContinuousTasks = default,
            bool? annotatorEvaluationEnabled = default,
            global::LabelStudio.AnnotatorEvaluationMetricEnum? annotatorEvaluationMetric = default,
            string? annotatorEvaluationMinimumScore = default,
            int? annotatorEvaluationMinimumTasks = default,
            int? annotatorEvaluationOnboardingTasks = default,
            global::LabelStudio.AssignmentSettingsRequest? assignmentSettings = default,
            string? color = default,
            string? commentClassificationConfig = default,
            global::System.Collections.Generic.Dictionary<string, global::LabelStudio.ControlTagWeightRequest>? controlWeights = default,
            global::LabelStudio.UserSimpleRequest? createdBy = default,
            string? customInterfaceCode = default,
            string? customInterfaceCompiled = default,
            object? customInterfaceParams = default,
            string? customScript = default,
            int? customTaskLockTtl = default,
            string? description = default,
            global::LabelStudio.PatchedLseProjectUpdateRequestDmColumnDefaults? dmColumnDefaults = default,
            bool? enableEmptyAnnotation = default,
            bool? evaluatePredictionsAutomatically = default,
            string? expertInstruction = default,
            object? inputSchema = default,
            object? internalDescription = default,
            bool? isDraft = default,
            bool? isPublished = default,
            bool? isSkillAssessment = default,
            string? labelConfig = default,
            global::System.Collections.Generic.IList<string>? lowAgreementDimensions = default,
            bool? lowAgreementPartialAnnotations = default,
            global::LabelStudio.LowAgreementSourceEnum? lowAgreementSource = default,
            int? maxAdditionalAnnotatorsAssignable = default,
            int? maxExtraAnnotations = default,
            int? maximumAnnotations = default,
            int? minAnnotationsToStartTraining = default,
            string? modelVersion = default,
            object? outputSchema = default,
            int? overlapCohortPercentage = default,
            bool? pauseOnFailedAnnotatorEvaluation = default,
            global::System.DateTime? pinnedAt = default,
            bool? requireCommentOnSkip = default,
            bool? revealPreannotationsInteractively = default,
            global::LabelStudio.ReviewSettingsRequest? reviewSettings = default,
            global::System.Collections.Generic.IList<string>? reviewerColumnAccessGrant = default,
            global::System.Collections.Generic.IList<string>? reviewerColumnAccessRevoke = default,
            global::LabelStudio.ProjectSamplingEnum? sampling = default,
            bool? showAnnotationHistory = default,
            bool? showCollabPredictions = default,
            bool? showInstruction = default,
            bool? showOverlapFirst = default,
            bool? showSkipButton = default,
            bool? showUnusedDataColumnsToAnnotators = default,
            global::LabelStudio.SkipQueueEnum? skipQueue = default,
            int? sourceInterfaceId = default,
            int? sourceInterfaceVersion = default,
            bool? strictTaskOverlap = default,
            string? taskDataLogin = default,
            string? taskDataPassword = default,
            string? title = default,
            bool? useCustomInterface = default,
            int? workspace = default,
            global::LabelStudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}