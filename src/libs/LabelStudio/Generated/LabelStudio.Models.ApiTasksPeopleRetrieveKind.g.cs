
#nullable enable

namespace LabelStudio
{
    /// <summary>
    ///
    /// </summary>
    public enum ApiTasksPeopleRetrieveKind
    {
        /// <summary>
        ///
        /// </summary>
        Annotators,
        /// <summary>
        ///
        /// </summary>
        CommentAuthors,
        /// <summary>
        ///
        /// </summary>
        Reviewers,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ApiTasksPeopleRetrieveKindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ApiTasksPeopleRetrieveKind value)
        {
            return value switch
            {
                ApiTasksPeopleRetrieveKind.Annotators => "annotators",
                ApiTasksPeopleRetrieveKind.CommentAuthors => "comment_authors",
                ApiTasksPeopleRetrieveKind.Reviewers => "reviewers",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ApiTasksPeopleRetrieveKind? ToEnum(string value)
        {
            return value switch
            {
                "annotators" => ApiTasksPeopleRetrieveKind.Annotators,
                "comment_authors" => ApiTasksPeopleRetrieveKind.CommentAuthors,
                "reviewers" => ApiTasksPeopleRetrieveKind.Reviewers,
                _ => null,
            };
        }
    }
}