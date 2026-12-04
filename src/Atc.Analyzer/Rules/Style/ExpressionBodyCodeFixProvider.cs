namespace Atc.Analyzer.Rules.Style;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(ExpressionBodyCodeFixProvider))]
[Shared]
public sealed class ExpressionBodyCodeFixProvider : CodeFixProvider
{
    private const string SpaceIndentationUnit = "    ";
    private const string TabIndentationUnit = "\t";

    private static readonly char[] LineBreakCharacters = ['\r', '\n'];

    public override ImmutableArray<string> FixableDiagnosticIds
        => [RuleIdentifierConstants.Style.ExpressionBody];

    public override FixAllProvider GetFixAllProvider()
        => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        if (root is null)
        {
            return;
        }

        var diagnostic = context.Diagnostics.First();
        var diagnosticSpan = diagnostic.Location.SourceSpan;
        var node = root.FindNode(diagnosticSpan, getInnermostNodeForTie: true);

        // Check if the diagnostic is on an arrow expression clause (move arrow to new line)
        // The diagnostic is reported on the arrow token, but FindNode returns the ArrowExpressionClauseSyntax
        if (node is ArrowExpressionClauseSyntax)
        {
            context.RegisterCodeFix(
                CodeAction.Create(
                    title: "Move '=>' to new line",
                    createChangedDocument: c => MoveArrowToNewLineAsync(context.Document, node, c),
                    equivalenceKey: nameof(ExpressionBodyCodeFixProvider) + "_MoveArrowToNewLine"),
                diagnostic);
        }

        // Check if we need to convert block body to expression body
        else if (node is MethodDeclarationSyntax or AccessorDeclarationSyntax)
        {
            context.RegisterCodeFix(
                CodeAction.Create(
                    title: "Use expression body",
                    createChangedDocument: c => ConvertToExpressionBodyAsync(context.Document, node, c),
                    equivalenceKey: nameof(ExpressionBodyCodeFixProvider) + "_ConvertToExpressionBody"),
                diagnostic);
        }
    }

    private static async Task<Document> ConvertToExpressionBodyAsync(
        Document document,
        SyntaxNode node,
        CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        if (root is null)
        {
            return document;
        }

        var body = node switch
        {
            MethodDeclarationSyntax method => method.Body,
            AccessorDeclarationSyntax accessor => accessor.Body,
            _ => null,
        };

        if (body is null ||
            body.ContainsDirectives ||
            body.Statements.Count != 1 ||
            body.Statements[0] is not ReturnStatementSyntax { Expression: not null } returnStatement)
        {
            return document;
        }

        var sourceText = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var endOfLine = await GetEndOfLineTriviaFromDocumentAsync(document, root, cancellationToken).ConfigureAwait(false);

        // Accessors are not checked for line length (see the analyzer), so only methods
        // need the arrow on a new line when the converted line becomes too long.
        var maxLineLength = node is MethodDeclarationSyntax
            ? GetMaxLineLength(document, root.SyntaxTree)
            : int.MaxValue;

        var newNode = ConvertToExpressionBody(node, body, returnStatement, sourceText, endOfLine, maxLineLength);
        return document.WithSyntaxRoot(root.ReplaceNode(node, newNode));
    }

    private static SyntaxNode ConvertToExpressionBody(
        SyntaxNode declaration,
        BlockSyntax body,
        ReturnStatementSyntax returnStatement,
        SourceText sourceText,
        SyntaxTrivia endOfLine,
        int maxLineLength)
    {
        var expression = returnStatement.Expression!;

        // The token that ends the declaration header: ')' of the parameter list,
        // the last token of a constraint clause, or the accessor keyword.
        var headerEndToken = body.OpenBraceToken.GetPreviousToken();

        // Comments are kept: comments on the header line stay there, comments before the
        // returned expression are placed on their own lines before '=>', and comments after
        // the returned expression are placed after the new ';'.
        var headerComments = GetComments(headerEndToken.TrailingTrivia);
        var leadingComments = GetComments(
            body.OpenBraceToken.LeadingTrivia,
            body.OpenBraceToken.TrailingTrivia,
            returnStatement.ReturnKeyword.LeadingTrivia,
            returnStatement.ReturnKeyword.TrailingTrivia,
            expression.GetLeadingTrivia());
        var trailingComments = GetComments(
            expression.GetTrailingTrivia(),
            returnStatement.SemicolonToken.LeadingTrivia,
            returnStatement.SemicolonToken.TrailingTrivia,
            body.CloseBraceToken.LeadingTrivia,
            body.CloseBraceToken.TrailingTrivia);

        var baseIndentation = GetLineIndentation(sourceText, declaration.SpanStart);
        var newExpression = expression.WithoutTrivia();
        var semicolonToken = SyntaxFactory.Token(
            SyntaxFactory.TriviaList(),
            SyntaxKind.SemicolonToken,
            BuildSemicolonTrailingTrivia(trailingComments, body.CloseBraceToken, baseIndentation, endOfLine));

        var useNewLineLayout = leadingComments.Count > 0 ||
                               headerComments.Exists(IsSingleLineComment) ||
                               (newExpression is ConditionalExpressionSyntax && ContainsLineBreak(newExpression));

        if (!useNewLineLayout)
        {
            var inlineDeclaration = CreateExpressionBodiedDeclaration(
                declaration,
                headerEndToken,
                BuildHeaderTrailingTrivia(headerComments, endOfLine: null),
                CreateArrowExpressionClause(SyntaxFactory.TriviaList(SyntaxFactory.Space), newExpression),
                semicolonToken);

            if (GetArrowLineLength(inlineDeclaration) <= maxLineLength)
            {
                return inlineDeclaration;
            }
        }

        var arrowIndentation = baseIndentation + GetIndentationUnit(baseIndentation);
        return CreateExpressionBodiedDeclaration(
            declaration,
            headerEndToken,
            BuildHeaderTrailingTrivia(headerComments, endOfLine),
            CreateArrowExpressionClause(BuildArrowLeadingTrivia(leadingComments, arrowIndentation, endOfLine), newExpression),
            semicolonToken);
    }

    private static SyntaxNode CreateExpressionBodiedDeclaration(
        SyntaxNode declaration,
        SyntaxToken headerEndToken,
        SyntaxTriviaList headerEndTrailingTrivia,
        ArrowExpressionClauseSyntax arrowExpression,
        SyntaxToken semicolonToken)
    {
        var updatedDeclaration = declaration.ReplaceToken(
            headerEndToken,
            headerEndToken.WithTrailingTrivia(headerEndTrailingTrivia));

        return updatedDeclaration switch
        {
            MethodDeclarationSyntax method => method
                .WithBody(null)
                .WithExpressionBody(arrowExpression)
                .WithSemicolonToken(semicolonToken),
            AccessorDeclarationSyntax accessor => accessor
                .WithBody(null)
                .WithExpressionBody(arrowExpression)
                .WithSemicolonToken(semicolonToken),
            _ => declaration,
        };
    }

    private static ArrowExpressionClauseSyntax CreateArrowExpressionClause(
        SyntaxTriviaList arrowLeadingTrivia,
        ExpressionSyntax expression)
        => SyntaxFactory.ArrowExpressionClause(
            SyntaxFactory.Token(
                arrowLeadingTrivia,
                SyntaxKind.EqualsGreaterThanToken,
                SyntaxFactory.TriviaList(SyntaxFactory.Space)),
            expression);

    private static int GetArrowLineLength(SyntaxNode declaration)
    {
        var expressionBody = declaration switch
        {
            MethodDeclarationSyntax method => method.ExpressionBody,
            AccessorDeclarationSyntax accessor => accessor.ExpressionBody,
            _ => null,
        };

        if (expressionBody is null)
        {
            return 0;
        }

        // The declaration is not part of a tree yet, so positions are relative to its full text.
        // Measure the line the same way as the analyzer: the whole line, without trailing whitespace.
        var text = declaration.ToFullString();
        var arrowPosition = expressionBody.ArrowToken.SpanStart - declaration.FullSpan.Start;

        var lineStart = text.LastIndexOfAny(LineBreakCharacters, arrowPosition) + 1;
        var lineEnd = text.IndexOfAny(LineBreakCharacters, arrowPosition);
        if (lineEnd < 0)
        {
            lineEnd = text.Length;
        }

        return text
            .Substring(lineStart, lineEnd - lineStart)
            .TrimEnd()
            .Length;
    }

    private static int GetMaxLineLength(
        Document document,
        SyntaxTree syntaxTree)
        => document.Project.AnalyzerOptions.AnalyzerConfigOptionsProvider
            .GetOptions(syntaxTree)
            .GetMaxLineLength(RuleIdentifierConstants.Style.ExpressionBody);

    private static async Task<Document> MoveArrowToNewLineAsync(
        Document document,
        SyntaxNode node,
        CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        if (root is null ||
            node is not ArrowExpressionClauseSyntax arrowExpression ||
            arrowExpression.Parent is not { } declaration ||
            declaration is not (MethodDeclarationSyntax or PropertyDeclarationSyntax or AccessorDeclarationSyntax))
        {
            return document;
        }

        var sourceText = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var endOfLine = await GetEndOfLineTriviaFromDocumentAsync(document, root, cancellationToken).ConfigureAwait(false);

        var newRoot = MoveArrowToNewLine(root, declaration, arrowExpression, sourceText, endOfLine);
        return document.WithSyntaxRoot(newRoot);
    }

    private static SyntaxNode MoveArrowToNewLine(
        SyntaxNode root,
        SyntaxNode declaration,
        ArrowExpressionClauseSyntax arrowExpression,
        SourceText sourceText,
        SyntaxTrivia endOfLine)
    {
        var arrowToken = arrowExpression.ArrowToken;
        var expression = arrowExpression.Expression;

        // The token before the arrow: ')' of the parameter list, the last token of a constraint
        // clause, the property identifier or the accessor keyword.
        var headerEndToken = arrowToken.GetPreviousToken();

        // Comments on the header line stay there; comments between the arrow and the expression
        // are placed on their own lines before the arrow.
        var headerComments = GetComments(headerEndToken.TrailingTrivia);
        var movedComments = GetComments(
            arrowToken.LeadingTrivia,
            arrowToken.TrailingTrivia,
            expression.GetLeadingTrivia());

        var baseIndentation = GetLineIndentation(sourceText, declaration.SpanStart);
        var indentationUnit = GetIndentationUnit(baseIndentation);
        var arrowIndentation = baseIndentation + indentationUnit;

        // Keep the continuation lines of a multi-line expression at the same position relative
        // to the line the expression starts on. When the expression started on the header line,
        // this indents the continuation lines one level deeper, below the moved arrow.
        var expressionLineIndentation = GetLineIndentation(sourceText, expression.SpanStart);
        var indentationDelta = GetIndentationWidth(arrowIndentation) - GetIndentationWidth(expressionLineIndentation);
        var newExpression = ShiftContinuationLines(
                expression,
                indentationDelta,
                useTabs: indentationUnit == TabIndentationUnit)
            .WithoutLeadingTrivia();

        var newArrowExpression = arrowExpression
            .WithArrowToken(arrowToken
                .WithLeadingTrivia(BuildArrowLeadingTrivia(movedComments, arrowIndentation, endOfLine))
                .WithTrailingTrivia(SyntaxFactory.Space))
            .WithExpression(newExpression);

        var newHeaderEndToken = headerEndToken.WithTrailingTrivia(BuildHeaderTrailingTrivia(headerComments, endOfLine));

        return root.ReplaceSyntax(
            nodes: [arrowExpression],
            computeReplacementNode: (_, _) => newArrowExpression,
            tokens: [headerEndToken],
            computeReplacementToken: (_, _) => newHeaderEndToken,
            trivia: [],
            computeReplacementTrivia: (_, trivia) => trivia);
    }

    private static List<SyntaxTrivia> GetComments(params SyntaxTriviaList[] triviaLists)
    {
        var comments = new List<SyntaxTrivia>();
        foreach (var triviaList in triviaLists)
        {
            foreach (var trivia in triviaList)
            {
                if (trivia.IsKind(SyntaxKind.SingleLineCommentTrivia) ||
                    trivia.IsKind(SyntaxKind.MultiLineCommentTrivia))
                {
                    comments.Add(trivia);
                }
                else if (trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) ||
                         trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia))
                {
                    // Documentation comments are structured trivia that include their line break;
                    // keep the text as a plain comment so the layout below controls the line breaks.
                    comments.Add(SyntaxFactory.Comment(trivia.ToFullString().TrimEnd()));
                }
            }
        }

        return comments;
    }

    private static bool IsSingleLineComment(SyntaxTrivia trivia)
        => trivia.IsKind(SyntaxKind.SingleLineCommentTrivia);

    private static SyntaxTriviaList BuildHeaderTrailingTrivia(
        List<SyntaxTrivia> headerComments,
        SyntaxTrivia? endOfLine)
    {
        var trivia = new List<SyntaxTrivia>();
        foreach (var comment in headerComments)
        {
            trivia.Add(SyntaxFactory.Space);
            trivia.Add(comment);
        }

        if (endOfLine.HasValue)
        {
            trivia.Add(endOfLine.Value);
        }

        return SyntaxFactory.TriviaList(trivia);
    }

    private static SyntaxTriviaList BuildArrowLeadingTrivia(
        List<SyntaxTrivia> comments,
        string arrowIndentation,
        SyntaxTrivia endOfLine)
    {
        var trivia = new List<SyntaxTrivia>();
        foreach (var comment in comments)
        {
            trivia.Add(SyntaxFactory.Whitespace(arrowIndentation));
            trivia.Add(comment);
            trivia.Add(endOfLine);
        }

        trivia.Add(SyntaxFactory.Whitespace(arrowIndentation));
        return SyntaxFactory.TriviaList(trivia);
    }

    private static SyntaxTriviaList BuildSemicolonTrailingTrivia(
        List<SyntaxTrivia> comments,
        SyntaxToken closeBraceToken,
        string baseIndentation,
        SyntaxTrivia endOfLine)
    {
        var trivia = new List<SyntaxTrivia>();
        var previousIsSingleLineComment = false;
        foreach (var comment in comments)
        {
            if (previousIsSingleLineComment)
            {
                // A single-line comment runs to the end of the line, so the next comment needs its own line.
                trivia.Add(endOfLine);
                trivia.Add(SyntaxFactory.Whitespace(baseIndentation));
            }
            else
            {
                trivia.Add(SyntaxFactory.Space);
            }

            trivia.Add(comment);
            previousIsSingleLineComment = IsSingleLineComment(comment);
        }

        // Keep the line break that followed the closing brace, so blank lines between members are preserved.
        var closeBraceEndOfLine = closeBraceToken.TrailingTrivia.FirstOrDefault(t => t.IsKind(SyntaxKind.EndOfLineTrivia));
        if (closeBraceEndOfLine != default)
        {
            trivia.Add(closeBraceEndOfLine);
        }
        else if (previousIsSingleLineComment)
        {
            // Never let a moved single-line comment swallow the code that follows on the same line.
            trivia.Add(endOfLine);
        }
        else if (closeBraceToken.TrailingTrivia.Any(t => t.IsKind(SyntaxKind.WhitespaceTrivia)))
        {
            trivia.Add(SyntaxFactory.Space);
        }

        return SyntaxFactory.TriviaList(trivia);
    }

    private static ExpressionSyntax ShiftContinuationLines(
        ExpressionSyntax expression,
        int indentationDelta,
        bool useTabs)
    {
        if (indentationDelta == 0)
        {
            return expression;
        }

        var firstToken = expression.GetFirstToken();
        var tokensToShift = expression
            .DescendantTokens()
            .Where(token => token != firstToken)
            .ToList();

        return expression.ReplaceTokens(
            tokensToShift,
            (original, _) => original.WithLeadingTrivia(
                ShiftLineIndentation(original, indentationDelta, useTabs)));
    }

    private static SyntaxTriviaList ShiftLineIndentation(
        SyntaxToken token,
        int indentationDelta,
        bool useTabs)
    {
        // Only the whitespace at the start of a line is changed; whitespace between tokens
        // on the same line, blank lines and the content of tokens (e.g. raw string literals) are kept.
        var atLineStart = token
            .GetPreviousToken()
            .TrailingTrivia
            .Any(t => t.IsKind(SyntaxKind.EndOfLineTrivia));

        var trivia = new List<SyntaxTrivia>();
        foreach (var leadingTrivia in token.LeadingTrivia)
        {
            if (atLineStart && leadingTrivia.IsKind(SyntaxKind.WhitespaceTrivia))
            {
                AddIndentation(trivia, GetIndentationWidth(leadingTrivia.ToString()) + indentationDelta, useTabs);
                atLineStart = false;
                continue;
            }

            if (atLineStart && !leadingTrivia.IsKind(SyntaxKind.EndOfLineTrivia))
            {
                AddIndentation(trivia, indentationDelta, useTabs);
            }

            trivia.Add(leadingTrivia);
            atLineStart = leadingTrivia.IsKind(SyntaxKind.EndOfLineTrivia);
        }

        if (atLineStart)
        {
            AddIndentation(trivia, indentationDelta, useTabs);
        }

        return SyntaxFactory.TriviaList(trivia);
    }

    private static void AddIndentation(
        List<SyntaxTrivia> trivia,
        int width,
        bool useTabs)
    {
        if (width <= 0)
        {
            return;
        }

        var indentation = useTabs
            ? new string('\t', width / Constants.TabSpaces) + new string(' ', width % Constants.TabSpaces)
            : new string(' ', width);

        trivia.Add(SyntaxFactory.Whitespace(indentation));
    }

    private static int GetIndentationWidth(string indentation)
    {
        var width = 0;
        foreach (var ch in indentation)
        {
            width += ch == '\t'
                ? Constants.TabSpaces
                : 1;
        }

        return width;
    }

    private static string GetIndentationUnit(string baseIndentation)
        => baseIndentation.IndexOf('\t') >= 0
            ? TabIndentationUnit
            : SpaceIndentationUnit;

    private static string GetLineIndentation(
        SourceText sourceText,
        int position)
    {
        var lineText = sourceText.Lines
            .GetLineFromPosition(position)
            .ToString();

        var length = 0;
        while (length < lineText.Length &&
               (lineText[length] == ' ' || lineText[length] == '\t'))
        {
            length++;
        }

        return lineText.Substring(0, length);
    }

    private static bool ContainsLineBreak(SyntaxNode node)
        => node.ToString().IndexOfAny(LineBreakCharacters) >= 0;

    private static async Task<SyntaxTrivia> GetEndOfLineTriviaFromDocumentAsync(
        Document document,
        SyntaxNode root,
        CancellationToken cancellationToken)
    {
        // Try to read the end_of_line setting from EditorConfig
        var syntaxTree = await document.GetSyntaxTreeAsync(cancellationToken).ConfigureAwait(false);
        if (syntaxTree is not null)
        {
            var options = document.Project.AnalyzerOptions.AnalyzerConfigOptionsProvider.GetOptions(syntaxTree);
            if (options.TryGetValue("end_of_line", out var endOfLineValue))
            {
                return endOfLineValue switch
                {
                    "crlf" => SyntaxFactory.CarriageReturnLineFeed,
                    "lf" => SyntaxFactory.LineFeed,
                    "cr" => SyntaxFactory.CarriageReturn,
                    _ => SyntaxFactory.LineFeed,
                };
            }
        }

        // Fallback: check the source text for line endings
        var sourceText = await root.SyntaxTree.GetTextAsync(cancellationToken).ConfigureAwait(false);
        foreach (var line in sourceText.Lines)
        {
            if (line.EndIncludingLineBreak > line.End)
            {
                var lineBreakText = sourceText.ToString(new TextSpan(line.End, line.EndIncludingLineBreak - line.End));
                return lineBreakText == "\r\n"
                    ? SyntaxFactory.CarriageReturnLineFeed
                    : SyntaxFactory.LineFeed;
            }
        }

        // Default to LF if we can't detect
        return SyntaxFactory.LineFeed;
    }
}