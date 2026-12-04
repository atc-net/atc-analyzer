namespace Atc.Analyzer.Rules.Style;

/// <summary>
/// Builds the parameter list layouts used by ATC201 and ATC202.
/// Only whitespace and line breaks are rewritten, so comments inside the parameter list are kept.
/// </summary>
internal static class ParameterListLayout
{
    private const string SpaceIndentationUnit = "    ";
    private const string TabIndentationUnit = "\t";

    /// <summary>
    /// Determines whether the parameter list contains preprocessor directives or disabled text
    /// between its parentheses.
    /// </summary>
    /// <param name="parameterList">The parameter list.</param>
    /// <returns><c>true</c> if a directive or disabled text is found; otherwise <c>false</c>.</returns>
    public static bool ContainsPreprocessorTrivia(ParameterListSyntax parameterList)
        => GetInnerTrivia(parameterList)
            .Any(t => t.IsDirective || t.IsKind(SyntaxKind.DisabledTextTrivia));

    /// <summary>
    /// Gets the leading whitespace of the line that contains the given position.
    /// </summary>
    /// <param name="sourceText">The source text.</param>
    /// <param name="position">A position on the line.</param>
    /// <returns>The spaces and tabs at the start of the line.</returns>
    public static string GetLineIndentation(
        SourceText sourceText,
        int position)
    {
        var line = sourceText.Lines.GetLineFromPosition(position);
        var end = line.Start;
        while (end < line.End && (sourceText[end] == ' ' || sourceText[end] == '\t'))
        {
            end++;
        }

        return sourceText.ToString(TextSpan.FromBounds(line.Start, end));
    }

    /// <summary>
    /// Gets one indentation level: a tab when the line is indented with tabs
    /// (or, for an unindented line, when indent_style is tab), otherwise 4 spaces.
    /// </summary>
    /// <param name="lineIndentation">The indentation of the line that is broken.</param>
    /// <param name="options">The .editorconfig options for the document.</param>
    /// <returns>The text of one indentation level.</returns>
    public static string GetIndentationUnit(
        string lineIndentation,
        AnalyzerConfigOptions? options)
    {
        if (lineIndentation.Length > 0)
        {
            return lineIndentation.IndexOf('\t') >= 0
                ? TabIndentationUnit
                : SpaceIndentationUnit;
        }

        var useTabs = options is not null &&
                      options.TryGetValue("indent_style", out var indentStyle) &&
                      string.Equals(indentStyle.Trim(), "tab", StringComparison.OrdinalIgnoreCase);

        return useTabs
            ? TabIndentationUnit
            : SpaceIndentationUnit;
    }

    /// <summary>
    /// Creates the layout with a single parameter on the same line as the parentheses.
    /// Line breaks inside the parameter collapse to a single space, and block comments are kept.
    /// </summary>
    /// <param name="parameterList">The parameter list with exactly one parameter.</param>
    /// <returns>
    /// The inline parameter list, or <c>null</c> when it cannot be written on one line
    /// (for example when it contains a single-line comment or a preprocessor directive).
    /// </returns>
    public static ParameterListSyntax? CreateInlineLayout(ParameterListSyntax parameterList)
    {
        if (parameterList.Parameters.Count != 1 ||
            parameterList.ContainsDiagnostics ||
            parameterList.CloseParenToken.IsMissing)
        {
            return null;
        }

        var parameter = parameterList.Parameters[0];
        var firstToken = parameter.GetFirstToken();
        var lastToken = parameter.GetLastToken();
        var edits = new TriviaEdits();

        var openGap = GetGap(parameterList.OpenParenToken, firstToken);
        if (openGap.Exists(IsLineBound))
        {
            return null;
        }

        edits.SetGap(
            parameterList.OpenParenToken,
            firstToken,
            [],
            WithTrailingSpaces(GetComments(openGap)));

        var previousToken = firstToken;
        foreach (var token in parameter.DescendantTokens().Skip(1))
        {
            var innerGap = GetGap(previousToken, token);
            if (innerGap.Exists(IsLineBound))
            {
                return null;
            }

            if (innerGap.Exists(t => t.IsKind(SyntaxKind.EndOfLineTrivia)))
            {
                var trailing = WithLeadingSpaces(GetComments(innerGap));
                trailing.Add(SyntaxFactory.Space);
                edits.SetGap(previousToken, token, trailing, []);
            }

            previousToken = token;
        }

        var closeGap = GetGap(lastToken, parameterList.CloseParenToken);
        if (closeGap.Exists(IsLineBound))
        {
            return null;
        }

        edits.SetGap(
            lastToken,
            parameterList.CloseParenToken,
            WithLeadingSpaces(GetComments(closeGap)),
            []);

        return edits.ApplyTo(parameterList);
    }

    /// <summary>
    /// Creates the layout with every parameter on its own line, indented one level deeper than the line
    /// that contains the opening parenthesis, and the closing parenthesis after the last parameter.
    /// </summary>
    /// <param name="parameterList">The parameter list.</param>
    /// <param name="lineIndentation">The indentation of the line that contains the opening parenthesis.</param>
    /// <param name="indentationUnit">The text of one indentation level.</param>
    /// <param name="endOfLine">The line break to insert.</param>
    /// <returns>
    /// The separated parameter list, or <c>null</c> when the comments or directives in the list
    /// cannot be kept in that layout.
    /// </returns>
    public static ParameterListSyntax? CreateSeparatedLayout(
        ParameterListSyntax parameterList,
        string lineIndentation,
        string indentationUnit,
        SyntaxTrivia endOfLine)
    {
        if (parameterList.Parameters.Count == 0 ||
            parameterList.ContainsDiagnostics ||
            parameterList.CloseParenToken.IsMissing ||
            GetInnerTrivia(parameterList).Any(IsUnsupportedInSeparatedLayout))
        {
            return null;
        }

        var parameterIndentation = lineIndentation + indentationUnit;
        var parameters = parameterList.Parameters;
        var edits = new TriviaEdits();
        var previousToken = parameterList.OpenParenToken;

        for (var i = 0; i < parameters.Count; i++)
        {
            var parameter = parameters[i];
            SetLineBreakGap(edits, previousToken, parameter.GetFirstToken(), parameterIndentation, endOfLine);

            var nextToken = i < parameters.Count - 1
                ? parameters.GetSeparator(i)
                : parameterList.CloseParenToken;

            if (!TrySetTightGap(edits, parameter.GetLastToken(), nextToken, lineIndentation, parameterIndentation, endOfLine))
            {
                return null;
            }

            previousToken = nextToken;
        }

        return edits.ApplyTo(parameterList);
    }

    /// <summary>
    /// Places a line break between two tokens. Comments on the line of the left token stay there,
    /// comments on their own lines are re-indented, and comments next to the right token stay before it.
    /// </summary>
    private static void SetLineBreakGap(
        TriviaEdits edits,
        SyntaxToken left,
        SyntaxToken right,
        string indentation,
        SyntaxTrivia endOfLine)
    {
        var lines = SplitIntoLines(GetGap(left, right));
        var leftTrailing = new List<SyntaxTrivia>();
        var rightLeading = new List<SyntaxTrivia>();

        if (lines.Count == 1)
        {
            leftTrailing.Add(endOfLine);
            rightLeading.Add(SyntaxFactory.Whitespace(indentation));
            rightLeading.AddRange(WithTrailingSpaces(GetComments(lines[0])));
        }
        else
        {
            leftTrailing.AddRange(WithLeadingSpaces(GetComments(lines[0])));
            leftTrailing.Add(endOfLine);
            AddOwnLineComments(rightLeading, lines, indentation, endOfLine);
            rightLeading.Add(SyntaxFactory.Whitespace(indentation));
            rightLeading.AddRange(WithTrailingSpaces(GetComments(lines[lines.Count - 1])));
        }

        edits.SetGap(left, right, leftTrailing, rightLeading);
    }

    /// <summary>
    /// Removes the whitespace and line breaks between a parameter and the following comma or closing parenthesis.
    /// A single-line comment before the closing parenthesis keeps it on its own line.
    /// </summary>
    /// <returns><c>false</c> when a single-line comment sits between a parameter and its comma.</returns>
    private static bool TrySetTightGap(
        TriviaEdits edits,
        SyntaxToken left,
        SyntaxToken right,
        string closeParenIndentation,
        string commentIndentation,
        SyntaxTrivia endOfLine)
    {
        var gap = GetGap(left, right);
        if (!gap.Exists(t => t.IsKind(SyntaxKind.SingleLineCommentTrivia)))
        {
            edits.SetGap(left, right, WithLeadingSpaces(GetComments(gap)), []);
            return true;
        }

        if (!right.IsKind(SyntaxKind.CloseParenToken))
        {
            return false;
        }

        var lines = SplitIntoLines(gap);
        var leftTrailing = WithLeadingSpaces(GetComments(lines[0]));
        leftTrailing.Add(endOfLine);

        var rightLeading = new List<SyntaxTrivia>();
        AddOwnLineComments(rightLeading, lines, commentIndentation, endOfLine);
        rightLeading.Add(SyntaxFactory.Whitespace(closeParenIndentation));
        rightLeading.AddRange(WithTrailingSpaces(GetComments(lines[lines.Count - 1])));

        edits.SetGap(left, right, leftTrailing, rightLeading);
        return true;
    }

    /// <summary>
    /// Adds the comments found on the lines between the first and the last line, one indented line each.
    /// Lines without comments are dropped.
    /// </summary>
    private static void AddOwnLineComments(
        List<SyntaxTrivia> target,
        List<List<SyntaxTrivia>> lines,
        string indentation,
        SyntaxTrivia endOfLine)
    {
        for (var i = 1; i < lines.Count - 1; i++)
        {
            var comments = GetComments(lines[i]);
            if (comments.Count == 0)
            {
                continue;
            }

            target.Add(SyntaxFactory.Whitespace(indentation));
            for (var j = 0; j < comments.Count; j++)
            {
                if (j > 0)
                {
                    target.Add(SyntaxFactory.Space);
                }

                target.Add(comments[j]);
            }

            target.Add(endOfLine);
        }
    }

    private static List<SyntaxTrivia> GetGap(
        SyntaxToken left,
        SyntaxToken right)
        => left.TrailingTrivia
            .Concat(right.LeadingTrivia)
            .ToList();

    private static List<List<SyntaxTrivia>> SplitIntoLines(List<SyntaxTrivia> trivia)
    {
        var lines = new List<List<SyntaxTrivia>> { new() };
        foreach (var item in trivia)
        {
            if (item.IsKind(SyntaxKind.EndOfLineTrivia))
            {
                lines.Add([]);
            }
            else
            {
                lines[lines.Count - 1].Add(item);
            }
        }

        return lines;
    }

    private static List<SyntaxTrivia> GetComments(List<SyntaxTrivia> trivia)
        => trivia
            .Where(t => t.IsKind(SyntaxKind.SingleLineCommentTrivia) ||
                        t.IsKind(SyntaxKind.MultiLineCommentTrivia))
            .ToList();

    private static List<SyntaxTrivia> WithLeadingSpaces(List<SyntaxTrivia> comments)
    {
        var result = new List<SyntaxTrivia>();
        foreach (var comment in comments)
        {
            result.Add(SyntaxFactory.Space);
            result.Add(comment);
        }

        return result;
    }

    private static List<SyntaxTrivia> WithTrailingSpaces(List<SyntaxTrivia> comments)
    {
        var result = new List<SyntaxTrivia>();
        foreach (var comment in comments)
        {
            result.Add(comment);
            result.Add(SyntaxFactory.Space);
        }

        return result;
    }

    /// <summary>
    /// Trivia that forces a line break after it, so it cannot be placed inside a single line.
    /// </summary>
    private static bool IsLineBound(SyntaxTrivia trivia)
        => trivia.IsKind(SyntaxKind.SingleLineCommentTrivia) ||
           (trivia.IsKind(SyntaxKind.MultiLineCommentTrivia) && trivia.ToString().IndexOfAny(['\r', '\n']) >= 0) ||
           IsUnsupportedInSeparatedLayout(trivia);

    private static bool IsUnsupportedInSeparatedLayout(SyntaxTrivia trivia)
        => trivia.IsDirective ||
           trivia.IsKind(SyntaxKind.DisabledTextTrivia) ||
           trivia.IsKind(SyntaxKind.SkippedTokensTrivia) ||
           trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) ||
           trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia);

    /// <summary>
    /// Gets the trivia between the parentheses of the parameter list.
    /// </summary>
    private static IEnumerable<SyntaxTrivia> GetInnerTrivia(ParameterListSyntax parameterList)
    {
        foreach (var token in parameterList.DescendantTokens())
        {
            if (token != parameterList.OpenParenToken)
            {
                foreach (var trivia in token.LeadingTrivia)
                {
                    yield return trivia;
                }
            }

            if (token != parameterList.CloseParenToken)
            {
                foreach (var trivia in token.TrailingTrivia)
                {
                    yield return trivia;
                }
            }
        }
    }

    /// <summary>
    /// Collects new leading and trailing trivia per token and applies them in one pass.
    /// </summary>
    private sealed class TriviaEdits
    {
        private readonly Dictionary<SyntaxToken, SyntaxTriviaList> leadingTrivia = [];
        private readonly Dictionary<SyntaxToken, SyntaxTriviaList> trailingTrivia = [];

        public void SetGap(
            SyntaxToken left,
            SyntaxToken right,
            IEnumerable<SyntaxTrivia> leftTrailing,
            IEnumerable<SyntaxTrivia> rightLeading)
        {
            trailingTrivia[left] = SyntaxFactory.TriviaList(leftTrailing);
            leadingTrivia[right] = SyntaxFactory.TriviaList(rightLeading);
        }

        public ParameterListSyntax ApplyTo(ParameterListSyntax parameterList)
            => parameterList.ReplaceTokens(
                leadingTrivia.Keys.Union(trailingTrivia.Keys),
                (original, rewritten) =>
                {
                    if (leadingTrivia.TryGetValue(original, out var leading))
                    {
                        rewritten = rewritten.WithLeadingTrivia(leading);
                    }

                    if (trailingTrivia.TryGetValue(original, out var trailing))
                    {
                        rewritten = rewritten.WithTrailingTrivia(trailing);
                    }

                    return rewritten;
                });
    }
}