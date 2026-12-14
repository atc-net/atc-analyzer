namespace Atc.Analyzer.RuleTester.Tests.Fakes;

/// <summary>
/// Appends "Again" to the identifier, so the rule still reports.
/// </summary>
internal sealed class KeepingFix : FakeFixProvider
{
    protected override CodeAction CreateAction(
        Document document,
        SyntaxToken identifier)
        => DocumentAction(cancellationToken => ChangeTextAsync(
            document,
            cancellationToken,
            new TextChange(new TextSpan(identifier.Span.End, 0), "Again")));
}