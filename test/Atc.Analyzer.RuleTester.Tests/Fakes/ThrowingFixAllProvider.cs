namespace Atc.Analyzer.RuleTester.Tests.Fakes;

/// <summary>
/// A Fix All provider that throws.
/// </summary>
internal sealed class ThrowingFixAllProvider : FixAllProvider
{
    public override Task<CodeAction?> GetFixAsync(FixAllContext fixAllContext)
        => throw new InvalidOperationException("Broken Fix All");
}