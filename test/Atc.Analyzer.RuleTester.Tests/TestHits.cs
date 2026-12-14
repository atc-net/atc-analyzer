namespace Atc.Analyzer.RuleTester.Tests;

/// <summary>
/// Creates rule hits for tests that do not run rules.
/// </summary>
internal static class TestHits
{
    private static readonly DiagnosticDescriptor Rule = new(
        "TST100",
        "Test",
        "Test hit",
        "Test",
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    /// <summary>
    /// Creates a hit.
    /// </summary>
    /// <param name="relativePath">The relative path of the file.</param>
    /// <param name="line">The 1-based line.</param>
    /// <param name="reportedText">The reported text.</param>
    /// <param name="isUncertain">Whether the hit is uncertain.</param>
    /// <returns>The hit.</returns>
    public static RuleHit Create(
        string relativePath,
        int line,
        string reportedText = "// Gets the total.",
        bool isUncertain = false)
        => new(
            Rule.Id,
            relativePath,
            line,
            5,
            "Test hit",
            reportedText,
            "    " + reportedText.Split('\n')[0],
            4,
            reportedText.Split('\n')[0].Length,
            isUncertain,
            DocumentId.CreateNewId(ProjectId.CreateNewId()),
            Diagnostic.Create(Rule, Location.None));

    /// <summary>
    /// Creates hits in a file, one per line from 1.
    /// </summary>
    /// <param name="relativePath">The relative path of the file.</param>
    /// <param name="count">The number of hits.</param>
    /// <returns>The hits.</returns>
    public static List<RuleHit> CreateMany(
        string relativePath,
        int count)
        => Enumerable
            .Range(1, count)
            .Select(line => Create(relativePath, line))
            .ToList();
}