namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// The rules and code fixes that the rule tester runs.
/// </summary>
internal sealed class RuleCatalog
{
    private readonly ImmutableDictionary<string, CodeFixProvider> fixProviders;

    /// <summary>
    /// Initializes a new instance of the <see cref="RuleCatalog"/> class.
    /// </summary>
    /// <param name="analyzers">The analyzers.</param>
    /// <param name="fixProviders">The code fix providers; when two fix the same rule, the first is used.</param>
    public RuleCatalog(
        IEnumerable<DiagnosticAnalyzer> analyzers,
        IEnumerable<CodeFixProvider> fixProviders)
    {
        ArgumentNullException.ThrowIfNull(analyzers);
        ArgumentNullException.ThrowIfNull(fixProviders);

        Analyzers = analyzers.ToImmutableArray();
        Rules = Analyzers
            .SelectMany(analyzer => analyzer.SupportedDiagnostics)
            .GroupBy(rule => rule.Id, StringComparer.Ordinal)
            .Select(group => group.First())
            .OrderBy(rule => rule.Id, StringComparer.Ordinal)
            .ToImmutableArray();

        var builder = ImmutableDictionary.CreateBuilder<string, CodeFixProvider>(StringComparer.Ordinal);
        foreach (var provider in fixProviders)
        {
            foreach (var ruleId in provider.FixableDiagnosticIds)
            {
                builder.TryAdd(ruleId, provider);
            }
        }

        this.fixProviders = builder.ToImmutable();
    }

    private RuleCatalog(
        ImmutableArray<DiagnosticAnalyzer> analyzers,
        ImmutableArray<DiagnosticDescriptor> rules,
        ImmutableDictionary<string, CodeFixProvider> fixProviders)
    {
        Analyzers = analyzers;
        Rules = rules;
        this.fixProviders = fixProviders;
    }

    /// <summary>
    /// Gets the analyzers.
    /// </summary>
    public ImmutableArray<DiagnosticAnalyzer> Analyzers { get; }

    /// <summary>
    /// Gets the rules of the analyzers, sorted by id.
    /// </summary>
    public ImmutableArray<DiagnosticDescriptor> Rules { get; }

    /// <summary>
    /// Creates a catalog of every analyzer and code fix provider in an assembly.
    /// </summary>
    /// <param name="assembly">The assembly.</param>
    /// <returns>The catalog.</returns>
    public static RuleCatalog FromAssembly(Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);

        var types = assembly
            .GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false })
            .OrderBy(type => type.FullName, StringComparer.Ordinal)
            .ToList();

        return new RuleCatalog(
            CreateInstances<DiagnosticAnalyzer, DiagnosticAnalyzerAttribute>(types),
            CreateInstances<CodeFixProvider, ExportCodeFixProviderAttribute>(types));
    }

    /// <summary>
    /// Gets the code fix provider of a rule.
    /// </summary>
    /// <param name="ruleId">The rule id.</param>
    /// <returns>The code fix provider, or <c>null</c> when the rule has none.</returns>
    public CodeFixProvider? GetFixProvider(string ruleId)
        => fixProviders.GetValueOrDefault(ruleId);

    /// <summary>
    /// Creates a catalog with only some of the rules.
    /// </summary>
    /// <param name="ruleIds">The rule ids to keep; none keeps all.</param>
    /// <returns>The catalog with only those rules, their analyzers and their code fix providers.</returns>
    /// <exception cref="ArgumentException">A rule id is not in the catalog.</exception>
    public RuleCatalog Filter(IReadOnlyCollection<string> ruleIds)
    {
        ArgumentNullException.ThrowIfNull(ruleIds);

        if (ruleIds.Count == 0)
        {
            return this;
        }

        if (DescribeUnknownRuleIds(ruleIds) is { } message)
        {
            throw new ArgumentException(message, nameof(ruleIds));
        }

        var selected = new HashSet<string>(ruleIds, StringComparer.OrdinalIgnoreCase);

        return new RuleCatalog(
            Analyzers
                .Where(analyzer => analyzer.SupportedDiagnostics.Any(rule => selected.Contains(rule.Id)))
                .ToImmutableArray(),
            Rules
                .Where(rule => selected.Contains(rule.Id))
                .ToImmutableArray(),
            fixProviders
                .Where(pair => selected.Contains(pair.Key))
                .ToImmutableDictionary(StringComparer.Ordinal));
    }

    /// <summary>
    /// Describes the rule ids that are not in the catalog.
    /// </summary>
    /// <param name="ruleIds">The rule ids.</param>
    /// <returns>A message naming the unknown ids and the known ones, or <c>null</c> when every id is known.</returns>
    public string? DescribeUnknownRuleIds(IReadOnlyCollection<string> ruleIds)
    {
        ArgumentNullException.ThrowIfNull(ruleIds);

        var knownIds = Rules.Select(rule => rule.Id).ToList();
        var unknownIds = ruleIds
            .Where(ruleId => !knownIds.Contains(ruleId, StringComparer.OrdinalIgnoreCase))
            .ToList();

        return unknownIds.Count == 0
            ? null
            : $"Unknown rule id: {string.Join(", ", unknownIds)}. Known rules: {string.Join(", ", knownIds)}.";
    }

    private static IEnumerable<T> CreateInstances<T, TAttribute>(List<Type> types)
        where T : class
        where TAttribute : Attribute
        => types
            .Where(type => typeof(T).IsAssignableFrom(type) && type.GetCustomAttribute<TAttribute>() is not null)
            .Select(type => Activator.CreateInstance(type) as T)
            .OfType<T>();
}