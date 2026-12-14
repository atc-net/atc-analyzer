namespace Atc.Analyzer.RuleTester.Tests.Fakes;

/// <summary>
/// Offers no fix.
/// </summary>
internal sealed class NoActionFix : FakeFixProvider
{
    protected override CodeAction? CreateAction(
        Document document,
        SyntaxToken identifier)
        => null;
}