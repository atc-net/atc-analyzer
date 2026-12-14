namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// Collects the exceptions analyzers throw, and describes them as rule errors: one per analyzer and exception, with a
/// count, the first place in the code, and where in the analyzer it threw.
/// </summary>
/// <param name="catalog">The rules that run, which give the rule ids of an analyzer.</param>
/// <param name="rootPath">The scanned folder, which places are relative to.</param>
internal sealed class AnalyzerFailures(
    RuleCatalog catalog,
    string rootPath)
{
    // Roslyn describes the analyzed node in the exception context: "SyntaxTree: <path>" and
    // "SyntaxNode: <text> [<type>]@[<span>) (<line>,<column>)-(<line>,<column>)", with 0-based positions
    private static readonly Regex TreePattern = new(
        @"^SyntaxTree: (?<path>.+?)\s*$",
        RegexOptions.Multiline | RegexOptions.ExplicitCapture | RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    private static readonly Regex NodePattern = new(
        @"^SyntaxNode: .*\((?<line>\d+),(?<column>\d+)\)-\(\d+,\d+\)\s*$",
        RegexOptions.Multiline | RegexOptions.ExplicitCapture | RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    private readonly ConcurrentBag<Failure> failures = [];

    /// <summary>
    /// Describes an exception of an analyzer in one line.
    /// </summary>
    /// <param name="exception">The exception.</param>
    /// <param name="analyzer">The analyzer that threw.</param>
    /// <param name="where">Words after the exception type, such as " on the fixed code", or empty.</param>
    /// <returns>The description.</returns>
    public static string Describe(
        Exception exception,
        DiagnosticAnalyzer analyzer,
        string where = "")
    {
        ArgumentNullException.ThrowIfNull(exception);
        ArgumentNullException.ThrowIfNull(analyzer);

        return $"{analyzer.GetType().Name} threw {exception.GetType().Name}{where}: {exception.Message}";
    }

    /// <summary>
    /// Adds an exception; the signature of <see cref="CompilationWithAnalyzersOptions"/>' exception callback.
    /// </summary>
    /// <param name="exception">The exception.</param>
    /// <param name="analyzer">The analyzer that threw.</param>
    /// <param name="diagnostic">Roslyn's diagnostic for the exception, which describes the analyzed node.</param>
    public void Add(
        Exception exception,
        DiagnosticAnalyzer analyzer,
        Diagnostic diagnostic)
    {
        ArgumentNullException.ThrowIfNull(exception);
        ArgumentNullException.ThrowIfNull(analyzer);
        ArgumentNullException.ThrowIfNull(diagnostic);

        var ruleIds = analyzer.SupportedDiagnostics
            .Select(rule => rule.Id)
            .Where(ruleId => catalog.Rules.Any(rule => rule.Id == ruleId))
            .Distinct(StringComparer.Ordinal);

        failures.Add(new Failure(
            string.Join(", ", ruleIds),
            Describe(exception, analyzer),
            GetPlace(diagnostic),
            GetStackFrame(exception)));
    }

    /// <summary>
    /// Gets the rule errors: one per rule and description.
    /// </summary>
    /// <returns>The rule errors.</returns>
    public IEnumerable<RuleError> GetRuleErrors()
        => failures
            .GroupBy(failure => (failure.RuleIds, failure.Description))
            .Select(group =>
            {
                // The first place in path and line order, so the report is the same on every run
                var first = group
                    .OrderBy(failure => failure.Place is null)
                    .ThenBy(failure => failure.Place?.Path, StringComparer.Ordinal)
                    .ThenBy(failure => failure.Place?.Line)
                    .ThenBy(failure => failure.Place?.Column)
                    .ThenBy(failure => failure.StackFrame, StringComparer.Ordinal)
                    .First();

                var count = group.Count();
                var times = count == 1 ? "1 time" : $"{count} times";
                var place = first.Place is { } at
                    ? $", first at {at.Path}:{at.Line}:{at.Column}"
                    : string.Empty;

                return new RuleError(group.Key.RuleIds, $"{group.Key.Description} - {times}{place}", first.StackFrame);
            });

    private static string? GetStackFrame(Exception exception)
        => exception.StackTrace?
            .Split('\n')
            .Select(line => line.Trim())
            .FirstOrDefault(line => line.Length > 0);

    private Place? GetPlace(Diagnostic diagnostic)
    {
        var context = diagnostic.GetMessage(CultureInfo.InvariantCulture) + "\n" +
                      diagnostic.Descriptor.Description.ToString(CultureInfo.InvariantCulture);

        var tree = TreePattern.Match(context);
        var node = NodePattern.Match(context);
        if (!tree.Success || !node.Success)
        {
            return null;
        }

        return new Place(
            Path.GetRelativePath(rootPath, tree.Groups["path"].Value),
            int.Parse(node.Groups["line"].Value, CultureInfo.InvariantCulture) + 1,
            int.Parse(node.Groups["column"].Value, CultureInfo.InvariantCulture) + 1);
    }

    private sealed record Place(
        string Path,
        int Line,
        int Column);

    private sealed record Failure(
        string RuleIds,
        string Description,
        Place? Place,
        string? StackFrame);
}