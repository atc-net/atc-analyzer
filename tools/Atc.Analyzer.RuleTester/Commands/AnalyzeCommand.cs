namespace Atc.Analyzer.RuleTester.Commands;

/// <summary>
/// Runs the ATC rules on a folder and writes the report.
/// </summary>
internal sealed class AnalyzeCommand : AsyncCommand<AnalyzeCommandSettings>
{
    public override async Task<int> ExecuteAsync(
        CommandContext context,
        AnalyzeCommandSettings settings,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var catalog = RuleCatalog.FromAssembly(typeof(UseXmlDocumentationCommentAnalyzer).Assembly);
        var ruleIds = settings.GetRuleIds();
        if (catalog.DescribeUnknownRuleIds(ruleIds) is { } unknownRules)
        {
            AnsiConsole.MarkupLine($"[red]{Markup.Escape(unknownRules)}[/]");
            return ConsoleExitStatusCodes.Failure;
        }

        var options = new RuleTesterOptions(
            Path.GetFullPath(settings.Folder),
            ruleIds,
            settings.ShowFixes,
            settings.Examples,
            settings.MaxShapes,
            settings.MaxFixChecks);

        var runner = new RuleTestRunner(catalog);
        var report = System.Console.IsOutputRedirected
            ? await runner.RunAsync(options, progress: null, cancellationToken).ConfigureAwait(false)
            : await AnsiConsole
                .Status()
                .StartAsync(
                    "Reading files",
                    statusContext => runner.RunAsync(options, new StatusProgress(statusContext), cancellationToken))
                .ConfigureAwait(false);

        new ReportRenderer(AnsiConsole.Console).Render(report);
        return ConsoleExitStatusCodes.Success;
    }

    private sealed class StatusProgress(StatusContext statusContext) : IProgress<string>
    {
        public void Report(string value)
            => statusContext.Status = Markup.Escape(value);
    }
}