namespace Atc.Analyzer.Rules.Style;

/// <summary>
/// Code fix provider that adds or removes blank lines between consecutive code blocks.
/// </summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(BlankLineBetweenCodeBlocksCodeFixProvider))]
[Shared]
public sealed class BlankLineBetweenCodeBlocksCodeFixProvider : CodeFixProvider
{
    private const string AddBlankLineTitle = "Add blank line between code blocks";
    private const string RemoveExtraBlankLinesTitle = "Remove extra blank lines";

    public override ImmutableArray<string> FixableDiagnosticIds
        => [RuleIdentifierConstants.Style.BlankLineBetweenCodeBlocks];

    public override FixAllProvider GetFixAllProvider()
        => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var root = await context.Document
            .GetSyntaxRootAsync(context.CancellationToken)
            .ConfigureAwait(false);

        if (root is null)
        {
            return;
        }

        var diagnostic = context.Diagnostics.First();
        var diagnosticSpan = diagnostic.Location.SourceSpan;

        // Find the statement identified by the diagnostic (the second statement in the pair)
        var node = root.FindNode(diagnosticSpan);
        if (node is not StatementSyntax secondStatement)
        {
            return;
        }

        // Get the statements of the parent block or switch case section
        var statements = secondStatement.Parent switch
        {
            BlockSyntax block => block.Statements,
            SwitchSectionSyntax switchSection => switchSection.Statements,
            _ => default,
        };

        // Find the index of this statement - ensure this is not the first statement
        var index = statements.IndexOf(secondStatement);
        if (index <= 0)
        {
            return;
        }

        // Determine which fix to offer based on the diagnostic message
        var isMissingBlankLine = diagnostic
            .GetMessage(CultureInfo.InvariantCulture)
            .Contains("Add a blank line", StringComparison.Ordinal);

        var title = isMissingBlankLine ? AddBlankLineTitle : RemoveExtraBlankLinesTitle;

        context.RegisterCodeFix(
            CodeAction.Create(
                title: title,
                createChangedDocument: c => FixBlankLinesAsync(
                    context.Document,
                    secondStatement,
                    c),
                equivalenceKey: nameof(BlankLineBetweenCodeBlocksCodeFixProvider)),
            context.Diagnostics);
    }

    private static async Task<Document> FixBlankLinesAsync(
        Document document,
        StatementSyntax secondStatement,
        CancellationToken cancellationToken)
    {
        var root = await document
            .GetSyntaxRootAsync(cancellationToken)
            .ConfigureAwait(false);

        if (root is null)
        {
            return document;
        }

        // Detect end-of-line style from the document
        var endOfLine = root.SyntaxTree.GetEndOfLineTrivia();

        var previousToken = secondStatement
            .GetFirstToken()
            .GetPreviousToken();

        if (!EndsWithEndOfLine(previousToken.TrailingTrivia))
        {
            // Both code blocks are on the same line: break the line and add the blank line
            return document.WithSyntaxRoot(
                SplitLine(root, previousToken, secondStatement, endOfLine));
        }

        // Leave exactly one blank line above the block: after any closing directives (#endif, #endregion, ...),
        // which belong to the code above, and before the block's own comments and directives.
        // Comments, directives, inactive code and indentation are kept as written.
        var newLeadingTrivia = BlankLineAroundCodeBlockAnalyzer.WithSingleBlankLineAbove(
            secondStatement.GetLeadingTrivia(),
            endOfLine);

        var newRoot = root.ReplaceNode(
            secondStatement,
            secondStatement.WithLeadingTrivia(newLeadingTrivia));

        return document.WithSyntaxRoot(newRoot);
    }

    private static bool EndsWithEndOfLine(SyntaxTriviaList trivia)
        => trivia.Count > 0 &&
           trivia[trivia.Count - 1].IsKind(SyntaxKind.EndOfLineTrivia);

    private static SyntaxNode SplitLine(
        SyntaxNode root,
        SyntaxToken previousToken,
        StatementSyntax secondStatement,
        SyntaxTrivia endOfLine)
    {
        // Drop the whitespace before the line break and indent the second block like the line it came from
        var trailingTrivia = previousToken.TrailingTrivia;
        while (trailingTrivia.Count > 0 &&
               trailingTrivia[trailingTrivia.Count - 1].IsKind(SyntaxKind.WhitespaceTrivia))
        {
            trailingTrivia = trailingTrivia.RemoveAt(trailingTrivia.Count - 1);
        }

        var line = root.SyntaxTree
            .GetText()
            .Lines
            .GetLineFromPosition(secondStatement.SpanStart)
            .ToString();

        var indentation = line.Substring(0, line.Length - line.TrimStart().Length);

        return root.ReplaceSyntax(
            nodes: [secondStatement],
            computeReplacementNode: (_, rewritten) => rewritten.WithLeadingTrivia(
                SyntaxFactory
                    .TriviaList(endOfLine, SyntaxFactory.Whitespace(indentation))
                    .AddRange(rewritten.GetLeadingTrivia())),
            tokens: [previousToken],
            computeReplacementToken: (_, rewritten) => rewritten.WithTrailingTrivia(trailingTrivia.Add(endOfLine)),
            trivia: null,
            computeReplacementTrivia: null);
    }
}