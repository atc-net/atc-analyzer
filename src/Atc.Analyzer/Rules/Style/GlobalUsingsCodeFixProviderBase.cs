namespace Atc.Analyzer.Rules.Style;

/// <summary>
/// Base class for code fix providers that move using directives to GlobalUsings.cs.
/// </summary>
public abstract class GlobalUsingsCodeFixProviderBase : CodeFixProvider
{
    protected abstract string FixableDiagnosticId { get; }

    protected abstract string ProviderName { get; }

    public override ImmutableArray<string> FixableDiagnosticIds
        => [FixableDiagnosticId];

    public override FixAllProvider GetFixAllProvider()
        => GlobalUsingsFixAllProvider.Instance;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        if (root is null)
        {
            return;
        }

        var diagnostic = context.Diagnostics.First();
        var diagnosticSpan = diagnostic.Location.SourceSpan;
        var node = root.FindNode(diagnosticSpan);

        if (node is not UsingDirectiveSyntax usingDirective)
        {
            return;
        }

        var document = context.Document;

        // No fix when GlobalUsings.cs cannot import the namespace without making it conditional
        if (!await GlobalUsingsCodeFixEngine
                .CanMoveAsync(document, usingDirective, context.CancellationToken)
                .ConfigureAwait(false))
        {
            return;
        }

        context.RegisterCodeFix(
            CodeAction.Create(
                title: GlobalUsingsCodeFixEngine.Title,
                createChangedSolution: c => GlobalUsingsCodeFixEngine.MoveToGlobalUsingsAsync(
                    document.Project.Solution,
                    [(document.Id, diagnosticSpan)],
                    c),
                equivalenceKey: ProviderName),
            diagnostic);
    }
}