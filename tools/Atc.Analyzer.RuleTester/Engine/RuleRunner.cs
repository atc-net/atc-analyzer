namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// Runs the rules of a catalog on every project of a solution.
/// </summary>
/// <param name="catalog">The rules to run.</param>
internal sealed class RuleRunner(RuleCatalog catalog)
{
    // Compiler errors for names or members that cannot be resolved
    private static readonly ImmutableHashSet<string> UncertainErrorIds = ImmutableHashSet.Create(
        StringComparer.Ordinal,
        "CS0103",
        "CS0117",
        "CS0234",
        "CS0246",
        "CS0400",
        "CS0426",
        "CS1061");

    /// <summary>
    /// Runs the rules.
    /// </summary>
    /// <param name="solution">The solution to analyze.</param>
    /// <param name="rootPath">The scanned folder, which hit paths are relative to.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The hits and the rule errors.</returns>
    public async Task<RuleRunResult> RunAsync(
        Solution solution,
        string rootPath,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(solution);
        ArgumentNullException.ThrowIfNull(rootPath);

        var hits = new List<RuleHit>();
        var failures = new AnalyzerFailures(catalog, rootPath);

        // One project at a time, so the report is the same on every run: projects share the compilations they reference,
        // and binding those from several threads at once changed which hits had unresolved names. The analyzers still run
        // concurrently inside each project
        if (!catalog.Analyzers.IsEmpty)
        {
            foreach (var project in solution.Projects)
            {
                hits.AddRange(await RunProjectAsync(project, rootPath, failures, cancellationToken).ConfigureAwait(false));
            }
        }

        var sortedHits = hits
            .OrderBy(hit => hit.RuleId, StringComparer.Ordinal)
            .ThenBy(hit => hit.RelativePath, StringComparer.Ordinal)
            .ThenBy(hit => hit.Line)
            .ThenBy(hit => hit.Column)
            .ToList();

        var errors = failures.GetRuleErrors().ToList();
        var distinctHits = RemoveDuplicates(sortedHits, errors);

        return new RuleRunResult(
            distinctHits,
            errors
                .OrderBy(error => error.RuleId, StringComparer.Ordinal)
                .ThenBy(error => error.Message, StringComparer.Ordinal)
                .ToImmutableArray());
    }

    // A rule that reports the same diagnostic twice is a rule bug: keep one hit, and report the duplicates as an error
    private static ImmutableArray<RuleHit> RemoveDuplicates(
        List<RuleHit> sortedHits,
        List<RuleError> errors)
    {
        var distinctHits = ImmutableArray.CreateBuilder<RuleHit>(sortedHits.Count);
        foreach (var rule in sortedHits.GroupBy(hit => hit.RuleId, StringComparer.Ordinal))
        {
            var duplicateCount = 0;
            RuleHit? firstDuplicate = null;
            foreach (var group in rule.GroupBy(hit => (hit.DocumentId, hit.Diagnostic.Location.SourceSpan, hit.Message)))
            {
                distinctHits.Add(group.First());
                var extra = group.Count() - 1;
                if (extra > 0)
                {
                    duplicateCount += extra;
                    firstDuplicate ??= group.First();
                }
            }

            if (firstDuplicate is not null)
            {
                errors.Add(
                    new RuleError(
                        rule.Key,
                        $"Reported {duplicateCount} duplicate diagnostics, first at {firstDuplicate.RelativePath}:{firstDuplicate.Line}:{firstDuplicate.Column}"));
            }
        }

        return distinctHits.ToImmutable();
    }

    private static bool IsImplicitUsingsDocument(string filePath)
        => string.Equals(Path.GetFileName(filePath), WorkspaceBuilder.ImplicitUsingsFileName, StringComparison.OrdinalIgnoreCase);

    private static RuleHit CreateHit(
        Diagnostic diagnostic,
        DocumentId documentId,
        string rootPath,
        bool isUncertain,
        CancellationToken cancellationToken)
    {
        var tree = diagnostic.Location.SourceTree!;
        var text = tree.GetText(cancellationToken);
        var span = diagnostic.Location.SourceSpan;
        var line = text.Lines.GetLineFromPosition(span.Start);
        var highlightStart = span.Start - line.Start;

        return new RuleHit(
            diagnostic.Id,
            Path.GetRelativePath(rootPath, tree.FilePath),
            line.LineNumber + 1,
            highlightStart + 1,
            diagnostic.GetMessage(CultureInfo.InvariantCulture),
            text.ToString(span),
            line.ToString(),
            highlightStart,
            System.Math.Max(0, System.Math.Min(span.End, line.End) - span.Start),
            isUncertain,
            documentId,
            diagnostic);
    }

    private async Task<List<RuleHit>> RunProjectAsync(
        Project project,
        string rootPath,
        AnalyzerFailures failures,
        CancellationToken cancellationToken)
    {
        var compilation = await project.GetCompilationAsync(cancellationToken).ConfigureAwait(false);
        if (compilation is null)
        {
            return [];
        }

        var diagnostics = await AnalyzerHost
            .Create(
                compilation,
                project.AnalyzerOptions,
                catalog,
                failures.Add)
            .GetAnalyzerDiagnosticsAsync(cancellationToken)
            .ConfigureAwait(false);

        var ruleIds = catalog.Rules.Select(rule => rule.Id).ToHashSet(StringComparer.Ordinal);
        var uncertainSpansByTree = new Dictionary<SyntaxTree, List<TextSpan>>();
        var hits = new List<RuleHit>();

        foreach (var diagnostic in diagnostics)
        {
            if (!ruleIds.Contains(diagnostic.Id) ||
                !diagnostic.Location.IsInSource ||
                diagnostic.Location.SourceTree is not { } tree ||
                IsImplicitUsingsDocument(tree.FilePath) ||
                project.GetDocumentId(tree) is not { } documentId)
            {
                continue;
            }

            if (!uncertainSpansByTree.TryGetValue(tree, out var uncertainSpans))
            {
                uncertainSpans = compilation
                    .GetSemanticModel(tree)
                    .GetDiagnostics(cancellationToken: cancellationToken)
                    .Where(error => UncertainErrorIds.Contains(error.Id))
                    .Select(error => error.Location.SourceSpan)
                    .ToList();

                uncertainSpansByTree.Add(tree, uncertainSpans);
            }

            var isUncertain = uncertainSpans.Exists(errorSpan => TextSpans.Touches(diagnostic.Location.SourceSpan, errorSpan));
            hits.Add(CreateHit(diagnostic, documentId, rootPath, isUncertain, cancellationToken));
        }

        return hits;
    }
}