namespace Atc.Analyzer.RuleTester.Tests.Fakes;

/// <summary>
/// Rewrites the whole reported invocation <c>Call(Call(1))</c> to <c>Done(Call(2))</c>: the outer hit is fixed, and the
/// change also covers the nested hit, which stays.
/// </summary>
internal sealed class RewriteCallFix : FakeFixProvider
{
    public override ImmutableArray<string> FixableDiagnosticIds => [CallAnalyzer.RuleId];

    protected override CodeAction CreateAction(
        Document document,
        SyntaxToken identifier)
        => DocumentAction(async cancellationToken =>
        {
            var invocation = identifier.Parent?.Parent;
            if (invocation is null)
            {
                return document;
            }

            var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
            var original = text.ToString(invocation.Span);
            var rewritten = "Done" + original[4..].Replace("1", "2", StringComparison.Ordinal);
            return document.WithText(text.WithChanges(new TextChange(invocation.Span, rewritten)));
        });
}