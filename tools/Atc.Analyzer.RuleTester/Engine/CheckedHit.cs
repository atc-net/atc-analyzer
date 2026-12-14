namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// A hit whose code fix was checked.
/// </summary>
/// <param name="Hit">The hit.</param>
/// <param name="Result">The result of the check.</param>
internal sealed record CheckedHit(
    RuleHit Hit,
    FixCheckResult Result);