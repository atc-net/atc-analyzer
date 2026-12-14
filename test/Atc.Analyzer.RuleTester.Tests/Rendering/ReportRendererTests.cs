namespace Atc.Analyzer.RuleTester.Tests.Rendering;

public sealed class ReportRendererTests
{
    [Fact]
    public void Render_HeaderShowsFolderCountsAndRules()
    {
        var output = Render(Report(showFixes: false, [], Rule("ATC240", TestHits.CreateMany("a.cs", 1))));

        output.Should().Contain(@"D:\repo").And.Contain("2 projects").And.Contain("10 files").And.Contain("ATC240");
    }

    [Fact]
    public void Render_SummaryListsEveryRuleWithCounts()
    {
        List<RuleHit> hits = [TestHits.Create("a.cs", 1), TestHits.Create("a.cs", 2, isUncertain: true), TestHits.Create("b.cs", 1)];

        var output = Render(Report(showFixes: false, [], Rule("ATC240", hits), Rule("ATC301", [])));

        SummaryCells(output, "ATC240").Should().Equal("ATC240", "Title of ATC240", "3", "1", "2", "1");
        SummaryCells(output, "ATC301").Should().Equal("ATC301", "Title of ATC301", "0", "0", "0", "0");
    }

    [Fact]
    public void Render_SummaryWithShowFixes_HasFixColumns()
    {
        var hits = TestHits.CreateMany("a.cs", 2);
        CheckedHit[] checkedHits = [new(hits[0], Ok()), new(hits[1], Ok())];
        var problems = new FixProblemGroup(FixCheckOutcome.NotResolved, 1, [checkedHits[1]]);

        var output = Render(Report(showFixes: true, [], Rule("ATC240", hits, checkedHits, [problems]), Rule("ATC301", []) with { HasFix = false }));

        SummaryCells(output, "ATC240").Should().Equal("ATC240", "Title of ATC240", "2", "0", "1", "1", "2", "1");
        SummaryCells(output, "ATC301").Should().Equal("ATC301", "Title of ATC301", "0", "0", "0", "0", "no fix", "-");
    }

    [Fact]
    public void Render_SourceLineWithMarkupCharacters_IsLiteral()
    {
        var hit = TestHits.Create("a.cs", 1) with
        {
            SourceLine = "[Obsolete] public List<int>[] Get() => [];",
            ReportedText = "[Obsolete]",
            Message = "Use [red] <b>",
            HighlightStart = 0,
            HighlightLength = 10,
        };

        var output = Render(Report(showFixes: false, [], Rule("ATC240", [hit])));

        output.Should().Contain("[Obsolete] public List<int>[] Get() => [];").And.Contain("Use [red] <b>");
    }

    [Fact]
    public void Render_HighlightLine_HasCaretsUnderTheSpan()
    {
        var hit = TestHits.Create("a.cs", 1) with { SourceLine = "    // Gets the total.", HighlightStart = 4, HighlightLength = 6 };

        var caretLine = CaretLineUnder(Render(Report(showFixes: false, [], Rule("ATC240", [hit]))), hit.SourceLine);

        caretLine.Should().Be("    ^^^^^^");
    }

    [Fact]
    public void Render_TabsInSourceLine_AreExpandedAndCaretsAligned()
    {
        var hit = TestHits.Create("a.cs", 1) with { SourceLine = "\t// Tab", HighlightStart = 1, HighlightLength = 6 };

        var caretLine = CaretLineUnder(Render(Report(showFixes: false, [], Rule("ATC240", [hit]))), "    // Tab");

        caretLine.Should().Be("    ^^^^^^");
    }

    [Fact]
    public void Render_LongLines_AreNeverWrapped()
    {
        var longText = "// " + new string('x', 147);
        var hit = TestHits.Create("a.cs", 3, reportedText: longText);
        var result = Ok() with
        {
            Preview =
            [
                new FixPreviewDocument(
                    "a.cs",
                    IsNew: false,
                    [
                        new FixPreviewLine(FixPreviewLineKind.Removed, "    " + longText),
                        new FixPreviewLine(FixPreviewLineKind.Added, "    /" + longText),
                    ]),
            ],
        };

        var output = Render(Report(showFixes: true, [], Rule("ATC240", [hit], [new CheckedHit(hit, result)])), width: 80);

        CaretLineUnder(output, "    " + longText).Should().Be("    " + new string('^', 150));
        Lines(output).Should().Contain(line => line.TrimEnd().EndsWith("-    " + longText, StringComparison.Ordinal));
        Lines(output).Should().Contain(line => line.TrimEnd().EndsWith("+    /" + longText, StringComparison.Ordinal));
    }

    [Fact]
    public void Render_UncertainHit_HasQuestionMark()
    {
        var hit = TestHits.Create("a.cs", 7, isUncertain: true);

        var output = Render(Report(showFixes: false, [], Rule("ATC240", [hit])));

        output.Should().Contain("a.cs:7:5 (?)");
    }

    [Fact]
    public void Render_Preview_HasPrefixedLines()
    {
        var hit = TestHits.Create("a.cs", 3);
        var result = Ok() with
        {
            Preview =
            [
                new FixPreviewDocument(
                    "a.cs",
                    IsNew: false,
                    [
                        new FixPreviewLine(FixPreviewLineKind.Context, "{"),
                        new FixPreviewLine(FixPreviewLineKind.Removed, "    // Gets the total."),
                        new FixPreviewLine(FixPreviewLineKind.Added, "    /// <summary>"),
                        new FixPreviewLine(FixPreviewLineKind.Separator, "..."),
                    ]),
            ],
            TriggeredRuleIds = ["ATC241"],
        };

        var output = Render(Report(showFixes: true, [], Rule("ATC240", [hit], [new CheckedHit(hit, result)])));

        output.Should().Contain("-    // Gets the total.").And.Contain("+    /// <summary>").And.Contain(" {");
        output.Should().Contain("Fix: OK").And.Contain("triggers ATC241");
    }

    [Fact]
    public void Render_NewDocumentInPreview_IsNamed()
    {
        var hit = TestHits.Create("a.cs", 3);
        var result = Ok() with
        {
            Preview = [new FixPreviewDocument("GlobalUsings.cs", IsNew: true, [new FixPreviewLine(FixPreviewLineKind.Added, "global using System;")])],
        };

        var output = Render(Report(showFixes: true, [], Rule("ATC240", [hit], [new CheckedHit(hit, result)])));

        output.Should().Contain("GlobalUsings.cs (new)").And.Contain("+global using System;");
    }

    [Fact]
    public void Render_ProblemsSection_OnlyWhenProblems()
    {
        var hits = TestHits.CreateMany("a.cs", 2);
        var broken = new CheckedHit(hits[1], FixCheckResult.WithoutChanges(FixCheckOutcome.BrokenCode, "a.cs:2: CS1002 ; expected"));
        var fixAll = new FixAllProblem("ATC240", "b.cs", FixCheckOutcome.NotResolved, "ATC240 still reports 2 times");
        var error = new RuleError("ATC301", "XAnalyzer threw InvalidOperationException: Boom", "at Atc.Analyzer.XAnalyzer.Analyze() in XAnalyzer.cs:line 42");

        var clean = Render(Report(showFixes: true, [], Rule("ATC240", hits, [new CheckedHit(hits[0], Ok())])));
        var withProblems = Render(Report(
            showFixes: true,
            [error],
            Rule("ATC240", hits, [new CheckedHit(hits[0], Ok()), broken], [new FixProblemGroup(FixCheckOutcome.BrokenCode, 1, [broken])]) with
            {
                FixAllProblems = [fixAll],
            }));

        clean.Should().NotContain("Problems");
        withProblems.Should().Contain("Problems")
            .And.Contain("XAnalyzer threw InvalidOperationException: Boom")
            .And.Contain("      at Atc.Analyzer.XAnalyzer.Analyze() in XAnalyzer.cs:line 42")
            .And.Contain("broken code (1 of 2 checked)")
            .And.Contain("CS1002 ; expected")
            .And.Contain("Fix All")
            .And.Contain("ATC240 still reports 2 times");
    }

    [Fact]
    public void Render_OmittedShapes_Line()
    {
        var output = Render(Report(showFixes: false, [], Rule("ATC240", TestHits.CreateMany("a.cs", 1)) with { OmittedShapeCount = 3, OmittedShapeHitCount = 7 }));

        output.Should().Contain("... and 3 more shapes (7 hits)");
    }

    [Fact]
    public void Render_MultiLineShape_ShowsEveryLine()
    {
        var hit = TestHits.Create("a.cs", 1, "// Line one.\n// TODO: two");

        var output = Render(Report(showFixes: false, [], Rule("ATC240", [hit])));

        output.Should().Contain("// w.").And.Contain("// w: w");
        output.Should().Contain("Shape (1 hit):").And.Contain("1 hit in 1 file");
    }

    [Fact]
    public void Render_Output_HasNoAnsiEscapes()
    {
        var output = Render(Report(showFixes: false, [], Rule("ATC240", TestHits.CreateMany("a.cs", 2))));

        output.Should().NotContain("\u001b");
    }

    private static FixCheckResult Ok()
        => new(FixCheckOutcome.Ok, Detail: null, Preview: [], TriggeredRuleIds: []);

    private static RuleTestReport Report(
        bool showFixes,
        ImmutableArray<RuleError> errors,
        params RuleReport[] rules)
        => new(
            @"D:\repo",
            ProjectCount: 2,
            FileCount: 10,
            rules.Select(rule => rule.RuleId).ToImmutableArray(),
            showFixes,
            TimeSpan.FromSeconds(1.5),
            [.. rules],
            errors);

    private static RuleReport Rule(
        string ruleId,
        IReadOnlyList<RuleHit> hits,
        IReadOnlyList<CheckedHit>? checkedHits = null,
        IReadOnlyList<FixProblemGroup>? problems = null)
        => new(
            ruleId,
            $"Title of {ruleId}",
            HasFix: true,
            hits.Count,
            hits.Count(hit => hit.IsUncertain),
            hits.Select(hit => hit.RelativePath).Distinct(StringComparer.Ordinal).Count(),
            HitSelection.GroupByShape(hits, examples: 2),
            OmittedShapeCount: 0,
            OmittedShapeHitCount: 0,
            [.. checkedHits ?? []],
            [.. problems ?? []],
            FixAllProblems: []);

    private static string Render(
        RuleTestReport report,
        int width = 200)
    {
        using var console = new TestConsole();
        console.Width(width);
        new ReportRenderer(console).Render(report);
        return console.Output;
    }

    private static string[] Lines(string output)
        => output.ReplaceLineEndings("\n").Split('\n');

    private static List<string> SummaryCells(
        string output,
        string ruleId)
    {
        var row = Lines(output).First(line => line.Contains($"Title of {ruleId}", StringComparison.Ordinal));
        return row
            .Split(['│', '|'], StringSplitOptions.TrimEntries)
            .Where(cell => cell.Length > 0)
            .ToList();
    }

    private static string CaretLineUnder(
        string output,
        string sourceLine)
    {
        var lines = Lines(output);
        var index = Array.FindIndex(lines, line => line.TrimEnd().EndsWith(sourceLine, StringComparison.Ordinal));
        index.Should().BeGreaterThanOrEqualTo(0);

        var prefixLength = lines[index].TrimEnd().Length - sourceLine.Length;
        return lines[index + 1][prefixLength..].TrimEnd();
    }
}