namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// The hits and rule errors of a run.
/// </summary>
/// <param name="Hits">The hits, sorted by rule id, relative path, line and column.</param>
/// <param name="Errors">The distinct rule errors, sorted by rule id and message.</param>
internal sealed record RuleRunResult(
    ImmutableArray<RuleHit> Hits,
    ImmutableArray<RuleError> Errors);