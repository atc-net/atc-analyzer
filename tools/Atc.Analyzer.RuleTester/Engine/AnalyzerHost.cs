namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// Runs analyzers on a compilation, with every rule at its default severity.
/// </summary>
internal static class AnalyzerHost
{
    /// <summary>
    /// Attaches the analyzers of a catalog to a compilation.
    /// </summary>
    /// <param name="compilation">The compilation.</param>
    /// <param name="options">The analyzer options of the project, with its <c>.editorconfig</c> settings.</param>
    /// <param name="catalog">The rules to run.</param>
    /// <param name="onAnalyzerException">Called when an analyzer throws, or <c>null</c>.</param>
    /// <returns>The compilation with the analyzers.</returns>
    public static CompilationWithAnalyzers Create(
        Compilation compilation,
        AnalyzerOptions options,
        RuleCatalog catalog,
        Action<Exception, DiagnosticAnalyzer, Diagnostic>? onAnalyzerException)
    {
        ArgumentNullException.ThrowIfNull(compilation);
        ArgumentNullException.ThrowIfNull(catalog);

        // Every rule reports at its default severity, whatever the project's settings say
        var forced = compilation.WithOptions(
            compilation.Options.WithSpecificDiagnosticOptions(
                compilation.Options.SpecificDiagnosticOptions.SetItems(
                    catalog.Rules.Select(rule => new KeyValuePair<string, ReportDiagnostic>(
                        rule.Id,
                        ToReportDiagnostic(rule.DefaultSeverity))))));

        return forced.WithAnalyzers(
            catalog.Analyzers,
            new CompilationWithAnalyzersOptions(
                options,
                onAnalyzerException,
                concurrentAnalysis: true,
                logAnalyzerExecutionTime: false,
                reportSuppressedDiagnostics: false));
    }

    /// <summary>
    /// Runs the analyzers of a catalog on one document.
    /// </summary>
    /// <param name="document">The document.</param>
    /// <param name="catalog">The rules to run.</param>
    /// <param name="onAnalyzerException">Called when an analyzer throws, or <c>null</c>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The diagnostics of the rules in the document.</returns>
    public static async Task<ImmutableArray<Diagnostic>> GetDocumentDiagnosticsAsync(
        Document document,
        RuleCatalog catalog,
        Action<Exception, DiagnosticAnalyzer, Diagnostic>? onAnalyzerException,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(catalog);

        var compilation = await document.Project.GetCompilationAsync(cancellationToken).ConfigureAwait(false);
        var tree = await document.GetSyntaxTreeAsync(cancellationToken).ConfigureAwait(false);
        if (compilation is null || tree is null || catalog.Analyzers.IsEmpty)
        {
            return [];
        }

        var withAnalyzers = Create(compilation, document.Project.AnalyzerOptions, catalog, onAnalyzerException);
        var syntaxDiagnostics = await withAnalyzers
            .GetAnalyzerSyntaxDiagnosticsAsync(tree, cancellationToken)
            .ConfigureAwait(false);
        var semanticDiagnostics = await withAnalyzers
            .GetAnalyzerSemanticDiagnosticsAsync(withAnalyzers.Compilation.GetSemanticModel(tree), filterSpan: null, cancellationToken)
            .ConfigureAwait(false);

        var ruleIds = catalog.Rules.Select(rule => rule.Id).ToHashSet(StringComparer.Ordinal);
        return syntaxDiagnostics
            .Concat(semanticDiagnostics)
            .Where(diagnostic => ruleIds.Contains(diagnostic.Id) && diagnostic.Location.SourceTree == tree)
            .ToImmutableArray();
    }

    private static ReportDiagnostic ToReportDiagnostic(DiagnosticSeverity severity)
        => severity switch
        {
            DiagnosticSeverity.Error => ReportDiagnostic.Error,
            DiagnosticSeverity.Warning => ReportDiagnostic.Warn,
            DiagnosticSeverity.Info => ReportDiagnostic.Info,
            _ => ReportDiagnostic.Hidden,
        };
}