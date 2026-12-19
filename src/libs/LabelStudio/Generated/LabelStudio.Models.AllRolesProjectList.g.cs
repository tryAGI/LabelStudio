
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace LabelStudio
{
    /// <summary>
    /// Serializer get numbers from project queryset annotation,<br/>
    /// make sure, that you use correct one(Project.objects.with_counts())
    /// </summary>
    public sealed partial class AllRolesProjectList
    {
        /// <summary>
        /// Methodology (Consensus / Pairwise Averaging)<br/>
        /// * `consensus` - Consensus<br/>
        /// * `pairwise` - Pairwise Averaging<br/>
        /// Default Value: pairwise
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agreement_methodology")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LabelStudio.JsonConverters.AgreementMethodologyEnumJsonConverter))]
        public global::LabelStudio.AgreementMethodologyEnum? AgreementMethodology { get; set; }

        /// <summary>
        /// Agreement threshold
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agreement_threshold")]
        public string? AgreementThreshold { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("allow_stream")]
        public bool AllowStream { get; set; } = default!;

        /// <summary>
        /// Limit by number of tasks
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("annotation_limit_count")]
        public int? AnnotationLimitCount { get; set; }

        /// <summary>
        /// Limit by percentage of tasks
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("annotation_limit_percent")]
        public string? AnnotationLimitPercent { get; set; }

        /// <summary>
        /// Continuous Evaluation: Required tasks<br/>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("annotator_evaluation_continuous_tasks")]
        public int? AnnotatorEvaluationContinuousTasks { get; set; }

        /// <summary>
        /// Evaluate all annotators against ground truth
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("annotator_evaluation_enabled")]
        public bool? AnnotatorEvaluationEnabled { get; set; }

        /// <summary>
        /// Metric used to evaluate annotators. Defaults to gt_agreement.<br/>
        /// * `gt_agreement` - Ground truth agreement<br/>
        /// * `acceptance_score` - Acceptance score<br/>
        /// * `rejection_rate` - Rejection rate<br/>
        /// Default Value: gt_agreement
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("annotator_evaluation_metric")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LabelStudio.JsonConverters.AnnotatorEvaluationMetricEnumJsonConverter))]
        public global::LabelStudio.AnnotatorEvaluationMetricEnum? AnnotatorEvaluationMetric { get; set; }

        /// <summary>
        /// Score required to pass evaluation<br/>
        /// Default Value: 95.00
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("annotator_evaluation_minimum_score")]
        public string? AnnotatorEvaluationMinimumScore { get; set; }

        /// <summary>
        /// Number of tasks for evaluation<br/>
        /// Default Value: 10
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("annotator_evaluation_minimum_tasks")]
        public int? AnnotatorEvaluationMinimumTasks { get; set; }

        /// <summary>
        /// Onboarding Evaluation: Required tasks<br/>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("annotator_evaluation_onboarding_tasks")]
        public int? AnnotatorEvaluationOnboardingTasks { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("assignment_settings")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LabelStudio.AssignmentSettings AssignmentSettings { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("blueprints")]
        public global::System.Collections.Generic.IList<global::LabelStudio.BlueprintList> Blueprints { get; set; } = default!;

        /// <summary>
        /// Data Collection project mode (assigned/open); null for non-collection projects. Set at creation only.<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("collection_mode")]
        public string? CollectionMode { get; set; }

        /// <summary>
        /// Color
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("color")]
        public string? Color { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("comment_classification_config")]
        public string? CommentClassificationConfig { get; set; }

        /// <summary>
        /// Flag to detect is project ready for labeling<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("config_has_control_tags")]
        public bool ConfigHasControlTags { get; set; } = default!;

        /// <summary>
        /// Flag to detect is project ready for bulk annotation<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("config_suitable_for_bulk_annotation")]
        public bool ConfigSuitableForBulkAnnotation { get; set; } = default!;

        /// <summary>
        /// Dict of weights for each control tag in metric calculation. Keys are control tag names from the labeling config. At least one tag must have a non-zero overall weight.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("control_weights")]
        public global::System.Collections.Generic.Dictionary<string, global::LabelStudio.ControlTagWeight>? ControlWeights { get; set; }

        /// <summary>
        /// Courses replace Annotation and Reviewer Instructions on this project. Changed through the learning-assignments courses-enabled endpoint.<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("courses_enabled")]
        public bool CoursesEnabled { get; set; } = default!;

        /// <summary>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        public global::System.DateTime CreatedAt { get; set; } = default!;

        /// <summary>
        /// Project owner
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_by")]
        public global::LabelStudio.UserSimple? CreatedBy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("custom_interface_code")]
        public string? CustomInterfaceCode { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("custom_interface_compiled")]
        public string? CustomInterfaceCompiled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("custom_interface_params")]
        public object? CustomInterfaceParams { get; set; }

        /// <summary>
        /// Runtime contract era for the project custom interface (defaults to 1 when unstamped).<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("custom_interface_runtime_contract_era")]
        public int? CustomInterfaceRuntimeContractEra { get; set; }

        /// <summary>
        /// Whether the saved interface code reads the partialScope prop, so it can ask only the questions in a partial annotation's scope.<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("custom_interface_uses_partial_scope")]
        public bool CustomInterfaceUsesPartialScope { get; set; } = default!;

        /// <summary>
        /// Plugins
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("custom_script")]
        public string? CustomScript { get; set; }

        /// <summary>
        /// Task reservation time. TTL in seconds (UI displays and edits this value in minutes).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("custom_task_lock_ttl")]
        public int? CustomTaskLockTtl { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data_types")]
        public object? DataTypes { get; set; }

        /// <summary>
        /// Description (Public)
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("description_short")]
        public string DescriptionShort { get; set; } = default!;

        /// <summary>
        /// Soft Data Manager column visibility and order defaults. Returned on project reads for every role so Data Manager can apply them at runtime; Managers and above may set this. explore is the main grid (order for Managers+ and Reviewers, optional order_by_role.AN for Annotators, role-keyed visible lists). labeling is reserved for independent Quick View defaults. On update, omitted surfaces keep their stored values; send null to clear both surfaces.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dm_column_defaults")]
        public global::LabelStudio.AllRolesProjectListDmColumnDefaults? DmColumnDefaults { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("duplication_done")]
        public bool? DuplicationDone { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("duplication_status")]
        public string? DuplicationStatus { get; set; }

        /// <summary>
        /// Allow empty annotations
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_empty_annotation")]
        public bool? EnableEmptyAnnotation { get; set; }

        /// <summary>
        /// Retrieve and display predictions when loading a task
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluate_predictions_automatically")]
        public bool? EvaluatePredictionsAutomatically { get; set; }

        /// <summary>
        /// Instructions
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expert_instruction")]
        public string? ExpertInstruction { get; set; }

        /// <summary>
        /// Project-wide count of tasks considered finished under project completion rules (agreement threshold, overlap, or FSM states such as needs-review and completed). Not a per-user queue counter. Analytics KPIs such as `annotated_tasks`, `done_tasks`, and `total_tasks` measure related but not identical project-wide totals.<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("finished_task_number")]
        public int FinishedTaskNumber { get; set; } = default!;

        /// <summary>
        /// Honeypot annotation number in project<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("ground_truth_number")]
        public int GroundTruthNumber { get; set; } = default!;

        /// <summary>
        /// Annotation Instructions hold readable content (not empty or only empty HTML)<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_annotation_instructions")]
        public bool HasAnnotationInstructions { get; set; } = default!;

        /// <summary>
        /// Review Instructions hold readable content (not empty or only empty HTML)<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_review_instructions")]
        public bool HasReviewInstructions { get; set; } = default!;

        /// <summary>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public int Id { get; set; } = default!;

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_schema")]
        public object? InputSchema { get; set; }

        /// <summary>
        /// Description (Internal)<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("internal_description")]
        public global::System.Collections.Generic.IList<object>? InternalDescription { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("internal_description_short")]
        public string? InternalDescriptionShort { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_dimensions_enabled")]
        public bool IsDimensionsEnabled { get; set; } = default!;

        /// <summary>
        /// Whether or not the project is in the middle of being created
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_draft")]
        public bool? IsDraft { get; set; }

        /// <summary>
        /// Onboarding project: contributors must pass it before identity verification<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_onboarding_project")]
        public bool IsOnboardingProject { get; set; } = default!;

        /// <summary>
        /// Whether or not the project is published to annotators
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_published")]
        public bool? IsPublished { get; set; }

        /// <summary>
        /// Skill assessment: tests contributors instead of producing work
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_skill_assessment")]
        public bool? IsSkillAssessment { get; set; }

        /// <summary>
        /// Labeling Configuration
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("label_config")]
        public string? LabelConfig { get; set; }

        /// <summary>
        /// Names of the dimensions Low Agreement Resolution counts when low_agreement_source is specific_dimensions.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("low_agreement_dimensions")]
        public global::System.Collections.Generic.IList<string>? LowAgreementDimensions { get; set; }

        /// <summary>
        /// On Interfaces projects with a dimension source, an additional annotator from Low Agreement Resolution is asked only the dimensions still below agreement_threshold. Off: they answer every question. Only applies when the interface code uses the partialScope prop.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("low_agreement_partial_annotations")]
        public bool? LowAgreementPartialAnnotations { get; set; }

        /// <summary>
        /// Which agreement Low Agreement Resolution compares with agreement_threshold: overall agreement, the lowest of any dimension, or the lowest of the dimensions in low_agreement_dimensions.<br/>
        /// * `overall` - Overall agreement<br/>
        /// * `any_dimension` - Any dimension<br/>
        /// * `specific_dimensions` - Specific dimensions<br/>
        /// Default Value: overall
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("low_agreement_source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LabelStudio.JsonConverters.LowAgreementSourceEnumJsonConverter))]
        public global::LabelStudio.LowAgreementSourceEnum? LowAgreementSource { get; set; }

        /// <summary>
        /// Maximum additional annotators
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_additional_annotators_assignable")]
        public int? MaxAdditionalAnnotatorsAssignable { get; set; }

        /// <summary>
        /// Maximum extra annotations Low Agreement Resolution can add to the project, beyond each task's Annotations per task. Null means no limit.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_extra_annotations")]
        public int? MaxExtraAnnotations { get; set; }

        /// <summary>
        /// Annotations per task
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maximum_annotations")]
        public int? MaximumAnnotations { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("members")]
        public global::System.Collections.Generic.IList<object> Members { get; set; } = default!;

        /// <summary>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("members_count")]
        public int MembersCount { get; set; } = default!;

        /// <summary>
        /// Minimum number of completed tasks after which model training is started
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("min_annotations_to_start_training")]
        public int? MinAnnotationsToStartTraining { get; set; }

        /// <summary>
        /// Machine learning model version
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_version")]
        public string? ModelVersion { get; set; }

        /// <summary>
        /// Tasks with at least one annotation. For annotators, counts only tasks this user annotated; for other roles, counts project-wide. For analytics, use annotated_tasks or related KPIs with explicit project/member filters.<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("num_tasks_with_annotations")]
        public int? NumTasksWithAnnotations { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("organization")]
        public int Organization { get; set; } = default!;

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_schema")]
        public object? OutputSchema { get; set; }

        /// <summary>
        /// Annotations per task coverage
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("overlap_cohort_percentage")]
        public int? OverlapCohortPercentage { get; set; }

        /// <summary>
        /// JSON-formatted labeling configuration<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("parsed_label_config")]
        public object ParsedLabelConfig { get; set; } = default!;

        /// <summary>
        /// Pause annotator on failed evaluation<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pause_on_failed_annotator_evaluation")]
        public bool? PauseOnFailedAnnotatorEvaluation { get; set; }

        /// <summary>
        /// Pinned date and time
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pinned_at")]
        public global::System.DateTime? PinnedAt { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompts")]
        public global::System.Collections.Generic.IList<object>? Prompts { get; set; }

        /// <summary>
        /// Annotator-only: tasks this user has completed in the labeling queue for the project.<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("queue_done")]
        public int QueueDone { get; set; } = default!;

        /// <summary>
        /// Reviewer-only: remaining tasks in this user's manually assigned review queue. Returns 0 when no manual assignments apply; the project card then uses `review_total_tasks` and `reviewed_number` for auto-review progress. Not the same as the project-wide `tasks_pending_review` KPI.<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("queue_left")]
        public int? QueueLeft { get; set; }

        /// <summary>
        /// Role-dependent queue size. Annotators: total tasks in the labeling queue. Reviewers (list/counts): total manually assigned review tasks (same pool as `reviewer_queue_total`). Not the same as `task_number` (all project tasks) or `review_total_tasks` (auto-review stream pool).<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("queue_total")]
        public int QueueTotal { get; set; } = default!;

        /// <summary>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("ready")]
        public bool Ready { get; set; } = default!;

        /// <summary>
        /// Annotator-only: this user's annotations rejected by reviewers.<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("rejected")]
        public int Rejected { get; set; } = default!;

        /// <summary>
        /// Require comment to skip<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("require_comment_on_skip")]
        public bool? RequireCommentOnSkip { get; set; }

        /// <summary>
        /// Reveal pre-annotations interactively
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reveal_preannotations_interactively")]
        public bool? RevealPreannotationsInteractively { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("review_settings")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LabelStudio.ReviewSettings ReviewSettings { get; set; }

        /// <summary>
        /// Total tasks in this user's reviewer queue for the project (denominator for personal review progress). Respects review sampling limits when configured. Null for annotators. This is not the project-wide reviewed or pending count; see Analytics KPIs tasks_reviewed and tasks_pending_review for org-level totals.<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("review_total_tasks")]
        public int? ReviewTotalTasks { get; set; }

        /// <summary>
        /// Tasks this user has reviewed in the project (personal reviewer progress shown on the project card). Includes only reviews created by the authenticated user, so the value can be lower than the project-wide reviewed total when multiple reviewers participate. Null for annotators. For all reviewed tasks in the project, use the Analytics KPI tasks_reviewed: GET /api/analytics/kpis/tasks_reviewed?projects={id}&amp;tz=UTC.<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reviewed_number")]
        public int? ReviewedNumber { get; set; }

        /// <summary>
        /// Tasks manually assigned to this user for review (`reviewer_queue_total_count`). Null for annotators.<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reviewer_queue_total")]
        public int? ReviewerQueueTotal { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sampling")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LabelStudio.JsonConverters.ProjectSamplingEnumJsonConverter))]
        public global::LabelStudio.ProjectSamplingEnum? Sampling { get; set; }

        /// <summary>
        /// Show Data Manager to Annotators
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("show_annotation_history")]
        public bool? ShowAnnotationHistory { get; set; }

        /// <summary>
        /// Use predictions to pre-label Tasks
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("show_collab_predictions")]
        public bool? ShowCollabPredictions { get; set; }

        /// <summary>
        /// Onboarding mode (true): show ground truth tasks first in the labeling stream
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("show_ground_truth_first")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public bool? ShowGroundTruthFirst { get; set; }

        /// <summary>
        /// Show instructions before labeling
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("show_instruction")]
        public bool? ShowInstruction { get; set; }

        /// <summary>
        /// Show tasks with overlap first
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("show_overlap_first")]
        public bool? ShowOverlapFirst { get; set; }

        /// <summary>
        /// Allow skipping tasks
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("show_skip_button")]
        public bool? ShowSkipButton { get; set; }

        /// <summary>
        /// Show only columns used in labeling configuration to Annotators. API uses inverse field semantics here: set false to show only used columns, set true to show all task.data columns.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("show_unused_data_columns_to_annotators")]
        public bool? ShowUnusedDataColumnsToAnnotators { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("skip_queue")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LabelStudio.JsonConverters.SkipQueueEnumJsonConverter))]
        public global::LabelStudio.SkipQueueEnum? SkipQueue { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("skipped_annotations_number")]
        public int? SkippedAnnotationsNumber { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source_interface_id")]
        public int? SourceInterfaceId { get; set; }

        /// <summary>
        /// Stable version ID of the saved interface snapshot used by this project.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source_interface_version")]
        public int? SourceInterfaceVersion { get; set; }

        /// <summary>
        /// Start model training after any annotations are submitted or updated<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_training_on_annotation_update")]
        public bool StartTrainingOnAnnotationUpdate { get; set; } = default!;

        /// <summary>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("state")]
        public string State { get; set; } = default!;

        /// <summary>
        /// When the project was marked as Done. Null unless state_source is "manual". Managers+ only.<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("state_marked_done_at")]
        public global::System.DateTime? StateMarkedDoneAt { get; set; }

        /// <summary>
        /// User who marked the project as Done. Null unless state_source is "manual". Managers+ only.<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("state_marked_done_by")]
        public global::LabelStudio.UserSimple? StateMarkedDoneBy { get; set; }

        /// <summary>
        /// "manual" while a Manager+ has marked the project as Done, "auto" while the state is calculated from tasks. Null when project states are not available.<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("state_source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LabelStudio.JsonConverters.StateSourceEnumJsonConverter))]
        public global::LabelStudio.StateSourceEnum? StateSource { get; set; }

        /// <summary>
        /// Enforce strict overlap limit<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("strict_task_overlap")]
        public bool? StrictTaskOverlap { get; set; }

        /// <summary>
        /// Total task number in project<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("task_number")]
        public int TaskNumber { get; set; } = default!;

        /// <summary>
        /// Project Name
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        public string? Title { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("total_annotations_number")]
        public int TotalAnnotationsNumber { get; set; } = default!;

        /// <summary>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("total_predictions_number")]
        public int TotalPredictionsNumber { get; set; } = default!;

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("use_custom_interface")]
        public bool? UseCustomInterface { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("useful_annotation_number")]
        public int? UsefulAnnotationNumber { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace")]
        public int Workspace { get; set; } = default!;

        /// <summary>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_title")]
        public string? WorkspaceTitle { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AllRolesProjectList" /> class.
        /// </summary>
        /// <param name="assignmentSettings"></param>
        /// <param name="reviewSettings"></param>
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
        /// <param name="collectionMode">
        /// Data Collection project mode (assigned/open); null for non-collection projects. Set at creation only.<br/>
        /// Included only in responses
        /// </param>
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
        /// <param name="customInterfaceRuntimeContractEra">
        /// Runtime contract era for the project custom interface (defaults to 1 when unstamped).<br/>
        /// Included only in responses
        /// </param>
        /// <param name="customScript">
        /// Plugins
        /// </param>
        /// <param name="customTaskLockTtl">
        /// Task reservation time. TTL in seconds (UI displays and edits this value in minutes).
        /// </param>
        /// <param name="dataTypes">
        /// Included only in responses
        /// </param>
        /// <param name="description">
        /// Description (Public)
        /// </param>
        /// <param name="dmColumnDefaults">
        /// Soft Data Manager column visibility and order defaults. Returned on project reads for every role so Data Manager can apply them at runtime; Managers and above may set this. explore is the main grid (order for Managers+ and Reviewers, optional order_by_role.AN for Annotators, role-keyed visible lists). labeling is reserved for independent Quick View defaults. On update, omitted surfaces keep their stored values; send null to clear both surfaces.
        /// </param>
        /// <param name="duplicationDone">
        /// Default Value: false
        /// </param>
        /// <param name="duplicationStatus"></param>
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
        /// Description (Internal)<br/>
        /// Included only in responses
        /// </param>
        /// <param name="internalDescriptionShort">
        /// Included only in responses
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
        /// <param name="numTasksWithAnnotations">
        /// Tasks with at least one annotation. For annotators, counts only tasks this user annotated; for other roles, counts project-wide. For analytics, use annotated_tasks or related KPIs with explicit project/member filters.<br/>
        /// Included only in responses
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
        /// <param name="prompts">
        /// Included only in responses
        /// </param>
        /// <param name="queueLeft">
        /// Reviewer-only: remaining tasks in this user's manually assigned review queue. Returns 0 when no manual assignments apply; the project card then uses `review_total_tasks` and `reviewed_number` for auto-review progress. Not the same as the project-wide `tasks_pending_review` KPI.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="requireCommentOnSkip">
        /// Require comment to skip<br/>
        /// Default Value: false
        /// </param>
        /// <param name="revealPreannotationsInteractively">
        /// Reveal pre-annotations interactively
        /// </param>
        /// <param name="reviewTotalTasks">
        /// Total tasks in this user's reviewer queue for the project (denominator for personal review progress). Respects review sampling limits when configured. Null for annotators. This is not the project-wide reviewed or pending count; see Analytics KPIs tasks_reviewed and tasks_pending_review for org-level totals.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="reviewedNumber">
        /// Tasks this user has reviewed in the project (personal reviewer progress shown on the project card). Includes only reviews created by the authenticated user, so the value can be lower than the project-wide reviewed total when multiple reviewers participate. Null for annotators. For all reviewed tasks in the project, use the Analytics KPI tasks_reviewed: GET /api/analytics/kpis/tasks_reviewed?projects={id}&amp;tz=UTC.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="reviewerQueueTotal">
        /// Tasks manually assigned to this user for review (`reviewer_queue_total_count`). Null for annotators.<br/>
        /// Included only in responses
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
        /// <param name="skippedAnnotationsNumber">
        /// Included only in responses
        /// </param>
        /// <param name="sourceInterfaceId"></param>
        /// <param name="sourceInterfaceVersion">
        /// Stable version ID of the saved interface snapshot used by this project.
        /// </param>
        /// <param name="stateMarkedDoneAt">
        /// When the project was marked as Done. Null unless state_source is "manual". Managers+ only.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="stateMarkedDoneBy">
        /// User who marked the project as Done. Null unless state_source is "manual". Managers+ only.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="stateSource">
        /// "manual" while a Manager+ has marked the project as Done, "auto" while the state is calculated from tasks. Null when project states are not available.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="strictTaskOverlap">
        /// Enforce strict overlap limit<br/>
        /// Default Value: true
        /// </param>
        /// <param name="title">
        /// Project Name
        /// </param>
        /// <param name="useCustomInterface">
        /// Default Value: false
        /// </param>
        /// <param name="usefulAnnotationNumber">
        /// Included only in responses
        /// </param>
        /// <param name="workspaceTitle">
        /// Included only in responses
        /// </param>
        /// <param name="allowStream">
        /// Included only in responses
        /// </param>
        /// <param name="blueprints">
        /// Included only in responses
        /// </param>
        /// <param name="configHasControlTags">
        /// Flag to detect is project ready for labeling<br/>
        /// Included only in responses
        /// </param>
        /// <param name="configSuitableForBulkAnnotation">
        /// Flag to detect is project ready for bulk annotation<br/>
        /// Included only in responses
        /// </param>
        /// <param name="coursesEnabled">
        /// Courses replace Annotation and Reviewer Instructions on this project. Changed through the learning-assignments courses-enabled endpoint.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="createdAt">
        /// Included only in responses
        /// </param>
        /// <param name="customInterfaceUsesPartialScope">
        /// Whether the saved interface code reads the partialScope prop, so it can ask only the questions in a partial annotation's scope.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="descriptionShort">
        /// Included only in responses
        /// </param>
        /// <param name="finishedTaskNumber">
        /// Project-wide count of tasks considered finished under project completion rules (agreement threshold, overlap, or FSM states such as needs-review and completed). Not a per-user queue counter. Analytics KPIs such as `annotated_tasks`, `done_tasks`, and `total_tasks` measure related but not identical project-wide totals.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="groundTruthNumber">
        /// Honeypot annotation number in project<br/>
        /// Included only in responses
        /// </param>
        /// <param name="hasAnnotationInstructions">
        /// Annotation Instructions hold readable content (not empty or only empty HTML)<br/>
        /// Included only in responses
        /// </param>
        /// <param name="hasReviewInstructions">
        /// Review Instructions hold readable content (not empty or only empty HTML)<br/>
        /// Included only in responses
        /// </param>
        /// <param name="id">
        /// Included only in responses
        /// </param>
        /// <param name="isDimensionsEnabled">
        /// Included only in responses
        /// </param>
        /// <param name="isOnboardingProject">
        /// Onboarding project: contributors must pass it before identity verification<br/>
        /// Included only in responses
        /// </param>
        /// <param name="members">
        /// Included only in responses
        /// </param>
        /// <param name="membersCount">
        /// Included only in responses
        /// </param>
        /// <param name="organization">
        /// Included only in responses
        /// </param>
        /// <param name="parsedLabelConfig">
        /// JSON-formatted labeling configuration<br/>
        /// Included only in responses
        /// </param>
        /// <param name="queueDone">
        /// Annotator-only: tasks this user has completed in the labeling queue for the project.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="queueTotal">
        /// Role-dependent queue size. Annotators: total tasks in the labeling queue. Reviewers (list/counts): total manually assigned review tasks (same pool as `reviewer_queue_total`). Not the same as `task_number` (all project tasks) or `review_total_tasks` (auto-review stream pool).<br/>
        /// Included only in responses
        /// </param>
        /// <param name="ready">
        /// Included only in responses
        /// </param>
        /// <param name="rejected">
        /// Annotator-only: this user's annotations rejected by reviewers.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="startTrainingOnAnnotationUpdate">
        /// Start model training after any annotations are submitted or updated<br/>
        /// Included only in responses
        /// </param>
        /// <param name="state">
        /// Included only in responses
        /// </param>
        /// <param name="taskNumber">
        /// Total task number in project<br/>
        /// Included only in responses
        /// </param>
        /// <param name="totalAnnotationsNumber">
        /// Included only in responses
        /// </param>
        /// <param name="totalPredictionsNumber">
        /// Included only in responses
        /// </param>
        /// <param name="workspace">
        /// Included only in responses
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AllRolesProjectList(
            global::LabelStudio.AssignmentSettings assignmentSettings,
            global::LabelStudio.ReviewSettings reviewSettings,
            global::LabelStudio.AgreementMethodologyEnum? agreementMethodology,
            string? agreementThreshold,
            int? annotationLimitCount,
            string? annotationLimitPercent,
            int? annotatorEvaluationContinuousTasks,
            bool? annotatorEvaluationEnabled,
            global::LabelStudio.AnnotatorEvaluationMetricEnum? annotatorEvaluationMetric,
            string? annotatorEvaluationMinimumScore,
            int? annotatorEvaluationMinimumTasks,
            int? annotatorEvaluationOnboardingTasks,
            string? collectionMode,
            string? color,
            string? commentClassificationConfig,
            global::System.Collections.Generic.Dictionary<string, global::LabelStudio.ControlTagWeight>? controlWeights,
            global::LabelStudio.UserSimple? createdBy,
            string? customInterfaceCode,
            string? customInterfaceCompiled,
            object? customInterfaceParams,
            int? customInterfaceRuntimeContractEra,
            string? customScript,
            int? customTaskLockTtl,
            object? dataTypes,
            string? description,
            global::LabelStudio.AllRolesProjectListDmColumnDefaults? dmColumnDefaults,
            bool? duplicationDone,
            string? duplicationStatus,
            bool? enableEmptyAnnotation,
            bool? evaluatePredictionsAutomatically,
            string? expertInstruction,
            object? inputSchema,
            global::System.Collections.Generic.IList<object>? internalDescription,
            string? internalDescriptionShort,
            bool? isDraft,
            bool? isPublished,
            bool? isSkillAssessment,
            string? labelConfig,
            global::System.Collections.Generic.IList<string>? lowAgreementDimensions,
            bool? lowAgreementPartialAnnotations,
            global::LabelStudio.LowAgreementSourceEnum? lowAgreementSource,
            int? maxAdditionalAnnotatorsAssignable,
            int? maxExtraAnnotations,
            int? maximumAnnotations,
            int? minAnnotationsToStartTraining,
            string? modelVersion,
            int? numTasksWithAnnotations,
            object? outputSchema,
            int? overlapCohortPercentage,
            bool? pauseOnFailedAnnotatorEvaluation,
            global::System.DateTime? pinnedAt,
            global::System.Collections.Generic.IList<object>? prompts,
            int? queueLeft,
            bool? requireCommentOnSkip,
            bool? revealPreannotationsInteractively,
            int? reviewTotalTasks,
            int? reviewedNumber,
            int? reviewerQueueTotal,
            global::LabelStudio.ProjectSamplingEnum? sampling,
            bool? showAnnotationHistory,
            bool? showCollabPredictions,
            bool? showInstruction,
            bool? showOverlapFirst,
            bool? showSkipButton,
            bool? showUnusedDataColumnsToAnnotators,
            global::LabelStudio.SkipQueueEnum? skipQueue,
            int? skippedAnnotationsNumber,
            int? sourceInterfaceId,
            int? sourceInterfaceVersion,
            global::System.DateTime? stateMarkedDoneAt,
            global::LabelStudio.UserSimple? stateMarkedDoneBy,
            global::LabelStudio.StateSourceEnum? stateSource,
            bool? strictTaskOverlap,
            string? title,
            bool? useCustomInterface,
            int? usefulAnnotationNumber,
            string? workspaceTitle,
            bool allowStream = default!,
            global::System.Collections.Generic.IList<global::LabelStudio.BlueprintList> blueprints = default!,
            bool configHasControlTags = default!,
            bool configSuitableForBulkAnnotation = default!,
            bool coursesEnabled = default!,
            global::System.DateTime createdAt = default!,
            bool customInterfaceUsesPartialScope = default!,
            string descriptionShort = default!,
            int finishedTaskNumber = default!,
            int groundTruthNumber = default!,
            bool hasAnnotationInstructions = default!,
            bool hasReviewInstructions = default!,
            int id = default!,
            bool isDimensionsEnabled = default!,
            bool isOnboardingProject = default!,
            global::System.Collections.Generic.IList<object> members = default!,
            int membersCount = default!,
            int organization = default!,
            object parsedLabelConfig = default!,
            int queueDone = default!,
            int queueTotal = default!,
            bool ready = default!,
            int rejected = default!,
            bool startTrainingOnAnnotationUpdate = default!,
            string state = default!,
            int taskNumber = default!,
            int totalAnnotationsNumber = default!,
            int totalPredictionsNumber = default!,
            int workspace = default!)
        {
            this.AgreementMethodology = agreementMethodology;
            this.AgreementThreshold = agreementThreshold;
            this.AllowStream = allowStream;
            this.AnnotationLimitCount = annotationLimitCount;
            this.AnnotationLimitPercent = annotationLimitPercent;
            this.AnnotatorEvaluationContinuousTasks = annotatorEvaluationContinuousTasks;
            this.AnnotatorEvaluationEnabled = annotatorEvaluationEnabled;
            this.AnnotatorEvaluationMetric = annotatorEvaluationMetric;
            this.AnnotatorEvaluationMinimumScore = annotatorEvaluationMinimumScore;
            this.AnnotatorEvaluationMinimumTasks = annotatorEvaluationMinimumTasks;
            this.AnnotatorEvaluationOnboardingTasks = annotatorEvaluationOnboardingTasks;
            this.AssignmentSettings = assignmentSettings ?? throw new global::System.ArgumentNullException(nameof(assignmentSettings));
            this.Blueprints = blueprints;
            this.CollectionMode = collectionMode;
            this.Color = color;
            this.CommentClassificationConfig = commentClassificationConfig;
            this.ConfigHasControlTags = configHasControlTags;
            this.ConfigSuitableForBulkAnnotation = configSuitableForBulkAnnotation;
            this.ControlWeights = controlWeights;
            this.CoursesEnabled = coursesEnabled;
            this.CreatedAt = createdAt;
            this.CreatedBy = createdBy;
            this.CustomInterfaceCode = customInterfaceCode;
            this.CustomInterfaceCompiled = customInterfaceCompiled;
            this.CustomInterfaceParams = customInterfaceParams;
            this.CustomInterfaceRuntimeContractEra = customInterfaceRuntimeContractEra;
            this.CustomInterfaceUsesPartialScope = customInterfaceUsesPartialScope;
            this.CustomScript = customScript;
            this.CustomTaskLockTtl = customTaskLockTtl;
            this.DataTypes = dataTypes;
            this.Description = description;
            this.DescriptionShort = descriptionShort;
            this.DmColumnDefaults = dmColumnDefaults;
            this.DuplicationDone = duplicationDone;
            this.DuplicationStatus = duplicationStatus;
            this.EnableEmptyAnnotation = enableEmptyAnnotation;
            this.EvaluatePredictionsAutomatically = evaluatePredictionsAutomatically;
            this.ExpertInstruction = expertInstruction;
            this.FinishedTaskNumber = finishedTaskNumber;
            this.GroundTruthNumber = groundTruthNumber;
            this.HasAnnotationInstructions = hasAnnotationInstructions;
            this.HasReviewInstructions = hasReviewInstructions;
            this.Id = id;
            this.InputSchema = inputSchema;
            this.InternalDescription = internalDescription;
            this.InternalDescriptionShort = internalDescriptionShort;
            this.IsDimensionsEnabled = isDimensionsEnabled;
            this.IsDraft = isDraft;
            this.IsOnboardingProject = isOnboardingProject;
            this.IsPublished = isPublished;
            this.IsSkillAssessment = isSkillAssessment;
            this.LabelConfig = labelConfig;
            this.LowAgreementDimensions = lowAgreementDimensions;
            this.LowAgreementPartialAnnotations = lowAgreementPartialAnnotations;
            this.LowAgreementSource = lowAgreementSource;
            this.MaxAdditionalAnnotatorsAssignable = maxAdditionalAnnotatorsAssignable;
            this.MaxExtraAnnotations = maxExtraAnnotations;
            this.MaximumAnnotations = maximumAnnotations;
            this.Members = members;
            this.MembersCount = membersCount;
            this.MinAnnotationsToStartTraining = minAnnotationsToStartTraining;
            this.ModelVersion = modelVersion;
            this.NumTasksWithAnnotations = numTasksWithAnnotations;
            this.Organization = organization;
            this.OutputSchema = outputSchema;
            this.OverlapCohortPercentage = overlapCohortPercentage;
            this.ParsedLabelConfig = parsedLabelConfig;
            this.PauseOnFailedAnnotatorEvaluation = pauseOnFailedAnnotatorEvaluation;
            this.PinnedAt = pinnedAt;
            this.Prompts = prompts;
            this.QueueDone = queueDone;
            this.QueueLeft = queueLeft;
            this.QueueTotal = queueTotal;
            this.Ready = ready;
            this.Rejected = rejected;
            this.RequireCommentOnSkip = requireCommentOnSkip;
            this.RevealPreannotationsInteractively = revealPreannotationsInteractively;
            this.ReviewSettings = reviewSettings ?? throw new global::System.ArgumentNullException(nameof(reviewSettings));
            this.ReviewTotalTasks = reviewTotalTasks;
            this.ReviewedNumber = reviewedNumber;
            this.ReviewerQueueTotal = reviewerQueueTotal;
            this.Sampling = sampling;
            this.ShowAnnotationHistory = showAnnotationHistory;
            this.ShowCollabPredictions = showCollabPredictions;
            this.ShowInstruction = showInstruction;
            this.ShowOverlapFirst = showOverlapFirst;
            this.ShowSkipButton = showSkipButton;
            this.ShowUnusedDataColumnsToAnnotators = showUnusedDataColumnsToAnnotators;
            this.SkipQueue = skipQueue;
            this.SkippedAnnotationsNumber = skippedAnnotationsNumber;
            this.SourceInterfaceId = sourceInterfaceId;
            this.SourceInterfaceVersion = sourceInterfaceVersion;
            this.StartTrainingOnAnnotationUpdate = startTrainingOnAnnotationUpdate;
            this.State = state;
            this.StateMarkedDoneAt = stateMarkedDoneAt;
            this.StateMarkedDoneBy = stateMarkedDoneBy;
            this.StateSource = stateSource;
            this.StrictTaskOverlap = strictTaskOverlap;
            this.TaskNumber = taskNumber;
            this.Title = title;
            this.TotalAnnotationsNumber = totalAnnotationsNumber;
            this.TotalPredictionsNumber = totalPredictionsNumber;
            this.UseCustomInterface = useCustomInterface;
            this.UsefulAnnotationNumber = usefulAnnotationNumber;
            this.Workspace = workspace;
            this.WorkspaceTitle = workspaceTitle;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AllRolesProjectList" /> class.
        /// </summary>
        public AllRolesProjectList()
        {
        }

    }
}