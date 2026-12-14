namespace Atc.Analyzer.RuleTester.Tests.Engine;

public sealed class FixCheckerTests
{
    private const string BadClassSource = "namespace N;\n\npublic class BadOne\n{\n}";

    [Fact]
    public async Task Check_Atc240Fix_IsOkWithPreview()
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
            }
            """);

        using var workspace = new AdhocWorkspace();
        var result = await CheckFirstHitAsync(workspace, folder, RuleTestHelper.AtcCatalog.Filter(["ATC240"]), RuleTestHelper.AtcCatalog);

        result.Outcome.Should().Be(FixCheckOutcome.Ok, result.Detail);
        result.TriggeredRuleIds.Should().BeEmpty();

        var document = result.Preview.Should().ContainSingle().Subject;
        document.RelativePath.Should().Be(Path.Combine("A", "Sample.cs"));
        document.IsNew.Should().BeFalse();
        document.Lines.Where(line => line.Kind == FixPreviewLineKind.Removed).Select(line => line.Text)
            .Should().Equal("    // Gets the total.");
        document.Lines.Where(line => line.Kind == FixPreviewLineKind.Added).Select(line => line.Text)
            .Should().Equal("    /// <summary>", "    /// Gets the total.", "    /// </summary>");
        document.Lines[0].Kind.Should().Be(FixPreviewLineKind.Context);
        document.Lines[^1].Kind.Should().Be(FixPreviewLineKind.Context);
    }

    [Fact]
    public async Task Check_Atc241MalformedXml_NoFixOffered()
    {
        using var folder = new TempFolder();
        folder.Write("A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        folder.Write(
            "A/Sample.cs",
            """
            namespace N;

            public class Sample
            {
                /// Returns a List<int> of ids
                public int[] Ids() => [];
            }
            """);

        using var workspace = new AdhocWorkspace();
        var result = await CheckFirstHitAsync(workspace, folder, RuleTestHelper.AtcCatalog.Filter(["ATC241"]), RuleTestHelper.AtcCatalog);

        result.Outcome.Should().Be(FixCheckOutcome.NoFixOffered);
        result.Preview.Should().BeEmpty();
    }

    [Fact]
    public async Task Check_RenameFix_IsOk()
    {
        var result = await CheckBadClassAsync(new RenameFix());

        result.Outcome.Should().Be(FixCheckOutcome.Ok, result.Detail);
        result.Preview.Single().Lines.Should().Contain(new FixPreviewLine(FixPreviewLineKind.Added, "public class GoodOne"));
    }

    [Fact]
    public async Task Check_ThrowingFix_IsException()
    {
        var result = await CheckBadClassAsync(new ThrowingFix());

        result.Outcome.Should().Be(FixCheckOutcome.Exception);
        result.Detail.Should().StartWith("InvalidOperationException: Broken fix");
    }

    [Fact]
    public async Task Check_BreakingFix_IsBrokenCode()
    {
        var result = await CheckBadClassAsync(new BreakingFix());

        result.Outcome.Should().Be(FixCheckOutcome.BrokenCode);
        result.Detail.Should().Contain("CS");
        result.Preview.Should().ContainSingle();
    }

    [Fact]
    public async Task Check_KeepingFix_IsNotResolved()
    {
        var result = await CheckBadClassAsync(new KeepingFix());

        result.Outcome.Should().Be(FixCheckOutcome.NotResolved);
        result.Detail.Should().Be("TST001 still reports at line 3");
    }

    [Fact]
    public async Task Check_CommentAddingFix_TriggersAtc240()
    {
        var result = await CheckBadClassAsync(new CommentAddingFix());

        result.Outcome.Should().Be(FixCheckOutcome.Ok, result.Detail);
        result.TriggeredRuleIds.Should().Equal("ATC240");
    }

    [Fact]
    public async Task Check_AddingDocumentFix_PreviewHasNewDocument()
    {
        var result = await CheckBadClassAsync(new AddingDocumentFix());

        result.Outcome.Should().Be(FixCheckOutcome.Ok, result.Detail);
        var added = result.Preview.Should().ContainSingle(document => document.IsNew).Subject;
        added.RelativePath.Should().Be(Path.Combine("A", "Added.cs"));
        added.Lines.Should().OnlyContain(line => line.Kind == FixPreviewLineKind.Added);
        added.Lines.Select(line => line.Text).Should().Equal(AddingDocumentFix.AddedText.Split('\n'));
    }

    [Fact]
    public async Task Check_NoActionFix_IsNoFixOffered()
    {
        var result = await CheckBadClassAsync(new NoActionFix());

        result.Outcome.Should().Be(FixCheckOutcome.NoFixOffered);
    }

    [Fact]
    public async Task Check_FixedCodeCrashesARule_IsException()
    {
        using var folder = new TempFolder();
        folder.Write("A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        folder.Write("A/Bad.cs", BadClassSource);

        using var workspace = new AdhocWorkspace();
        var catalog = new RuleCatalog([new BadClassAnalyzer(), new GoodThrowingAnalyzer()], [new RenameFix()]);
        var result = await CheckFirstHitAsync(workspace, folder, catalog, RuleTestHelper.AtcCatalog);

        result.Outcome.Should().Be(FixCheckOutcome.Exception);
        result.Detail.Should().Be("GoodThrowingAnalyzer threw InvalidOperationException on the fixed code: Broken on fixed code");
    }

    [Fact]
    public async Task Check_FixWithDocumentationError_IsBrokenCode()
    {
        var result = await CheckBadClassAsync(new WrongParamTagFix());

        result.Outcome.Should().Be(FixCheckOutcome.BrokenCode);
        result.Detail.Should().Contain("CS1572");
    }

    [Fact]
    public async Task Check_FixThrowingItsOwnCancellation_IsException()
    {
        var result = await CheckBadClassAsync(new CancelingFix());

        result.Outcome.Should().Be(FixCheckOutcome.Exception);
        result.Detail.Should().Be("OperationCanceledException: The fix gave up");
    }

    [Fact]
    public async Task Check_DeletingFix_NextHitAtDeletionPoint_IsOk()
    {
        using var folder = new TempFolder();
        folder.Write("A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        folder.Write("A/Usings.cs", "using System;\nusing System.Text;\n\nnamespace N;\n\npublic class C\n{\n}");

        using var workspace = new AdhocWorkspace();
        var result = await CheckFirstHitAsync(workspace, folder, new RuleCatalog([new UsingDirectiveAnalyzer()], [new RemoveUsingFix()]), RuleTestHelper.AtcCatalog);

        result.Outcome.Should().Be(FixCheckOutcome.Ok, result.Detail);
    }

    [Fact]
    public async Task Check_NestedHits_FixOfOuterLeavingInner_IsOk()
    {
        using var folder = new TempFolder();
        folder.Write("A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        folder.Write(
            "A/Calls.cs",
            "namespace N;\n\npublic static class C\n{\n    public static int Call(int value) => value;\n\n    public static int Done(int value) => value;\n\n    public static int Run() => Call(Call(1));\n}");

        using var workspace = new AdhocWorkspace();
        var result = await CheckFirstHitAsync(workspace, folder, new RuleCatalog([new CallAnalyzer()], [new RewriteCallFix()]), RuleTestHelper.AtcCatalog);

        result.Outcome.Should().Be(FixCheckOutcome.Ok, result.Detail);
        result.Preview.Single().Lines.Should().Contain(new FixPreviewLine(FixPreviewLineKind.Added, "    public static int Run() => Done(Call(2));"));
    }

    [Fact]
    public async Task Check_RuleWithoutFix_IsNoFixOffered()
    {
        using var folder = new TempFolder();
        folder.Write("A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        folder.Write("A/Bad.cs", BadClassSource);

        using var workspace = new AdhocWorkspace();
        var result = await CheckFirstHitAsync(workspace, folder, new RuleCatalog([new BadClassAnalyzer()], []), RuleTestHelper.AtcCatalog);

        result.Outcome.Should().Be(FixCheckOutcome.NoFixOffered);
    }

    private static async Task<FixCheckResult> CheckBadClassAsync(FakeFixProvider fix)
    {
        using var folder = new TempFolder();
        folder.Write("A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        folder.Write("A/Bad.cs", BadClassSource);

        using var workspace = new AdhocWorkspace();
        return await CheckFirstHitAsync(workspace, folder, new RuleCatalog([new BadClassAnalyzer()], [fix]), RuleTestHelper.AtcCatalog);
    }

    private static async Task<FixCheckResult> CheckFirstHitAsync(
        AdhocWorkspace workspace,
        TempFolder folder,
        RuleCatalog catalog,
        RuleCatalog triggerCatalog)
    {
        var (solution, run) = await RuleTestHelper.RunAsync(workspace, folder, catalog);
        run.Hits.Should().NotBeEmpty();

        var checker = new FixChecker(catalog, triggerCatalog, folder.Path);
        return await checker.CheckAsync(solution, run.Hits[0], TestContext.Current.CancellationToken);
    }
}