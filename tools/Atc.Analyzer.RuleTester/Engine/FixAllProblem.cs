namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// A problem found when the Fix All of a rule was run on a document.
/// </summary>
/// <param name="RuleId">The rule id.</param>
/// <param name="RelativePath">The path of the document, relative to the scanned folder.</param>
/// <param name="Outcome">The problem: <see cref="FixCheckOutcome.Exception"/>, <see cref="FixCheckOutcome.BrokenCode"/> or <see cref="FixCheckOutcome.NotResolved"/>.</param>
/// <param name="Detail">What went wrong.</param>
internal sealed record FixAllProblem(
    string RuleId,
    string RelativePath,
    FixCheckOutcome Outcome,
    string Detail);