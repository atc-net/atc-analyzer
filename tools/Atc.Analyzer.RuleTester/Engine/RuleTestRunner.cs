namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// Runs the rules on a folder, checks their fixes and builds the report.
/// </summary>
/// <param name="catalog">Every rule the tester knows; the selected rules are filtered from it.</param>
internal sealed class RuleTestRunner(RuleCatalog catalog)
{
    /// <summary>
    /// Runs the rule tester.
    /// </summary>
    /// <param name="options">What to run and show.</param>
    /// <param name="progress">Receives a short text for each step, or <c>null</c>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    /// <exception cref="ArgumentException">A selected rule id is unknown.</exception>
    public async Task<RuleTestReport> RunAsync(
        RuleTesterOptions options,
        IProgress<string>? progress,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(options);

        var stopwatch = Stopwatch.StartNew();
        var selected = catalog.Filter(options.RuleIds);

        progress?.Report("Reading files");
        var scanned = FolderScanner.Scan(options.Folder);
        using var workspace = new AdhocWorkspace();
        var solution = WorkspaceBuilder.Build(workspace, scanned);

        progress?.Report("Running rules");
        var run = await new RuleRunner(selected).RunAsync(solution, scanned.RootPath, cancellationToken).ConfigureAwait(false);

        var hitsByRule = run.Hits
            .GroupBy(hit => hit.RuleId, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.ToList(), StringComparer.Ordinal);

        var plans = selected.Rules
            .Select(rule => new RulePlan(
                rule,
                selected.GetFixProvider(rule.Id) is not null,
                hitsByRule.TryGetValue(rule.Id, out var hits) ? hits : [],
                options))
            .ToList();

        if (options.ShowFixes)
        {
            var checker = new FixChecker(selected, catalog, scanned.RootPath);
            await CheckFixesAsync(plans, checker, solution, progress, cancellationToken).ConfigureAwait(false);
            await CheckFixAllAsync(plans, checker, solution, progress, cancellationToken).ConfigureAwait(false);
        }

        return new RuleTestReport(
            scanned.RootPath,
            scanned.Projects.Length,
            scanned.Projects.Sum(project => project.SourceFiles.Length),
            selected.Rules.Select(rule => rule.Id).ToImmutableArray(),
            options.ShowFixes,
            stopwatch.Elapsed,
            plans.Select(plan => plan.ToReport(options.Examples)).ToImmutableArray(),
            run.Errors);
    }

    private static async Task CheckFixesAsync(
        List<RulePlan> plans,
        FixChecker checker,
        Solution solution,
        IProgress<string>? progress,
        CancellationToken cancellationToken)
    {
        var work = plans
            .SelectMany(plan => plan.FixCheckHits.Select(hit => (Plan: plan, Hit: hit)))
            .ToList();

        var done = 0;
        progress?.Report($"Checking fixes (0/{work.Count})");
        await Parallel
            .ForEachAsync(
                work,
                cancellationToken,
                async (item, token) =>
                {
                    item.Plan.Results[item.Hit] = await checker.CheckAsync(solution, item.Hit, token).ConfigureAwait(false);
                    progress?.Report($"Checking fixes ({Interlocked.Increment(ref done)}/{work.Count})");
                })
            .ConfigureAwait(false);
    }

    // Fix All runs on each document that holds a checked hit, with every hit of the rule in that document
    private static async Task CheckFixAllAsync(
        List<RulePlan> plans,
        FixChecker checker,
        Solution solution,
        IProgress<string>? progress,
        CancellationToken cancellationToken)
    {
        var work = plans
            .SelectMany(plan => plan.FixCheckHits
                .Select(hit => hit.DocumentId)
                .Distinct()
                .Select(documentId => (Plan: plan, DocumentId: documentId)))
            .ToList();

        var done = 0;
        progress?.Report($"Checking Fix All (0/{work.Count})");
        await Parallel
            .ForEachAsync(
                work,
                cancellationToken,
                async (item, token) =>
                {
                    var hitsInDocument = item.Plan.Hits
                        .Where(hit => hit.DocumentId == item.DocumentId)
                        .ToList();

                    var problem = await checker
                        .CheckFixAllAsync(solution, item.Plan.Rule.Id, item.DocumentId, hitsInDocument, token)
                        .ConfigureAwait(false);

                    if (problem is not null)
                    {
                        item.Plan.FixAllProblems.Add(problem);
                    }

                    progress?.Report($"Checking Fix All ({Interlocked.Increment(ref done)}/{work.Count})");
                })
            .ConfigureAwait(false);
    }

    /// <summary>
    /// The hits of one rule, what is shown of them, and the results of their checks.
    /// </summary>
    private sealed class RulePlan
    {
        public RulePlan(
            DiagnosticDescriptor rule,
            bool hasFix,
            List<RuleHit> hits,
            RuleTesterOptions options)
        {
            Rule = rule;
            HasFix = hasFix;
            Hits = hits;

            var shapes = HitSelection.GroupByShape(hits, options.Examples);
            ShownShapes = options.MaxShapes > 0 && shapes.Length > options.MaxShapes
                ? shapes.Take(options.MaxShapes).ToImmutableArray()
                : shapes;
            OmittedShapes = shapes.Skip(ShownShapes.Length).ToImmutableArray();

            // Rules without a fix have nothing to check
            FixCheckHits = options.ShowFixes && hasFix
                ? HitSelection.PickFixChecks(hits, ShownShapes.SelectMany(shape => shape.Examples).ToList(), options.MaxFixChecks)
                : [];
        }

        public DiagnosticDescriptor Rule { get; }

        public bool HasFix { get; }

        public List<RuleHit> Hits { get; }

        public ImmutableArray<ShapeGroup> ShownShapes { get; }

        public ImmutableArray<ShapeGroup> OmittedShapes { get; }

        public ImmutableArray<RuleHit> FixCheckHits { get; }

        public ConcurrentDictionary<RuleHit, FixCheckResult> Results { get; } = new();

        public ConcurrentBag<FixAllProblem> FixAllProblems { get; } = [];

        public RuleReport ToReport(int examples)
        {
            var order = Hits
                .Select((hit, index) => (hit, index))
                .ToDictionary(pair => pair.hit, pair => pair.index);

            var checkedHits = Results
                .Select(pair => new CheckedHit(pair.Key, pair.Value))
                .OrderBy(checkedHit => order[checkedHit.Hit])
                .ToImmutableArray();

            return new RuleReport(
                Rule.Id,
                Rule.Title.ToString(CultureInfo.InvariantCulture),
                HasFix,
                Hits.Count,
                Hits.Count(hit => hit.IsUncertain),
                Hits.Select(hit => hit.RelativePath).Distinct(StringComparer.Ordinal).Count(),
                ShownShapes,
                OmittedShapes.Length,
                OmittedShapes.Sum(shape => shape.Hits.Length),
                checkedHits,
                GroupProblems(checkedHits, examples),
                FixAllProblems
                    .OrderBy(problem => problem.RelativePath, StringComparer.Ordinal)
                    .ToImmutableArray());
        }

        private static ImmutableArray<FixProblemGroup> GroupProblems(
            ImmutableArray<CheckedHit> checkedHits,
            int examples)
            => checkedHits
                .Where(checkedHit => checkedHit.Result.Outcome
                    is FixCheckOutcome.Exception
                    or FixCheckOutcome.BrokenCode
                    or FixCheckOutcome.NotResolved)
                .GroupBy(checkedHit => checkedHit.Result.Outcome)
                .OrderBy(group => group.Key)
                .Select(group =>
                {
                    var problems = group.ToList();
                    return new FixProblemGroup(group.Key, problems.Count, PickProblemExamples(problems, examples));
                })
                .ToImmutableArray();

        // One example per shape first, then the rest in sorted order
        private static ImmutableArray<CheckedHit> PickProblemExamples(
            List<CheckedHit> problems,
            int examples)
        {
            var shapes = new HashSet<string>(StringComparer.Ordinal);
            var picked = new SortedSet<int>();
            for (var index = 0; index < problems.Count && picked.Count < examples; index++)
            {
                if (shapes.Add(ShapeBuilder.GetShape(problems[index].Hit.ReportedText)))
                {
                    picked.Add(index);
                }
            }

            for (var index = 0; index < problems.Count && picked.Count < examples; index++)
            {
                picked.Add(index);
            }

            return picked
                .Select(index => problems[index])
                .ToImmutableArray();
        }
    }
}