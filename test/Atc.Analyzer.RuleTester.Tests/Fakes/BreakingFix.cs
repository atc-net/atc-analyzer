namespace Atc.Analyzer.RuleTester.Tests.Fakes;

/// <summary>
/// Inserts a "{" after the identifier, which breaks the code.
/// </summary>
internal sealed class BreakingFix : FakeFixProvider
{
    protected override CodeAction CreateAction(
        Document document,
        SyntaxToken identifier)
        => DocumentAction(cancellationToken => ChangeTextAsync(
            document,
            cancellationToken,
            new TextChange(new TextSpan(identifier.Span.End, 0), " {")));
}