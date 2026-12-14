namespace Atc.Analyzer.RuleTester.Tests.Fakes;

/// <summary>
/// Throws its own <see cref="OperationCanceledException"/>, while the run is not canceled.
/// </summary>
internal sealed class CancelingFix : FakeFixProvider
{
    protected override CodeAction CreateAction(
        Document document,
        SyntaxToken identifier)
        => DocumentAction(_ => throw new OperationCanceledException("The fix gave up"));
}