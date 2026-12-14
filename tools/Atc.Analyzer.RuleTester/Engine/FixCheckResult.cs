namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// The result of checking the code fix of a hit.
/// </summary>
/// <param name="Outcome">The outcome.</param>
/// <param name="Detail">What went wrong, or <c>null</c>.</param>
/// <param name="Preview">The changed documents.</param>
/// <param name="TriggeredRuleIds">The other rules that now report inside the changed text, sorted.</param>
internal sealed record FixCheckResult(
    FixCheckOutcome Outcome,
    string? Detail,
    ImmutableArray<FixPreviewDocument> Preview,
    ImmutableArray<string> TriggeredRuleIds)
{
    /// <summary>
    /// Creates a result without changes.
    /// </summary>
    /// <param name="outcome">The outcome.</param>
    /// <param name="detail">What went wrong.</param>
    /// <returns>The result.</returns>
    public static FixCheckResult WithoutChanges(
        FixCheckOutcome outcome,
        string detail)
        => new(outcome, detail, Preview: [], TriggeredRuleIds: []);
}