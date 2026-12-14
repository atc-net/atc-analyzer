namespace Atc.Analyzer.RuleTester.Rendering;

/// <summary>
/// Writes a rule tester report to a console. All source text is written escaped, never as markup, and the meaning
/// does not depend on colors: <c>^</c> marks the reported code, <c>-</c> and <c>+</c> prefix preview lines, and
/// <c>(?)</c> marks uncertain hits.
/// </summary>
/// <param name="console">The console to write to.</param>
internal sealed class ReportRenderer(IAnsiConsole console)
{
    private const int TabSize = 4;

    /// <summary>
    /// Writes the report: header, summary, problems (when there are any) and details per rule.
    /// </summary>
    /// <param name="report">The report.</param>
    public void Render(RuleTestReport report)
    {
        ArgumentNullException.ThrowIfNull(report);

        RenderHeader(report);
        RenderSummary(report);
        RenderProblems(report);
        RenderDetails(report);
    }

    private static string Count(
        int count,
        string noun)
        => string.Create(CultureInfo.InvariantCulture, $"{count} {noun}{(count == 1 ? string.Empty : "s")}");

    private static string Escape(string text)
        => Markup.Escape(ExpandTabs(text, 0, 0).Line);

    private static string DescribeOutcome(FixCheckOutcome outcome)
        => outcome switch
        {
            FixCheckOutcome.Ok => "OK",
            FixCheckOutcome.NoFixOffered => "no fix offered",
            FixCheckOutcome.Exception => "exception",
            FixCheckOutcome.BrokenCode => "broken code",
            FixCheckOutcome.NotResolved => "not resolved",
            _ => outcome.ToString(),
        };

    private static string DescribeResult(FixCheckResult result)
    {
        var builder = new StringBuilder();
        builder.Append(result.Outcome switch
        {
            FixCheckOutcome.Ok => "[green]OK[/]",
            FixCheckOutcome.NoFixOffered => "[grey]no fix offered[/]",
            _ => $"[red]problem: {DescribeOutcome(result.Outcome)}[/]",
        });

        if (result.Detail is not null)
        {
            builder.Append(" - ").Append(Escape(result.Detail));
        }

        if (!result.TriggeredRuleIds.IsEmpty)
        {
            builder.Append("; [yellow]note: triggers ").Append(Markup.Escape(string.Join(", ", result.TriggeredRuleIds))).Append("[/]");
        }

        return builder.ToString();
    }

    // Tabs become spaces up to the next tab stop, and the highlight moves with the text
    private static (string Line, int Start, int Length) ExpandTabs(
        string line,
        int start,
        int length)
    {
        start = System.Math.Clamp(start, 0, line.Length);
        var end = System.Math.Clamp(start + length, start, line.Length);

        var builder = new StringBuilder(line.Length);
        var newStart = 0;
        var newEnd = 0;
        for (var index = 0; index <= line.Length; index++)
        {
            if (index == start)
            {
                newStart = builder.Length;
            }

            if (index == end)
            {
                newEnd = builder.Length;
            }

            if (index == line.Length)
            {
                break;
            }

            if (line[index] == '\t')
            {
                builder.Append(' ', TabSize - (builder.Length % TabSize));
            }
            else
            {
                builder.Append(line[index]);
            }
        }

        return (builder.ToString(), newStart, newEnd - newStart);
    }

    private void RenderHeader(RuleTestReport report)
    {
        console.Write(new Rule("[bold]ATC rule tester[/]").LeftJustified());
        console.MarkupLine($"Folder:   {Escape(report.Folder)}");
        console.MarkupLine($"Read:     {Count(report.ProjectCount, "project")}, {Count(report.FileCount, "file")}");
        console.MarkupLine($"Rules:    {Markup.Escape(string.Join(", ", report.RuleIds))}");
        console.MarkupLine(report.ShowFixes
            ? "Fixes:    checked"
            : "Fixes:    not checked (add --show-fixes to check them)");
        console.MarkupLine(string.Create(CultureInfo.InvariantCulture, $"Duration: {report.Duration.TotalSeconds:0.0} s"));
    }

    private void RenderSummary(RuleTestReport report)
    {
        var table = new Table()
            .Border(TableBorder.Square)
            .AddColumn("Rule")
            .AddColumn("Title")
            .AddColumn(new TableColumn("Hits").RightAligned())
            .AddColumn(new TableColumn("Uncertain").RightAligned())
            .AddColumn(new TableColumn("Files").RightAligned())
            .AddColumn(new TableColumn("Shapes").RightAligned());

        if (report.ShowFixes)
        {
            table
                .AddColumn(new TableColumn("Fixes checked").RightAligned())
                .AddColumn(new TableColumn("Fix problems").RightAligned());
        }

        foreach (var rule in report.Rules)
        {
            var cells = new List<IRenderable>
            {
                new Text(rule.RuleId),
                new Text(rule.Title),
                new Text(rule.HitCount.ToString(CultureInfo.InvariantCulture)),
                new Text(rule.UncertainCount.ToString(CultureInfo.InvariantCulture)),
                new Text(rule.FileCount.ToString(CultureInfo.InvariantCulture)),
                new Text((rule.Shapes.Length + rule.OmittedShapeCount).ToString(CultureInfo.InvariantCulture)),
            };

            if (report.ShowFixes)
            {
                cells.Add(new Text(rule.HasFix ? rule.FixesChecked.ToString(CultureInfo.InvariantCulture) : "no fix"));
                cells.Add(!rule.HasFix
                    ? new Text("-")
                    : new Markup(rule.FixProblemCount > 0
                        ? $"[red]{rule.FixProblemCount}[/]"
                        : rule.FixProblemCount.ToString(CultureInfo.InvariantCulture)));
            }

            table.AddRow(cells);
        }

        console.WriteLine();
        console.Write(table);
    }

    private void RenderProblems(RuleTestReport report)
    {
        if (report.RuleErrors.IsEmpty && report.Rules.All(rule => rule.FixProblemCount == 0))
        {
            return;
        }

        console.WriteLine();
        console.Write(new Rule("[red]Problems[/]").LeftJustified());

        if (!report.RuleErrors.IsEmpty)
        {
            console.MarkupLine("[red]Rule errors[/]");
            foreach (var error in report.RuleErrors)
            {
                WriteLine($"  {Escape(error.RuleId)}: {Escape(error.Message)}");
                if (error.Detail is not null)
                {
                    WriteLine($"      [grey]{Escape(error.Detail)}[/]");
                }
            }
        }

        foreach (var rule in report.Rules)
        {
            foreach (var group in rule.FixProblems)
            {
                console.WriteLine();
                console.MarkupLine($"[red]{Escape(rule.RuleId)} - {DescribeOutcome(group.Outcome)} ({group.Count} of {rule.FixesChecked} checked)[/]");
                foreach (var example in group.Examples)
                {
                    RenderExample(example.Hit, example, "  ");
                }
            }

            if (!rule.FixAllProblems.IsEmpty)
            {
                console.WriteLine();
                console.MarkupLine($"[red]{Escape(rule.RuleId)} - Fix All ({Count(rule.FixAllProblems.Length, "document")})[/]");
                foreach (var problem in rule.FixAllProblems)
                {
                    WriteLine($"  {Escape(problem.RelativePath)}: [red]{DescribeOutcome(problem.Outcome)}[/] - {Escape(problem.Detail)}");
                }
            }
        }
    }

    private void RenderDetails(RuleTestReport report)
    {
        if (report.Rules.All(rule => rule.HitCount == 0))
        {
            return;
        }

        console.WriteLine();
        console.Write(new Rule("[bold]Details[/]").LeftJustified());

        foreach (var rule in report.Rules.Where(rule => rule.HitCount > 0))
        {
            var checkedHits = rule.CheckedHits.ToDictionary(checkedHit => checkedHit.Hit);
            var uncertain = rule.UncertainCount > 0 ? $", {rule.UncertainCount} uncertain (?)" : string.Empty;

            console.WriteLine();
            console.MarkupLine($"[bold]{Escape(rule.RuleId)} - {Escape(rule.Title)}[/] - {Count(rule.HitCount, "hit")} in {Count(rule.FileCount, "file")}{uncertain}");

            foreach (var shape in rule.Shapes)
            {
                console.MarkupLine($"  Shape ({Count(shape.Hits.Length, "hit")}):");
                foreach (var shapeLine in shape.Shape.Split('\n'))
                {
                    WriteLine($"    [blue]{Escape(shapeLine)}[/]");
                }

                foreach (var example in shape.Examples)
                {
                    RenderExample(example, report.ShowFixes ? checkedHits.GetValueOrDefault(example) : null, "    ");
                }
            }

            if (rule.OmittedShapeCount > 0)
            {
                console.MarkupLine($"  ... and {Count(rule.OmittedShapeCount, "more shape")} ({Count(rule.OmittedShapeHitCount, "hit")})");
            }
        }
    }

    private void RenderExample(
        RuleHit hit,
        CheckedHit? checkedHit,
        string indent)
    {
        var uncertain = hit.IsUncertain ? " [yellow](?)[/]" : string.Empty;
        WriteLine($"{indent}{Escape(hit.RelativePath)}:{hit.Line}:{hit.Column}{uncertain}  {Escape(hit.Message)}");

        var (line, start, length) = ExpandTabs(hit.SourceLine, hit.HighlightStart, hit.HighlightLength);
        var moreLines = hit.ReportedText.Split('\n').Length - 1;
        var more = moreLines > 0 ? $" (+{moreLines} more lines)" : string.Empty;
        WriteLine($"{indent}  | {Markup.Escape(line)}");
        WriteLine($"{indent}  | {new string(' ', start)}[yellow]{new string('^', System.Math.Max(1, length))}[/]{more}");

        if (checkedHit is null)
        {
            return;
        }

        WriteLine($"{indent}  Fix: {DescribeResult(checkedHit.Result)}");
        foreach (var document in checkedHit.Result.Preview)
        {
            if (document.IsNew || checkedHit.Result.Preview.Length > 1 || document.RelativePath != hit.RelativePath)
            {
                WriteLine($"{indent}  [grey]{Escape(document.RelativePath)}{(document.IsNew ? " (new)" : string.Empty)}[/]");
            }

            foreach (var previewLine in document.Lines)
            {
                WriteLine(previewLine.Kind switch
                {
                    FixPreviewLineKind.Removed => $"{indent}  [red]-{Escape(previewLine.Text)}[/]",
                    FixPreviewLineKind.Added => $"{indent}  [green]+{Escape(previewLine.Text)}[/]",
                    FixPreviewLineKind.Separator => $"{indent}  [grey]...[/]",
                    _ => $"{indent}  [grey] {Escape(previewLine.Text)}[/]",
                });
            }
        }
    }

    // Lines with code or detail text are never wrapped at the console width, also when redirected to a file
    private void WriteLine(string markup)
    {
        console.Write(new UnwrappedLine(new Markup(markup)));
        console.WriteLine();
    }
}