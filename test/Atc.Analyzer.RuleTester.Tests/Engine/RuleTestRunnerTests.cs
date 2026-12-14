namespace Atc.Analyzer.RuleTester.Tests.Engine;

public sealed class RuleTestRunnerTests
{
    private const string OneSource =
        """
        namespace N;

        public class One
        {
            // Gets the total.
            public int Total() => 1;

            // Gets the count.
            public int Count() => 2;

            // Copyright (c) X
            public class Nested
            {
            }
        }
        """;

    private const string TwoSource =
        """
        namespace N;

        public class Two
        {
            // Gets the name.
            public string Name() => "x";

            // Gets the size.
            public int Size() => 3;
        }
        """;

    [Fact]
    public async Task Run_CountsHitsFilesAndShapes()
    {
        using var folder = CreateFolder();

        var report = await RunAsync(folder, Options(folder) with { RuleIds = ["ATC240"] });

        report.ProjectCount.Should().Be(1);
        report.FileCount.Should().Be(2);
        report.RuleIds.Should().Equal("ATC240");

        var rule = report.Rules.Should().ContainSingle().Subject;
        rule.RuleId.Should().Be("ATC240");
        rule.Title.Should().NotBeNullOrWhiteSpace();
        rule.HitCount.Should().Be(5);
        rule.UncertainCount.Should().Be(0);
        rule.FileCount.Should().Be(2);
        rule.Shapes.Select(shape => (shape.Shape, shape.Hits.Length)).Should().Equal(("// w.", 4), ("// w (w) w", 1));
        rule.OmittedShapeCount.Should().Be(0);
    }

    [Fact]
    public async Task Run_WithoutShowFixes_ChecksNothing()
    {
        using var folder = CreateFolder();

        var report = await RunAsync(folder, Options(folder) with { RuleIds = ["ATC240"] });

        report.ShowFixes.Should().BeFalse();
        report.Rules[0].FixesChecked.Should().Be(0);
        report.Rules[0].CheckedHits.Should().BeEmpty();
    }

    [Fact]
    public async Task Run_WithShowFixes_ChecksEveryShownExample()
    {
        using var folder = CreateFolder();
        var progress = new ListProgress();

        var report = await RunAsync(
            folder,
            Options(folder) with { RuleIds = ["ATC240"], ShowFixes = true, Examples = 1, MaxFixChecks = 1 },
            progress);

        var rule = report.Rules[0];
        var shownExamples = rule.Shapes.SelectMany(shape => shape.Examples).ToList();
        shownExamples.Should().HaveCount(2);
        rule.FixesChecked.Should().Be(2);
        rule.CheckedHits.Select(checkedHit => checkedHit.Hit).Should().BeEquivalentTo(shownExamples);
        rule.CheckedHits.Should().OnlyContain(checkedHit => checkedHit.Result.Outcome == FixCheckOutcome.Ok);
        rule.FixProblems.Should().BeEmpty();
        rule.FixAllProblems.Should().BeEmpty();
        progress.Messages.Should().ContainInOrder("Reading files", "Running rules", "Checking fixes (2/2)");
    }

    [Fact]
    public async Task Run_MaxShapes_ReportsOmitted()
    {
        using var folder = CreateFolder();

        var report = await RunAsync(folder, Options(folder) with { RuleIds = ["ATC240"], MaxShapes = 1 });

        var rule = report.Rules[0];
        rule.HitCount.Should().Be(5);
        rule.Shapes.Should().ContainSingle();
        rule.OmittedShapeCount.Should().Be(1);
        rule.OmittedShapeHitCount.Should().Be(1);
    }

    [Fact]
    public async Task Run_SelectedRuleWithoutHits_IsListed()
    {
        using var folder = CreateFolder();

        var report = await RunAsync(folder, Options(folder) with { RuleIds = ["ATC301", "ATC240"] });

        report.Rules.Select(rule => rule.RuleId).Should().Equal("ATC240", "ATC301");
        report.Rules[1].HitCount.Should().Be(0);
        report.Rules[1].Shapes.Should().BeEmpty();
    }

    [Fact]
    public async Task Run_AllRules_WhenNoneSelected()
    {
        using var folder = CreateFolder();

        var report = await RunAsync(folder, Options(folder));

        report.Rules.Select(rule => rule.RuleId).Should().Equal(RuleTestHelper.AtcCatalog.Rules.Select(rule => rule.Id));
    }

    [Fact]
    public async Task Run_UnknownRule_Throws()
    {
        using var folder = CreateFolder();

        var options = Options(folder) with { RuleIds = ["ATC999"] };
        var runner = new RuleTestRunner(RuleTestHelper.AtcCatalog);

        var act = () => runner.RunAsync(options, progress: null, TestContext.Current.CancellationToken);

        await act.Should().ThrowAsync<ArgumentException>().WithMessage("*ATC999*");
    }

    [Fact]
    public async Task Run_FixProblems_AreGrouped()
    {
        using var folder = new TempFolder();
        folder.Write("A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        folder.Write("A/Bad.cs", "namespace N;\n\npublic class BadOne\n{\n}\n\npublic class BadTwo\n{\n}\n\npublic class BadThree\n{\n}");

        var runner = new RuleTestRunner(new RuleCatalog([new BadClassAnalyzer()], [new KeepingFix()]));
        var report = await runner.RunAsync(Options(folder) with { ShowFixes = true }, progress: null, TestContext.Current.CancellationToken);

        var rule = report.Rules.Should().ContainSingle().Subject;
        var group = rule.FixProblems.Should().ContainSingle().Subject;
        group.Outcome.Should().Be(FixCheckOutcome.NotResolved);
        group.Count.Should().Be(3);
        group.Examples.Should().HaveCount(2);
        rule.FixAllProblems.Should().ContainSingle().Which.Outcome.Should().Be(FixCheckOutcome.NotResolved);
        rule.FixProblemCount.Should().Be(4);
    }

    [Fact]
    public async Task Run_DoesNotWriteToFolder()
    {
        using var folder = CreateFolder();
        var before = Snapshot(folder.Path);

        await RunAsync(folder, Options(folder) with { ShowFixes = true, MaxFixChecks = 0 });

        Snapshot(folder.Path).Should().Equal(before);
    }

    private static TempFolder CreateFolder()
    {
        var folder = new TempFolder();
        folder.Write("A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        folder.Write("A/One.cs", OneSource);
        folder.Write("A/Two.cs", TwoSource);
        return folder;
    }

    private static RuleTesterOptions Options(TempFolder folder)
        => new(folder.Path, RuleIds: [], ShowFixes: false, Examples: 2, MaxShapes: 50, MaxFixChecks: 200);

    private static Task<RuleTestReport> RunAsync(
        TempFolder folder,
        RuleTesterOptions options,
        IProgress<string>? progress = null)
        => new RuleTestRunner(RuleTestHelper.AtcCatalog).RunAsync(
            options with { Folder = folder.Path },
            progress,
            TestContext.Current.CancellationToken);

    private static List<string> Snapshot(string path)
        => Directory
            .EnumerateFiles(path, "*", SearchOption.AllDirectories)
            .Order(StringComparer.Ordinal)
            .Select(file => $"{file} {File.GetLastWriteTimeUtc(file).Ticks}")
            .ToList();

    private sealed class ListProgress : IProgress<string>
    {
        private readonly List<string> messages = [];

        public IReadOnlyList<string> Messages
        {
            get
            {
                lock (messages)
                {
                    return messages.ToList();
                }
            }
        }

        public void Report(string value)
        {
            lock (messages)
            {
                messages.Add(value);
            }
        }
    }
}