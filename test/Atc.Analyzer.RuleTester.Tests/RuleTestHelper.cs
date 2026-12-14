namespace Atc.Analyzer.RuleTester.Tests;

/// <summary>
/// Shared steps of the engine tests.
/// </summary>
internal static class RuleTestHelper
{
    /// <summary>
    /// Gets the catalog of the real ATC rules and fixes.
    /// </summary>
    public static RuleCatalog AtcCatalog { get; } = RuleCatalog.FromAssembly(typeof(UseXmlDocumentationCommentAnalyzer).Assembly);

    /// <summary>
    /// Scans the folder, builds its solution and runs the rules of the catalog.
    /// </summary>
    /// <param name="workspace">The workspace to build the solution in.</param>
    /// <param name="folder">The folder to scan.</param>
    /// <param name="catalog">The rules to run.</param>
    /// <returns>The solution and the result of the run.</returns>
    public static async Task<(Solution Solution, RuleRunResult Result)> RunAsync(
        AdhocWorkspace workspace,
        TempFolder folder,
        RuleCatalog catalog)
    {
        var scanned = FolderScanner.Scan(folder.Path);
        var solution = WorkspaceBuilder.Build(workspace, scanned);
        var result = await new RuleRunner(catalog).RunAsync(solution, scanned.RootPath, TestContext.Current.CancellationToken);
        return (solution, result);
    }
}