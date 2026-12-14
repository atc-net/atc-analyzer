namespace Atc.Analyzer.RuleTester.Tests.Fakes;

/// <summary>
/// A Fix All provider that fixes only the first diagnostic of the document.
/// </summary>
internal sealed class FirstOnlyFixAllProvider : FixAllProvider
{
    public override async Task<CodeAction?> GetFixAsync(FixAllContext fixAllContext)
    {
        if (fixAllContext.Document is not { } document)
        {
            return null;
        }

        var diagnostics = await fixAllContext.GetDocumentDiagnosticsAsync(document).ConfigureAwait(false);
        var first = diagnostics.OrderBy(diagnostic => diagnostic.Location.SourceSpan.Start).FirstOrDefault();
        if (first is null)
        {
            return null;
        }

        var actions = new List<CodeAction>();
        await fixAllContext.CodeFixProvider
            .RegisterCodeFixesAsync(new CodeFixContext(document, first, (action, _) => actions.Add(action), fixAllContext.CancellationToken))
            .ConfigureAwait(false);

        return actions.FirstOrDefault();
    }
}