namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// The results of a run of the rule tester.
/// </summary>
/// <param name="Folder">The full path of the tested folder.</param>
/// <param name="ProjectCount">The number of projects, the group of files without a project included.</param>
/// <param name="FileCount">The number of source files.</param>
/// <param name="RuleIds">The ids of the rules that ran.</param>
/// <param name="ShowFixes">Whether code fixes were checked.</param>
/// <param name="Duration">How long the run took.</param>
/// <param name="Rules">The results of every rule that ran, also those without hits, sorted by id.</param>
/// <param name="RuleErrors">The exceptions the rules threw.</param>
internal sealed record RuleTestReport(
    string Folder,
    int ProjectCount,
    int FileCount,
    ImmutableArray<string> RuleIds,
    bool ShowFixes,
    TimeSpan Duration,
    ImmutableArray<RuleReport> Rules,
    ImmutableArray<RuleError> RuleErrors);