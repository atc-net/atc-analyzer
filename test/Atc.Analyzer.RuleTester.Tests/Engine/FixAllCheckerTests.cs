namespace Atc.Analyzer.RuleTester.Tests.Engine;

public sealed class FixAllCheckerTests
{
    private const string ThreeBadClassesSource =
        """
        namespace N;

        public class BadOne
        {
        }

        public class BadTwo
        {
        }

        public class BadThree
        {
        }
        """;

    [Fact]
    public async Task FixAll_BatchRename_PassesAsNull()
        => (await CheckBadClassesAsync(new RenameFix())).Should().BeNull();

    [Fact]
    public async Task FixAll_FirstOnly_IsNotResolved()
    {
        var problem = await CheckBadClassesAsync(new RenameFix { FixAll = new FirstOnlyFixAllProvider() });

        problem.Should().NotBeNull();
        problem.RuleId.Should().Be(BadClassAnalyzer.RuleId);
        problem.RelativePath.Should().Be(Path.Combine("A", "Bad.cs"));
        problem.Outcome.Should().Be(FixCheckOutcome.NotResolved);
        problem.Detail.Should().Contain("TST001").And.Contain("2");
    }

    [Fact]
    public async Task FixAll_FixedCodeCrashesARule_IsException()
    {
        using var folder = new TempFolder();
        folder.Write("A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        folder.Write("A/Bad.cs", ThreeBadClassesSource);

        using var workspace = new AdhocWorkspace();
        var catalog = new RuleCatalog([new BadClassAnalyzer(), new GoodThrowingAnalyzer()], [new RenameFix()]);
        var problem = await CheckFixAllAsync(workspace, folder, catalog, expectedHits: 3);

        problem.Should().NotBeNull();
        problem.Outcome.Should().Be(FixCheckOutcome.Exception);
        problem.Detail.Should().Be("GoodThrowingAnalyzer threw InvalidOperationException on the fixed code: Broken on fixed code");
    }

    [Fact]
    public async Task FixAll_FixWithDocumentationError_IsBrokenCode()
    {
        var problem = await CheckBadClassesAsync(new WrongParamTagFix());

        problem.Should().NotBeNull();
        problem.Outcome.Should().Be(FixCheckOutcome.BrokenCode);
        problem.Detail.Should().Contain("CS1572");
    }

    [Fact]
    public async Task FixAll_FixThrowingItsOwnCancellation_IsException()
    {
        var problem = await CheckBadClassesAsync(new CancelingFix());

        problem.Should().NotBeNull();
        problem.Outcome.Should().Be(FixCheckOutcome.Exception);
    }

    [Fact]
    public async Task FixAll_Throwing_IsException()
    {
        var problem = await CheckBadClassesAsync(new RenameFix { FixAll = new ThrowingFixAllProvider() });

        problem.Should().NotBeNull();
        problem.Outcome.Should().Be(FixCheckOutcome.Exception);
        problem.Detail.Should().StartWith("InvalidOperationException: Broken Fix All");
    }

    [Fact]
    public async Task FixAll_Breaking_IsBrokenCode()
    {
        var problem = await CheckBadClassesAsync(new BreakingFix());

        problem.Should().NotBeNull();
        problem.Outcome.Should().Be(FixCheckOutcome.BrokenCode);
    }

    [Fact]
    public async Task FixAll_NoFixAllProvider_IsNull()
        => (await CheckBadClassesAsync(new KeepingFix { FixAll = null })).Should().BeNull();

    [Fact]
    public async Task FixAll_NoFixOffered_IsNull()
        => (await CheckBadClassesAsync(new NoActionFix())).Should().BeNull();

    [Fact]
    public async Task FixAll_Atc240ThreeComments_PassesAsNull()
    {
        using var folder = new TempFolder();
        folder.Write("A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        folder.Write(
            "A/Sample.cs",
            """
            namespace N;

            public class Sample
            {
                // Gets the total.
                public int Total() => 1;

                // Gets the count.
                public int Count() => 2;

                // Gets the name.
                public string Name() => "x";
            }
            """);

        using var workspace = new AdhocWorkspace();
        var problem = await CheckFixAllAsync(workspace, folder, RuleTestHelper.AtcCatalog.Filter(["ATC240"]), expectedHits: 3);

        problem.Should().BeNull();
    }

    private static async Task<FixAllProblem?> CheckBadClassesAsync(FakeFixProvider fix)
    {
        using var folder = new TempFolder();
        folder.Write("A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        folder.Write("A/Bad.cs", ThreeBadClassesSource);

        using var workspace = new AdhocWorkspace();
        return await CheckFixAllAsync(workspace, folder, new RuleCatalog([new BadClassAnalyzer()], [fix]), expectedHits: 3);
    }

    private static async Task<FixAllProblem?> CheckFixAllAsync(
        AdhocWorkspace workspace,
        TempFolder folder,
        RuleCatalog catalog,
        int expectedHits)
    {
        var (solution, run) = await RuleTestHelper.RunAsync(workspace, folder, catalog);
        run.Hits.Should().HaveCount(expectedHits);

        var checker = new FixChecker(catalog, RuleTestHelper.AtcCatalog, folder.Path);
        return await checker.CheckFixAllAsync(
            solution,
            run.Hits[0].RuleId,
            run.Hits[0].DocumentId,
            run.Hits,
            TestContext.Current.CancellationToken);
    }
}