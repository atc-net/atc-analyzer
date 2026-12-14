namespace Atc.Analyzer.RuleTester.Tests.Engine;

public sealed class RuleRunnerTests
{
    private const string SampleSource =
        """
        public class Sample
        {
            // Gets the total.
            public int Total() => 1;
        }
        """;

    [Fact]
    public async Task Run_ReportsHitWithRelativePathLineAndColumn()
    {
        using var folder = new TempFolder();
        folder.Write("src/A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        folder.Write("src/A/Sample.cs", SampleSource);

        using var workspace = new AdhocWorkspace();
        var (_, result) = await RuleTestHelper.RunAsync(workspace, folder, RuleTestHelper.AtcCatalog.Filter(["ATC240"]));

        var hit = result.Hits.Should().ContainSingle().Subject;
        hit.RuleId.Should().Be("ATC240");
        hit.RelativePath.Should().Be(Path.Combine("src", "A", "Sample.cs"));
        hit.Line.Should().Be(3);
        hit.Column.Should().Be(5);
        hit.ReportedText.Should().Be("// Gets the total.");
        hit.SourceLine.Should().Be("    // Gets the total.");
        hit.HighlightStart.Should().Be(4);
        hit.HighlightLength.Should().Be(18);
        hit.IsUncertain.Should().BeFalse();
        hit.Message.Should().NotBeNullOrWhiteSpace();
        result.Errors.Should().BeEmpty();
    }

    [Fact]
    public async Task Run_CrlfFileWithBom_LineAndColumnAreRight()
    {
        using var folder = new TempFolder();
        folder.Write("src/A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        var path = folder.Write("src/A/Sample.cs", string.Empty);
        await File.WriteAllTextAsync(
            path,
            SampleSource.ReplaceLineEndings("\r\n"),
            new UTF8Encoding(encoderShouldEmitUTF8Identifier: true),
            TestContext.Current.CancellationToken);

        using var workspace = new AdhocWorkspace();
        var (_, result) = await RuleTestHelper.RunAsync(workspace, folder, RuleTestHelper.AtcCatalog.Filter(["ATC240"]));

        var hit = result.Hits.Should().ContainSingle().Subject;
        hit.Line.Should().Be(3);
        hit.Column.Should().Be(5);
        hit.SourceLine.Should().Be("    // Gets the total.");
        hit.HighlightStart.Should().Be(4);
    }

    [Fact]
    public async Task Run_RuleTurnedOffInEditorConfig_StillReports()
    {
        using var folder = new TempFolder();
        folder.Write(".editorconfig", "root = true\n\n[*.cs]\ndotnet_diagnostic.ATC240.severity = none\ndotnet_analyzer_diagnostic.severity = none\n");
        folder.Write("A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        folder.Write("A/Sample.cs", SampleSource);

        using var workspace = new AdhocWorkspace();
        var (_, result) = await RuleTestHelper.RunAsync(workspace, folder, RuleTestHelper.AtcCatalog.Filter(["ATC240"]));

        result.Hits.Should().ContainSingle();
    }

    [Fact]
    public async Task Run_PragmaSuppression_IsHonored()
    {
        using var folder = new TempFolder();
        folder.Write("A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        folder.Write("A/Bad.cs", "#pragma warning disable TST001\npublic class BadOne\n{\n}");

        using var workspace = new AdhocWorkspace();
        var (_, result) = await RuleTestHelper.RunAsync(workspace, folder, new RuleCatalog([new BadClassAnalyzer()], []));

        result.Hits.Should().BeEmpty();
    }

    [Theory]
    [InlineData(false, 1)]
    [InlineData(true, 0)]
    public async Task Run_EditorConfigOption_IsHonored(
        bool turnOff,
        int expectedHits)
    {
        using var folder = new TempFolder();
        if (turnOff)
        {
            folder.Write(".editorconfig", "root = true\n\n[*.cs]\ndotnet_diagnostic.TST001.report = false\n");
        }

        folder.Write("A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        folder.Write("A/Bad.cs", "public class BadOne\n{\n}\n\npublic class Good\n{\n}");

        using var workspace = new AdhocWorkspace();
        var (_, result) = await RuleTestHelper.RunAsync(workspace, folder, new RuleCatalog([new BadClassAnalyzer()], []));

        result.Hits.Should().HaveCount(expectedHits);
    }

    [Fact]
    public async Task Run_UnresolvedNameInHit_IsUncertain()
    {
        using var folder = new TempFolder();
        folder.Write("A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        folder.Write(
            "A/Calls.cs",
            """
            public class Calls
            {
                public void Run()
                {
                    UnknownType.Create();
                    System.Math.Abs(1);
                }
            }
            """);

        using var workspace = new AdhocWorkspace();
        var (_, result) = await RuleTestHelper.RunAsync(workspace, folder, new RuleCatalog([new InvocationAnalyzer()], []));

        result.Hits.Should().HaveCount(2);
        result.Hits.Single(hit => hit.ReportedText.StartsWith("UnknownType", StringComparison.Ordinal)).IsUncertain.Should().BeTrue();
        result.Hits.Single(hit => hit.ReportedText.StartsWith("System", StringComparison.Ordinal)).IsUncertain.Should().BeFalse();
    }

    [Fact]
    public async Task Run_AnalyzerException_BecomesRuleError()
    {
        using var folder = new TempFolder();
        folder.Write("A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        folder.Write("A/One.cs", "public class One\n{\n}\n\npublic class Two\n{\n}");

        using var workspace = new AdhocWorkspace();
        var (_, result) = await RuleTestHelper.RunAsync(
            workspace,
            folder,
            new RuleCatalog([new ThrowingAnalyzer(), new BadClassAnalyzer()], []));

        var error = result.Errors.Should().ContainSingle().Subject;
        error.RuleId.Should().Be(ThrowingAnalyzer.RuleId);
        error.Message.Should().Contain("InvalidOperationException").And.Contain("Broken rule");
        result.Hits.Should().BeEmpty();
    }

    [Fact]
    public async Task Run_AnalyzerException_ErrorHasCountFirstPlaceAndStackFrame()
    {
        using var folder = new TempFolder();
        folder.Write("A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        folder.Write("A/Two.cs", "public class Two\n{\n}");
        folder.Write("A/One.cs", "public class One\n{\n}\n\npublic class Three\n{\n}");

        using var workspace = new AdhocWorkspace();
        var (_, result) = await RuleTestHelper.RunAsync(workspace, folder, new RuleCatalog([new ThrowingAnalyzer()], []));

        var error = result.Errors.Should().ContainSingle().Subject;
        error.Message.Should().Be($"ThrowingAnalyzer threw InvalidOperationException: Broken rule - 3 times, first at {Path.Combine("A", "One.cs")}:1:1");
        error.Detail.Should().StartWith("at Atc.Analyzer.RuleTester.Tests.Fakes.ThrowingAnalyzer");
    }

    [Fact]
    public async Task Run_DuplicateDiagnostics_AreReportedOnceWithRuleError()
    {
        using var folder = new TempFolder();
        folder.Write("A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        folder.Write("A/Two.cs", "public class One\n{\n}\n\npublic class Two\n{\n}");

        using var workspace = new AdhocWorkspace();
        var (_, result) = await RuleTestHelper.RunAsync(workspace, folder, new RuleCatalog([new DuplicateAnalyzer()], []));

        result.Hits.Select(hit => hit.Line).Should().Equal(1, 5);
        var error = result.Errors.Should().ContainSingle().Subject;
        error.RuleId.Should().Be(DuplicateAnalyzer.RuleId);
        error.Message.Should().Be($"Reported 2 duplicate diagnostics, first at {Path.Combine("A", "Two.cs")}:1:14");
    }

    [Fact]
    public async Task Run_HitInExtensionBlock_IsReportedOnce()
    {
        // Roslyn 4.14 ran syntax node actions three times inside a C# 14 extension block
        using var folder = new TempFolder();
        folder.Write("A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        folder.Write(
            "A/X.cs",
            """
            public static class X
            {
                extension(int value)
                {
                    public int Twice() => Call(value);
                }

                private static int Call(int value) => value * 2;
            }
            """);

        using var workspace = new AdhocWorkspace();
        var (_, result) = await RuleTestHelper.RunAsync(workspace, folder, new RuleCatalog([new CallAnalyzer()], []));

        result.Hits.Select(hit => hit.Line).Should().Equal(5);
        result.Errors.Should().BeEmpty();
    }

    [Fact]
    public async Task Run_ImplicitUsingsDocument_IsNeverReported()
    {
        using var folder = new TempFolder();
        folder.Write(
            "A/A.csproj",
            """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <ImplicitUsings>enable</ImplicitUsings>
              </PropertyGroup>
            </Project>
            """);
        folder.Write("A/X.cs", "using System.Text;\n\npublic class X\n{\n}");

        using var workspace = new AdhocWorkspace();
        var (_, result) = await RuleTestHelper.RunAsync(workspace, folder, new RuleCatalog([new UsingDirectiveAnalyzer()], []));

        var hit = result.Hits.Should().ContainSingle().Subject;
        hit.RelativePath.Should().Be(Path.Combine("A", "X.cs"));
    }

    [Fact]
    public async Task Run_SortsByRuleThenPathThenPosition()
    {
        using var folder = new TempFolder();
        folder.Write("A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        folder.Write("A/b.cs", "public class BadB\n{\n    public void M() => System.Math.Abs(1);\n}");
        folder.Write("A/a.cs", "public class Good\n{\n}\n\npublic class BadA2\n{\n}\n\npublic class BadA1\n{\n}");

        using var workspace = new AdhocWorkspace();
        var (_, result) = await RuleTestHelper.RunAsync(
            workspace,
            folder,
            new RuleCatalog([new InvocationAnalyzer(), new BadClassAnalyzer()], []));

        result.Hits.Select(hit => $"{hit.RuleId} {Path.GetFileName(hit.RelativePath)}:{hit.Line}").Should().Equal(
            "TST001 a.cs:5",
            "TST001 a.cs:9",
            "TST001 b.cs:1",
            "TST003 b.cs:3");
    }
}