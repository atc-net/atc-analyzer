namespace Atc.Analyzer.Rules.Style.Internal;

/// <summary>
/// A block of consecutive comment lines in the leading trivia of a member declaration.
/// </summary>
/// <param name="span">The span from the start of the first comment to the end of the last comment.</param>
/// <param name="comments">The full text of each comment line, including its slashes.</param>
/// <param name="lines">The text of each line after its leading slashes.</param>
/// <param name="indentation">The whitespace before the first comment on its line.</param>
/// <param name="memberIndentation">The whitespace before the member declaration on its line.</param>
internal sealed class CommentBlock(
    TextSpan span,
    ImmutableArray<string> comments,
    ImmutableArray<string> lines,
    string indentation,
    string memberIndentation)
{
    /// <summary>
    /// Gets the span from the start of the first comment to the end of the last comment, excluding the final end-of-line.
    /// </summary>
    public TextSpan Span { get; } = span;

    /// <summary>
    /// Gets the full text of each comment line, including its slashes.
    /// </summary>
    public ImmutableArray<string> Comments { get; } = comments;

    /// <summary>
    /// Gets the text of each line after all its leading slashes, otherwise unmodified.
    /// For commented-out documentation, such as <c>// /// text</c>, the inner <c>///</c> is removed as well.
    /// </summary>
    public ImmutableArray<string> Lines { get; } = lines;

    /// <summary>
    /// Gets the whitespace before the first comment on its line.
    /// </summary>
    public string Indentation { get; } = indentation;

    /// <summary>
    /// Gets the whitespace before the member declaration on its line.
    /// </summary>
    public string MemberIndentation { get; } = memberIndentation;

    /// <summary>
    /// Gets the span of the block from the start of the first comment's line, including its indentation.
    /// </summary>
    public TextSpan SpanWithIndentation
        => TextSpan.FromBounds(Span.Start - Indentation.Length, Span.End);
}