namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// The results of one rule.
/// </summary>
/// <param name="RuleId">The rule id.</param>
/// <param name="Title">The rule title.</param>
/// <param name="HasFix">Whether the rule has a code fix.</param>
/// <param name="HitCount">The number of hits.</param>
/// <param name="UncertainCount">The number of hits where the compiler could not resolve a name in the reported code.</param>
/// <param name="FileCount">The number of files with hits.</param>
/// <param name="Shapes">The shapes shown, the most common first.</param>
/// <param name="OmittedShapeCount">The number of shapes left out.</param>
/// <param name="OmittedShapeHitCount">The number of hits of the shapes left out.</param>
/// <param name="CheckedHits">The hits whose fixes were checked, in sorted order.</param>
/// <param name="FixProblems">The fix problems, grouped by kind.</param>
/// <param name="FixAllProblems">The problems of Fix All, by document.</param>
internal sealed record RuleReport(
    string RuleId,
    string Title,
    bool HasFix,
    int HitCount,
    int UncertainCount,
    int FileCount,
    ImmutableArray<ShapeGroup> Shapes,
    int OmittedShapeCount,
    int OmittedShapeHitCount,
    ImmutableArray<CheckedHit> CheckedHits,
    ImmutableArray<FixProblemGroup> FixProblems,
    ImmutableArray<FixAllProblem> FixAllProblems)
{
    /// <summary>
    /// Gets the number of hits whose fixes were checked.
    /// </summary>
    public int FixesChecked => CheckedHits.Length;

    /// <summary>
    /// Gets the number of fix problems, Fix All problems included.
    /// </summary>
    public int FixProblemCount => FixProblems.Sum(group => group.Count) + FixAllProblems.Length;
}