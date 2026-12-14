namespace Atc.Analyzer.RuleTester.Tests.Fakes;

/// <summary>
/// A test code fix for TST001 (<see cref="BadClassAnalyzer"/>) that works on the reported class identifier.
/// </summary>
internal abstract class FakeFixProvider : CodeFixProvider
{
    public override ImmutableArray<string> FixableDiagnosticIds => [BadClassAnalyzer.RuleId];

    /// <summary>
    /// Gets the Fix All provider; the batch fixer unless a test sets another.
    /// </summary>
    public FixAllProvider? FixAll { get; init; } = WellKnownFixAllProviders.BatchFixer;

    public override FixAllProvider? GetFixAllProvider()
        => FixAll;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        if (root is null)
        {
            return;
        }

        var identifier = root.FindToken(context.Diagnostics[0].Location.SourceSpan.Start);
        var action = CreateAction(context.Document, identifier);
        if (action is not null)
        {
            context.RegisterCodeFix(action, context.Diagnostics);
        }
    }

    protected static CodeAction DocumentAction(Func<CancellationToken, Task<Document>> createChangedDocument)
        => CodeAction.Create("Fake fix", createChangedDocument, equivalenceKey: "FakeFix");

    protected static string GoodName(SyntaxToken identifier)
        => "Good" + identifier.ValueText[3..];

    protected static async Task<Document> ChangeTextAsync(
        Document document,
        CancellationToken cancellationToken,
        params TextChange[] changes)
    {
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        return document.WithText(text.WithChanges(changes));
    }

    protected abstract CodeAction? CreateAction(
        Document document,
        SyntaxToken identifier);
}