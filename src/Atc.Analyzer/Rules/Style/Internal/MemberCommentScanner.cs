namespace Atc.Analyzer.Rules.Style.Internal;

/// <summary>
/// Finds the comments in the leading trivia of a member declaration.
/// </summary>
/// <remarks>
/// How <c>///</c> comments are parsed depends on <see cref="DocumentationMode"/>: with <see cref="DocumentationMode.None"/>
/// they are ordinary <see cref="SyntaxKind.SingleLineCommentTrivia"/> whose text starts with <c>///</c>,
/// otherwise they are structured <see cref="SyntaxKind.SingleLineDocumentationCommentTrivia"/>.
/// Every method here handles both.
/// </remarks>
internal static class MemberCommentScanner
{
    private const int DocumentationCommentPrefixLength = 3;

    /// <summary>
    /// Determines whether the text of a single-line comment is a documentation comment line.
    /// </summary>
    /// <param name="commentText">The comment text, starting with its slashes.</param>
    /// <returns><c>true</c> for text starting with <c>///</c> but not <c>////</c>; otherwise, <c>false</c>.</returns>
    internal static bool IsDocumentationCommentText(string commentText)
        => commentText.StartsWith("///", StringComparison.Ordinal) &&
           !commentText.StartsWith("////", StringComparison.Ordinal);

    /// <summary>
    /// Determines whether the leading trivia of a member contains an XML documentation comment, in any documentation mode.
    /// </summary>
    /// <param name="leadingTrivia">The leading trivia of the member.</param>
    /// <returns><c>true</c> if the trivia contains a <c>///</c> or <c>/** */</c> documentation comment; otherwise, <c>false</c>.</returns>
    internal static bool HasDocumentationComment(SyntaxTriviaList leadingTrivia)
    {
        foreach (var trivia in leadingTrivia)
        {
            switch (trivia.Kind())
            {
                case SyntaxKind.SingleLineDocumentationCommentTrivia:
                case SyntaxKind.MultiLineDocumentationCommentTrivia:
                case SyntaxKind.SingleLineCommentTrivia when IsDocumentationCommentText(trivia.ToString()):
                case SyntaxKind.MultiLineCommentTrivia when IsMultiLineDocumentationCommentText(trivia.ToString()):
                    return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Finds the block of plain <c>//</c> comment lines directly above a member declaration.
    /// </summary>
    /// <param name="leadingTrivia">The leading trivia of the member.</param>
    /// <returns>
    /// The block of consecutive <c>//</c> lines separated from the declaration by exactly one end-of-line,
    /// or <c>null</c> if there is none. A blank line, a directive or a documentation comment ends the block.
    /// </returns>
    internal static CommentBlock? FindPlainCommentBlock(SyntaxTriviaList leadingTrivia)
    {
        var index = leadingTrivia.Count - 1;

        // The indentation of the declaration
        if (index >= 0 && leadingTrivia[index].IsKind(SyntaxKind.WhitespaceTrivia))
        {
            index--;
        }

        // Exactly one end-of-line between the last comment and the declaration
        if (index < 0 || !leadingTrivia[index].IsKind(SyntaxKind.EndOfLineTrivia))
        {
            return null;
        }

        index--;

        return CollectCommentLines(
            leadingTrivia,
            index,
            IsPlainComment,
            GetPlainCommentLineText,
            out _);
    }

    /// <summary>
    /// Finds the <c>///</c> documentation comment blocks that the compiler attaches to a member declaration, in any documentation mode.
    /// </summary>
    /// <param name="leadingTrivia">The leading trivia of the member.</param>
    /// <returns>
    /// The blocks in source order. Like the compiler, walking up from the declaration, comments and directives are skipped
    /// until the first block; after that, blocks separated only by blank lines belong together, and any other trivia ends them.
    /// Empty when there is no block, when a block does not start its line,
    /// or when a <c>/** */</c> documentation comment is attached, because those are not analyzed.
    /// </returns>
    internal static ImmutableArray<CommentBlock> FindDocumentationCommentBlocks(SyntaxTriviaList leadingTrivia)
    {
        var blocks = new List<CommentBlock>();
        var index = leadingTrivia.Count - 1;
        while (index >= 0)
        {
            var trivia = leadingTrivia[index];
            var firstLineIndex = index;
            CommentBlock? block;
            if (trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia))
            {
                block = CreateStructuredDocumentationBlock(leadingTrivia, index);
            }
            else if (IsDocumentationCommentLine(trivia))
            {
                // With DocumentationMode.None, each /// line is an ordinary single-line comment
                block = CollectCommentLines(
                    leadingTrivia,
                    index,
                    IsDocumentationCommentLine,
                    commentText => commentText.Substring(DocumentationCommentPrefixLength),
                    out firstLineIndex);
            }
            else if (IsMultiLineDocumentationComment(trivia))
            {
                return ImmutableArray<CommentBlock>.Empty;
            }
            else
            {
                if (blocks.Count > 0 &&
                    !trivia.IsKind(SyntaxKind.WhitespaceTrivia) &&
                    !trivia.IsKind(SyntaxKind.EndOfLineTrivia))
                {
                    break;
                }

                index--;
                continue;
            }

            if (block is null)
            {
                return ImmutableArray<CommentBlock>.Empty;
            }

            blocks.Add(block);
            index = firstLineIndex - 1;
        }

        blocks.Reverse();
        return blocks.ToImmutableArray();
    }

    /// <summary>
    /// Gets the span from the start of the first block to the end of the last block.
    /// </summary>
    /// <param name="blocks">The blocks, in source order; at least one.</param>
    /// <returns>The span that covers all the blocks.</returns>
    internal static TextSpan GetSpan(ImmutableArray<CommentBlock> blocks)
        => TextSpan.FromBounds(blocks[0].Span.Start, blocks[blocks.Length - 1].Span.End);

    // "// text" gives " text"; commented-out documentation, "// /// text", gives " text" as well
    private static string GetPlainCommentLineText(string commentText)
    {
        var text = commentText.TrimStart('/');
        var trimmedText = text.TrimStart();

        return IsDocumentationCommentText(trimmedText)
            ? trimmedText.Substring(DocumentationCommentPrefixLength)
            : text;
    }

    // Walks backwards from the last line of a block over lines of the form: [whitespace] comment end-of-line
    private static CommentBlock? CollectCommentLines(
        SyntaxTriviaList leadingTrivia,
        int lastLineIndex,
        Func<SyntaxTrivia, bool> isBlockLine,
        Func<string, string> getLineText,
        out int firstLineIndex)
    {
        var index = lastLineIndex;
        var comments = new List<SyntaxTrivia>();
        var firstCommentIndex = -1;
        firstLineIndex = -1;
        while (index >= 0 && isBlockLine(leadingTrivia[index]))
        {
            comments.Add(leadingTrivia[index]);
            firstCommentIndex = index;

            // The comment line above must end directly before this line
            var previous = index - 1;
            if (previous >= 0 && leadingTrivia[previous].IsKind(SyntaxKind.WhitespaceTrivia))
            {
                previous--;
            }

            if (previous < 0 || !leadingTrivia[previous].IsKind(SyntaxKind.EndOfLineTrivia))
            {
                break;
            }

            index = previous - 1;
        }

        if (comments.Count == 0 ||
            !StartsLine(leadingTrivia, firstCommentIndex))
        {
            return null;
        }

        firstLineIndex = firstCommentIndex;
        comments.Reverse();

        var commentTexts = comments
            .Select(comment => comment.ToString())
            .ToImmutableArray();

        return new CommentBlock(
            TextSpan.FromBounds(comments[0].SpanStart, comments[comments.Count - 1].Span.End),
            commentTexts,
            commentTexts
                .Select(getLineText)
                .ToImmutableArray(),
            GetIndentation(leadingTrivia, firstCommentIndex),
            GetMemberIndentation(leadingTrivia));
    }

    // A structured documentation comment is one trivia that covers all its lines and ends with an end-of-line
    private static CommentBlock? CreateStructuredDocumentationBlock(
        SyntaxTriviaList leadingTrivia,
        int index)
    {
        if (!StartsLine(leadingTrivia, index))
        {
            return null;
        }

        var trivia = leadingTrivia[index];
        var text = trivia
            .ToFullString()
            .TrimEnd('\r', '\n');

        // The span of structured trivia starts after the leading /// (exterior trivia); the full span includes it
        return new CommentBlock(
            new TextSpan(trivia.FullSpan.Start, text.Length),
            text
                .Split('\n')
                .Select(line => line.TrimEnd('\r').TrimStart())
                .ToImmutableArray(),
            GetStructuredDocumentationLines(trivia),
            GetIndentation(leadingTrivia, index),
            GetMemberIndentation(leadingTrivia));
    }

    private static string GetMemberIndentation(SyntaxTriviaList leadingTrivia)
        => leadingTrivia.Count > 0 && leadingTrivia[leadingTrivia.Count - 1].IsKind(SyntaxKind.WhitespaceTrivia)
            ? leadingTrivia[leadingTrivia.Count - 1].ToString()
            : string.Empty;

    private static ImmutableArray<string> GetStructuredDocumentationLines(SyntaxTrivia trivia)
        => trivia
            .ToFullString()
            .TrimEnd('\r', '\n')
            .Split('\n')
            .Select(line => line.TrimEnd('\r').TrimStart())
            .Select(line => line.StartsWith("///", StringComparison.Ordinal)
                ? line.Substring(DocumentationCommentPrefixLength)
                : line)
            .ToImmutableArray();

    private static string GetIndentation(
        SyntaxTriviaList leadingTrivia,
        int commentIndex)
        => commentIndex > 0 && leadingTrivia[commentIndex - 1].IsKind(SyntaxKind.WhitespaceTrivia)
            ? leadingTrivia[commentIndex - 1].ToString()
            : string.Empty;

    // Only whitespace is before the comment on its line, such as indentation, not "/* note */ // comment".
    // The leading trivia of a member starts on a new line, and a directive ends with its end-of-line.
    private static bool StartsLine(
        SyntaxTriviaList leadingTrivia,
        int commentIndex)
    {
        var previous = commentIndex - 1;
        if (previous >= 0 && leadingTrivia[previous].IsKind(SyntaxKind.WhitespaceTrivia))
        {
            previous--;
        }

        return previous < 0 ||
               leadingTrivia[previous].IsKind(SyntaxKind.EndOfLineTrivia) ||
               leadingTrivia[previous].IsDirective;
    }

    private static bool IsMultiLineDocumentationComment(SyntaxTrivia trivia)
        => trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia) ||
           (trivia.IsKind(SyntaxKind.MultiLineCommentTrivia) && IsMultiLineDocumentationCommentText(trivia.ToString()));

    private static bool IsPlainComment(SyntaxTrivia trivia)
        => trivia.IsKind(SyntaxKind.SingleLineCommentTrivia) &&
           !IsDocumentationCommentText(trivia.ToString());

    private static bool IsDocumentationCommentLine(SyntaxTrivia trivia)
        => trivia.IsKind(SyntaxKind.SingleLineCommentTrivia) &&
           IsDocumentationCommentText(trivia.ToString());

    private static bool IsMultiLineDocumentationCommentText(string commentText)
        => commentText.StartsWith("/**", StringComparison.Ordinal) &&
           !commentText.StartsWith("/**/", StringComparison.Ordinal);
}