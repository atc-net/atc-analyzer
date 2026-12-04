namespace Atc.Analyzer.Rules.Style;

/// <summary>
/// Code fix provider that inserts a blank line between a code block and an adjacent statement.
/// </summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(BlankLineAroundCodeBlockCodeFixProvider))]
[Shared]
public sealed class BlankLineAroundCodeBlockCodeFixProvider : CodeFixProvider
{
    private const string Title = "Add blank line";

    public override ImmutableArray<string> FixableDiagnosticIds
        => [RuleIdentifierConstants.Style.BlankLineAroundCodeBlock];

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

        // The diagnostic is reported on the second statement of the pair
        if (root.FindNode(diagnostic.Location.SourceSpan) is not StatementSyntax statement)
        {
            return;
        }

        context.RegisterCodeFix(
            CodeAction.Create(
                title: Title,
                createChangedDocument: c => AddBlankLineAsync(
                    context.Document,
                    statement,
                    c),
                equivalenceKey: nameof(BlankLineAroundCodeBlockCodeFixProvider)),
            diagnostic);
    }

    private static async Task<Document> AddBlankLineAsync(
        Document document,
        StatementSyntax statement,
        CancellationToken cancellationToken)
    {
        var root = await document
            .GetSyntaxRootAsync(cancellationToken)
            .ConfigureAwait(false);

        if (root is null)
        {
            return document;
        }

        // The previous statement's trailing trivia (or a closing directive such as #endif, which
        // belongs to the code above) already ends the line, so inserting one end-of-line there
        // produces exactly one blank line and keeps comments and directives intact.
        var newStatement = statement.WithLeadingTrivia(
            BlankLineAroundCodeBlockAnalyzer.WithSingleBlankLineAbove(
                statement.GetLeadingTrivia(),
                root.SyntaxTree.GetEndOfLineTrivia()));

        return document.WithSyntaxRoot(root.ReplaceNode(statement, newStatement));
    }
}