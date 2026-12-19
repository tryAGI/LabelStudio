
#nullable enable

namespace LabelStudio
{
    /// <summary>
    /// Everyone behind one people column of a task, in the shape of the Data Manager cell entries.
    /// </summary>
    public sealed partial class TaskPeople
    {
        /// <summary>
        /// One entry per person: user_id, the user fields the Data Manager shows (avatar, initials, username, email, first_name, last_name, last_activity) and, by kind, annotated and review, or reviewed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("people")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<object> People { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TaskPeople" /> class.
        /// </summary>
        /// <param name="people">
        /// One entry per person: user_id, the user fields the Data Manager shows (avatar, initials, username, email, first_name, last_name, last_activity) and, by kind, annotated and review, or reviewed.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TaskPeople(
            global::System.Collections.Generic.IList<object> people)
        {
            this.People = people ?? throw new global::System.ArgumentNullException(nameof(people));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TaskPeople" /> class.
        /// </summary>
        public TaskPeople()
        {
        }

    }
}