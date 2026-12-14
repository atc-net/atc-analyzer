namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// The checked hits of a rule whose fix had the same kind of problem.
/// </summary>
/// <param name="Outcome">The problem: <see cref="FixCheckOutcome.Exception"/>, <see cref="FixCheckOutcome.BrokenCode"/> or <see cref="FixCheckOutcome.NotResolved"/>.</param>
/// <param name="Count">The number of checked hits with this problem.</param>
/// <param name="Examples">Some of them, one per shape first.</param>
internal sealed record FixProblemGroup(
    FixCheckOutcome Outcome,
    int Count,
    ImmutableArray<CheckedHit> Examples);