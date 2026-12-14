namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// What the rule tester runs, and how much of it the report shows.
/// </summary>
/// <param name="Folder">The folder to test.</param>
/// <param name="RuleIds">The rules to run; empty runs every rule.</param>
/// <param name="ShowFixes">Whether code fixes are checked and previewed.</param>
/// <param name="Examples">The number of examples shown per shape.</param>
/// <param name="MaxShapes">The number of shapes shown per rule; <c>0</c> shows all.</param>
/// <param name="MaxFixChecks">The number of fix checks per rule, besides the shown examples; <c>0</c> checks every hit.</param>
internal sealed record RuleTesterOptions(
    string Folder,
    ImmutableArray<string> RuleIds,
    bool ShowFixes,
    int Examples,
    int MaxShapes,
    int MaxFixChecks);