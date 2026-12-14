namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// Applies code fixes in memory and checks the result.
/// </summary>
internal sealed class FixChecker
{
    private const int PreviewContextLines = 2;
    private const int MaxListedProblems = 3;

    // Documentation comment errors that only the semantic model reports: a duplicate or wrong param tag, a parameter
    // without one, a misplaced comment, a wrong typeparam tag or paramref. Not CS1591 (missing comment) and not CS1574
    // (unresolved cref: package references are not restored)
    private static readonly ImmutableHashSet<string> DocumentationErrorIds = ImmutableHashSet.Create(
        StringComparer.Ordinal,
        "CS1571",
        "CS1572",
        "CS1573",
        "CS1587",
        "CS1711",
        "CS1712",
        "CS1734");

    private readonly RuleCatalog catalog;
    private readonly string rootPath;
    private readonly ImmutableHashSet<string> triggerRuleIds;
    private readonly RuleCatalog checkCatalog;
    private readonly ConcurrentDictionary<DocumentId, Lazy<Task<ImmutableArray<Diagnostic>>>> originalDiagnostics = new();
    private readonly ConcurrentDictionary<DocumentId, Lazy<Task<ImmutableArray<Diagnostic>>>> originalDocumentationErrors = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="FixChecker"/> class.
    /// </summary>
    /// <param name="catalog">The rules whose fixes are checked.</param>
    /// <param name="triggerCatalog">The rules that are checked for reports a fix triggers.</param>
    /// <param name="rootPath">The scanned folder, which preview paths are relative to.</param>
    public FixChecker(
        RuleCatalog catalog,
        RuleCatalog triggerCatalog,
        string rootPath)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(triggerCatalog);
        ArgumentNullException.ThrowIfNull(rootPath);

        this.catalog = catalog;
        this.rootPath = rootPath;
        triggerRuleIds = triggerCatalog.Rules
            .Select(rule => rule.Id)
            .ToImmutableHashSet(StringComparer.Ordinal);
        checkCatalog = new RuleCatalog(
            triggerCatalog.Analyzers
                .Concat(catalog.Analyzers)
                .DistinctBy(analyzer => analyzer.GetType()),
            []);
    }

    /// <summary>
    /// Applies the first code fix offered for a hit and checks the result.
    /// </summary>
    /// <param name="solution">The solution the hit was found in.</param>
    /// <param name="hit">The hit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result of the check.</returns>
    public async Task<FixCheckResult> CheckAsync(
        Solution solution,
        RuleHit hit,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(solution);
        ArgumentNullException.ThrowIfNull(hit);

        var provider = catalog.GetFixProvider(hit.RuleId);
        var document = solution.GetDocument(hit.DocumentId);
        if (provider is null || document is null)
        {
            return FixCheckResult.WithoutChanges(FixCheckOutcome.NoFixOffered, "The rule has no code fix");
        }

        Solution fixedSolution;
        try
        {
            var actions = await GetActionsAsync(provider, document, hit.Diagnostic, cancellationToken).ConfigureAwait(false);
            if (actions.Count == 0)
            {
                return FixCheckResult.WithoutChanges(FixCheckOutcome.NoFixOffered, "The code fix offered nothing");
            }

            var operations = await actions[0].GetOperationsAsync(cancellationToken).ConfigureAwait(false);
            if (operations.OfType<ApplyChangesOperation>().FirstOrDefault() is not { } applyChanges)
            {
                return FixCheckResult.WithoutChanges(FixCheckOutcome.NotResolved, "The fix made no changes");
            }

            fixedSolution = applyChanges.ChangedSolution;
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            return FixCheckResult.WithoutChanges(FixCheckOutcome.Exception, Describe(exception));
        }

        return await CheckChangesAsync(solution, fixedSolution, hit.RuleId, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Runs the Fix All of a rule on one document, with Document scope, and checks the result.
    /// </summary>
    /// <param name="solution">The solution the hits were found in.</param>
    /// <param name="ruleId">The rule id.</param>
    /// <param name="documentId">The document.</param>
    /// <param name="hitsInDocument">The hits of the rule in the document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>
    /// The problem, or <c>null</c> when the check passes, the rule has no Fix All, or no hit gets a fix.
    /// </returns>
    public async Task<FixAllProblem?> CheckFixAllAsync(
        Solution solution,
        string ruleId,
        DocumentId documentId,
        IReadOnlyList<RuleHit> hitsInDocument,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(solution);
        ArgumentNullException.ThrowIfNull(hitsInDocument);

        var provider = catalog.GetFixProvider(ruleId);
        var document = solution.GetDocument(documentId);
        if (provider?.GetFixAllProvider() is not { } fixAllProvider || document is null || hitsInDocument.Count == 0)
        {
            return null;
        }

        var relativePath = GetRelativePath(document);
        try
        {
            var (anyFix, hitsWithoutFix, equivalenceKey) = await AskForFixesAsync(provider, document, hitsInDocument, cancellationToken).ConfigureAwait(false);
            if (!anyFix)
            {
                return null;
            }

            var context = new FixAllContext(
                document,
                provider,
                FixAllScope.Document,
                equivalenceKey,
                [ruleId],
                new HitDiagnosticProvider(documentId, hitsInDocument.Select(hit => hit.Diagnostic).ToImmutableArray()),
                cancellationToken);

            var action = await fixAllProvider.GetFixAsync(context).ConfigureAwait(false);
            if (action is null)
            {
                return null;
            }

            var operations = await action.GetOperationsAsync(cancellationToken).ConfigureAwait(false);
            if (operations.OfType<ApplyChangesOperation>().FirstOrDefault() is not { } applyChanges)
            {
                return new FixAllProblem(ruleId, relativePath, FixCheckOutcome.NotResolved, "Fix All made no changes");
            }

            var detail = await CheckFixAllChangesAsync(solution, applyChanges.ChangedSolution, ruleId, documentId, hitsWithoutFix, cancellationToken).ConfigureAwait(false);
            return detail is null
                ? null
                : new FixAllProblem(ruleId, relativePath, detail.Value.Outcome, detail.Value.Detail);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            return new FixAllProblem(ruleId, relativePath, FixCheckOutcome.Exception, Describe(exception));
        }
    }

    private static async Task<List<CodeAction>> GetActionsAsync(
        CodeFixProvider provider,
        Document document,
        Diagnostic diagnostic,
        CancellationToken cancellationToken)
    {
        var actions = new List<CodeAction>();
        var context = new CodeFixContext(
            document,
            diagnostic,
            (action, _) =>
            {
                lock (actions)
                {
                    actions.Add(action);
                }
            },
            cancellationToken);

        await provider.RegisterCodeFixesAsync(context).ConfigureAwait(false);
        return actions;
    }

    // Whether any hit gets a fix, how many get none (those are expected to remain after Fix All), and the first fix's key
    private static async Task<(bool AnyFix, int HitsWithoutFix, string? EquivalenceKey)> AskForFixesAsync(
        CodeFixProvider provider,
        Document document,
        IReadOnlyList<RuleHit> hits,
        CancellationToken cancellationToken)
    {
        var hitsWithoutFix = 0;
        string? equivalenceKey = null;
        var anyFix = false;
        foreach (var hit in hits)
        {
            var actions = await GetActionsAsync(provider, document, hit.Diagnostic, cancellationToken).ConfigureAwait(false);
            if (actions.Count == 0)
            {
                hitsWithoutFix++;
            }
            else if (!anyFix)
            {
                anyFix = true;
                equivalenceKey = actions[0].EquivalenceKey;
            }
        }

        return (anyFix, hitsWithoutFix, equivalenceKey);
    }

    private static string Describe(Exception exception)
        => $"{exception.GetType().Name}: {exception.Message}";

    private static async Task<SyntaxTree?> GetTreeAsync(
        Document? document,
        CancellationToken cancellationToken)
        => document is null
            ? null
            : await document.GetSyntaxTreeAsync(cancellationToken).ConfigureAwait(false);

    // Syntax and documentation XML problems of the new tree that the old tree did not have
    private static List<string> GetNewSyntaxProblems(
        SyntaxTree? oldTree,
        SyntaxTree newTree,
        string relativePath)
    {
        var oldProblems = (oldTree?.GetDiagnostics() ?? [])
            .Where(diagnostic => diagnostic.Severity >= DiagnosticSeverity.Warning)
            .Select(GetProblemKey)
            .ToList();

        var problems = new List<string>();
        foreach (var diagnostic in newTree.GetDiagnostics().Where(diagnostic => diagnostic.Severity >= DiagnosticSeverity.Warning))
        {
            if (!oldProblems.Remove(GetProblemKey(diagnostic)))
            {
                var line = diagnostic.Location.GetLineSpan().StartLinePosition.Line + 1;
                problems.Add($"{relativePath}:{line}: {GetProblemKey(diagnostic)}");
            }
        }

        return problems;
    }

    private static string GetProblemKey(Diagnostic diagnostic)
        => $"{diagnostic.Id} {diagnostic.GetMessage(CultureInfo.InvariantCulture)}";

    // A fix's tree is built from syntax nodes, not parsed: parse its text as a build would
    private static async Task<Solution> ReparseAsync(
        Solution fixedSolution,
        IEnumerable<DocumentId> documentIds,
        CancellationToken cancellationToken)
    {
        var reparsed = fixedSolution;
        foreach (var documentId in documentIds)
        {
            var document = fixedSolution.GetDocument(documentId);
            if (document is null)
            {
                continue;
            }

            var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
            reparsed = reparsed.WithDocumentText(
                documentId,
                SourceText.From(text.ToString(), text.Encoding, text.ChecksumAlgorithm));
        }

        return reparsed;
    }

    // The changed and added documents, and the fixed solution with those documents parsed from their text
    private static async Task<(ImmutableArray<DocumentId> DocumentIds, Solution CheckedSolution)> PrepareChangesAsync(
        Solution solution,
        Solution fixedSolution,
        CancellationToken cancellationToken)
    {
        var projectChanges = fixedSolution
            .GetChanges(solution)
            .GetProjectChanges()
            .ToList();

        var documentIds = projectChanges
            .SelectMany(project => project.GetChangedDocuments(onlyGetDocumentsWithTextChanges: true))
            .Concat(projectChanges.SelectMany(project => project.GetAddedDocuments()))
            .ToImmutableArray();

        var checkedSolution = await ReparseAsync(fixedSolution, documentIds, cancellationToken).ConfigureAwait(false);
        return (documentIds, checkedSolution);
    }

    // Broken code in any changed document, or more reports of the rule in the document than hits without a fix
    private async Task<(FixCheckOutcome Outcome, string Detail)?> CheckFixAllChangesAsync(
        Solution solution,
        Solution fixedSolution,
        string ruleId,
        DocumentId documentId,
        int hitsWithoutFix,
        CancellationToken cancellationToken)
    {
        var (documentIds, checkedSolution) = await PrepareChangesAsync(solution, fixedSolution, cancellationToken).ConfigureAwait(false);
        if (!documentIds.Contains(documentId))
        {
            return (FixCheckOutcome.NotResolved, "Fix All made no changes to the document");
        }

        var syntaxProblems = new List<string>();
        foreach (var changedId in documentIds)
        {
            if (checkedSolution.GetDocument(changedId) is not { } newDocument ||
                await newDocument.GetSyntaxTreeAsync(cancellationToken).ConfigureAwait(false) is not { } newTree)
            {
                continue;
            }

            var oldTree = await GetTreeAsync(solution.GetDocument(changedId), cancellationToken).ConfigureAwait(false);
            syntaxProblems.AddRange(GetNewSyntaxProblems(oldTree, newTree, GetRelativePath(newDocument)));
            syntaxProblems.AddRange(await GetNewDocumentationProblemsAsync(solution.GetDocument(changedId), newDocument, cancellationToken).ConfigureAwait(false));
        }

        if (syntaxProblems.Count > 0)
        {
            return (FixCheckOutcome.BrokenCode, string.Join("; ", syntaxProblems.Take(MaxListedProblems)));
        }

        var fixedDocument = checkedSolution.GetDocument(documentId);
        var crashes = new ConcurrentQueue<string>();
        var remaining = fixedDocument is null
            ? []
            : (await AnalyzerHost.GetDocumentDiagnosticsAsync(fixedDocument, checkCatalog, CollectCrashes(crashes), cancellationToken).ConfigureAwait(false))
                .Where(diagnostic => diagnostic.Id == ruleId)
                .ToList();

        if (!crashes.IsEmpty)
        {
            return (FixCheckOutcome.Exception, DescribeCrashes(crashes));
        }

        if (remaining.Count <= hitsWithoutFix)
        {
            return null;
        }

        var firstLine = remaining.Min(diagnostic => diagnostic.Location.GetLineSpan().StartLinePosition.Line) + 1;
        return (
            FixCheckOutcome.NotResolved,
            $"{ruleId} still reports {remaining.Count} times after Fix All (first at line {firstLine}); {hitsWithoutFix} hits had no fix");
    }

    private async Task<FixCheckResult> CheckChangesAsync(
        Solution solution,
        Solution fixedSolution,
        string ruleId,
        CancellationToken cancellationToken)
    {
        var (documentIds, checkedSolution) = await PrepareChangesAsync(solution, fixedSolution, cancellationToken).ConfigureAwait(false);
        if (documentIds.IsEmpty)
        {
            return FixCheckResult.WithoutChanges(FixCheckOutcome.NotResolved, "The fix made no changes");
        }

        var checks = new List<DocumentCheck>();
        foreach (var documentId in documentIds)
        {
            if (checkedSolution.GetDocument(documentId) is { } newDocument)
            {
                checks.Add(await CheckDocumentAsync(solution.GetDocument(documentId), newDocument, ruleId, cancellationToken).ConfigureAwait(false));
            }
        }

        var syntaxProblems = checks
            .SelectMany(check => check.SyntaxProblems)
            .ToList();
        var stillReportsLine = checks
            .Select(check => check.StillReportsLine)
            .FirstOrDefault(line => line is not null);
        var crashes = checks
            .SelectMany(check => check.AnalyzerCrashes)
            .ToList();

        var (outcome, detail) = syntaxProblems.Count > 0
            ? (FixCheckOutcome.BrokenCode, string.Join("; ", syntaxProblems.Take(MaxListedProblems)))
            : crashes.Count > 0
                ? (FixCheckOutcome.Exception, DescribeCrashes(crashes))
                : stillReportsLine is { } line
                    ? (FixCheckOutcome.NotResolved, $"{ruleId} still reports at line {line}")
                    : (FixCheckOutcome.Ok, (string?)null);

        return new FixCheckResult(
            outcome,
            detail,
            checks.Select(check => check.Preview).ToImmutableArray(),
            checks
                .SelectMany(check => check.TriggeredRuleIds)
                .Distinct(StringComparer.Ordinal)
                .Order(StringComparer.Ordinal)
                .ToImmutableArray());
    }

    private async Task<DocumentCheck> CheckDocumentAsync(
        Document? oldDocument,
        Document newDocument,
        string ruleId,
        CancellationToken cancellationToken)
    {
        var relativePath = GetRelativePath(newDocument);
        var newText = await newDocument.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var newTree = await newDocument.GetSyntaxTreeAsync(cancellationToken).ConfigureAwait(false);
        var oldTree = await GetTreeAsync(oldDocument, cancellationToken).ConfigureAwait(false);
        var oldText = oldDocument is null
            ? null
            : await oldDocument.GetTextAsync(cancellationToken).ConfigureAwait(false);

        var preview = oldText is null
            ? new FixPreviewDocument(
                relativePath,
                IsNew: true,
                TextDiff.GetLines(newText).Select(line => new FixPreviewLine(FixPreviewLineKind.Added, line)).ToImmutableArray())
            : new FixPreviewDocument(
                relativePath,
                IsNew: false,
                TextDiff.Build(oldText, newText, PreviewContextLines));

        if (newTree is null)
        {
            return new DocumentCheck(preview, [], StillReportsLine: null, TriggeredRuleIds: [], AnalyzerCrashes: []);
        }

        // The changes come from the texts, not from the syntax differ: against the re-parsed tree, the differ can spread
        // a small change over the rest of the file
        var changedSpans = oldText is null
            ? [(new TextSpan(0, 0), new TextSpan(0, newText.Length))]
            : TextDiff.GetChangedSpans(oldText, newText);

        var crashes = new ConcurrentQueue<string>();
        var (stillReportsLine, triggered) = await CheckRulesAsync(
                oldDocument,
                newDocument,
                changedSpans,
                ruleId,
                crashes,
                cancellationToken)
            .ConfigureAwait(false);

        return new DocumentCheck(
            preview,
            GetNewSyntaxProblems(oldTree, newTree, relativePath)
                .Concat(await GetNewDocumentationProblemsAsync(oldDocument, newDocument, cancellationToken).ConfigureAwait(false))
                .ToImmutableArray(),
            stillReportsLine,
            triggered,
            crashes.ToImmutableArray());
    }

    // Where the rule still reports in the changed text, and which other rules now report there. A change still reports
    // when the rule reports there at least as often after the fix as before: fixing an outer hit can leave a nested hit
    // that was there before, and that is not a failed fix
    private async Task<(int? StillReportsLine, ImmutableArray<string> Triggered)> CheckRulesAsync(
        Document? oldDocument,
        Document newDocument,
        ImmutableArray<(TextSpan OldSpan, TextSpan NewSpan)> changedSpans,
        string ruleId,
        ConcurrentQueue<string> crashes,
        CancellationToken cancellationToken)
    {
        var newDiagnostics = await AnalyzerHost
            .GetDocumentDiagnosticsAsync(newDocument, checkCatalog, CollectCrashes(crashes), cancellationToken)
            .ConfigureAwait(false);
        var oldDiagnostics = oldDocument is null
            ? []
            : await GetOriginalDiagnosticsAsync(oldDocument, cancellationToken).ConfigureAwait(false);

        var stillReportsLine = (int?)null;
        var triggered = new HashSet<string>(StringComparer.Ordinal);
        foreach (var (oldSpan, newSpan) in changedSpans)
        {
            var before = oldDiagnostics
                .Where(diagnostic => oldDocument is not null && IsInChange(diagnostic.Location.SourceSpan, oldSpan))
                .ToList();
            var after = newDiagnostics
                .Where(diagnostic => IsInChange(diagnostic.Location.SourceSpan, newSpan))
                .ToList();

            var ruleAfter = after
                .Where(diagnostic => diagnostic.Id == ruleId)
                .ToList();
            if (ruleAfter.Count > 0 &&
                CountDistinct(ruleAfter) >= CountDistinct(before.Where(diagnostic => diagnostic.Id == ruleId)))
            {
                stillReportsLine ??= ruleAfter.Min(diagnostic => diagnostic.Location.GetLineSpan().StartLinePosition.Line) + 1;
            }

            var reportedBefore = before
                .Select(diagnostic => diagnostic.Id)
                .ToHashSet(StringComparer.Ordinal);
            triggered.UnionWith(after
                .Select(diagnostic => diagnostic.Id)
                .Where(id => id != ruleId && triggerRuleIds.Contains(id) && !reportedBefore.Contains(id)));
        }

        return (stillReportsLine, triggered.ToImmutableArray());
    }

    // A diagnostic is in a change when it overlaps the changed text. At a point where text was only deleted or only
    // inserted, it must span across the point: after a deleted line, the hit of the next line starts at the point, and
    // it was there before
    private static bool IsInChange(
        TextSpan diagnosticSpan,
        TextSpan changeSpan)
        => changeSpan.IsEmpty
            ? diagnosticSpan.Start < changeSpan.Start && changeSpan.Start < diagnosticSpan.End
            : TextSpans.Touches(diagnosticSpan, changeSpan);

    // An analyzer that throws on the fixed code is a problem of the fix, even when it is another rule
    private static Action<Exception, DiagnosticAnalyzer, Diagnostic> CollectCrashes(ConcurrentQueue<string> crashes)
        => (exception, analyzer, _) => crashes.Enqueue(AnalyzerFailures.Describe(exception, analyzer, " on the fixed code"));

    private static string DescribeCrashes(IEnumerable<string> crashes)
        => string.Join(
            "; ",
            crashes
                .Distinct(StringComparer.Ordinal)
                .Order(StringComparer.Ordinal)
                .Take(MaxListedProblems));

    // A rule that reports the same diagnostic twice counts it once
    private static int CountDistinct(IEnumerable<Diagnostic> diagnostics)
        => diagnostics
            .Select(diagnostic => (diagnostic.Location.SourceSpan, diagnostic.GetMessage(CultureInfo.InvariantCulture)))
            .Distinct()
            .Count();

    // Documentation comment errors of the new document that the old document did not have
    private async Task<List<string>> GetNewDocumentationProblemsAsync(
        Document? oldDocument,
        Document newDocument,
        CancellationToken cancellationToken)
    {
        var oldProblems = oldDocument is null
            ? []
            : (await originalDocumentationErrors
                    .GetOrAdd(
                        oldDocument.Id,
                        _ => new Lazy<Task<ImmutableArray<Diagnostic>>>(() => GetDocumentationErrorsAsync(oldDocument, cancellationToken)))
                    .Value
                    .ConfigureAwait(false))
                .Select(GetProblemKey)
                .ToList();

        var relativePath = GetRelativePath(newDocument);
        var problems = new List<string>();
        foreach (var diagnostic in await GetDocumentationErrorsAsync(newDocument, cancellationToken).ConfigureAwait(false))
        {
            if (!oldProblems.Remove(GetProblemKey(diagnostic)))
            {
                var line = diagnostic.Location.GetLineSpan().StartLinePosition.Line + 1;
                problems.Add($"{relativePath}:{line}: {GetProblemKey(diagnostic)}");
            }
        }

        return problems;
    }

    private static async Task<ImmutableArray<Diagnostic>> GetDocumentationErrorsAsync(
        Document document,
        CancellationToken cancellationToken)
    {
        var model = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
        return model is null
            ? []
            : model
                .GetDiagnostics(cancellationToken: cancellationToken)
                .Where(diagnostic => DocumentationErrorIds.Contains(diagnostic.Id))
                .ToImmutableArray();
    }

    // Shared by concurrent checks, so it collects no analyzer exceptions: the rule run already reports those of the
    // original code, and a check would otherwise be blamed for them depending on which check filled the cache
    private Task<ImmutableArray<Diagnostic>> GetOriginalDiagnosticsAsync(
        Document document,
        CancellationToken cancellationToken)
        => originalDiagnostics
            .GetOrAdd(
                document.Id,
                _ => new Lazy<Task<ImmutableArray<Diagnostic>>>(
                    () => AnalyzerHost.GetDocumentDiagnosticsAsync(document, checkCatalog, onAnalyzerException: null, cancellationToken)))
            .Value;

    private string GetRelativePath(Document document)
        => document.FilePath is null
            ? document.Name
            : Path.GetRelativePath(rootPath, document.FilePath);

    private sealed record DocumentCheck(
        FixPreviewDocument Preview,
        ImmutableArray<string> SyntaxProblems,
        int? StillReportsLine,
        ImmutableArray<string> TriggeredRuleIds,
        ImmutableArray<string> AnalyzerCrashes);
}