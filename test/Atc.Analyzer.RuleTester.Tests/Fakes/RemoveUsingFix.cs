namespace Atc.Analyzer.RuleTester.Tests.Fakes;

/// <summary>
/// Deletes the reported using directive (TST004), line and all, so the next using directive starts where it was.
/// </summary>
internal sealed class RemoveUsingFix : FakeFixProvider
{
    public override ImmutableArray<string> FixableDiagnosticIds => [UsingDirectiveAnalyzer.RuleId];

    protected override CodeAction CreateAction(
        Document document,
        SyntaxToken identifier)
        => DocumentAction(async cancellationToken =>
        {
            var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
            var line = text.Lines.GetLineFromPosition(identifier.SpanStart);
            return document.WithText(text.WithChanges(new TextChange(line.SpanIncludingLineBreak, string.Empty)));
        });
}