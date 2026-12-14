namespace Atc.Analyzer.RuleTester.Tests.Fakes;

/// <summary>
/// Offers a fix whose action throws.
/// </summary>
internal sealed class ThrowingFix : FakeFixProvider
{
    protected override CodeAction CreateAction(
        Document document,
        SyntaxToken identifier)
        => DocumentAction(_ => throw new InvalidOperationException("Broken fix"));
}