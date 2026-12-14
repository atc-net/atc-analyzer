namespace Atc.Analyzer.RuleTester.Tests.Engine;

public sealed class WorkspaceBuilderTests
{
    [Fact]
    public async Task Build_ProjectReference_MakesTypeKnown()
    {
        using var folder = new TempFolder();
        folder.Write("B/B.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        folder.Write("B/Helper.cs", "namespace B;\n\npublic class Helper\n{\n}");
        folder.Write(
            "A/A.csproj",
            """
            <Project Sdk="Microsoft.NET.Sdk">
              <ItemGroup>
                <ProjectReference Include="..\B\B.csproj" />
              </ItemGroup>
            </Project>
            """);
        folder.Write("A/Use.cs", "using B;\n\npublic class Use\n{\n    public Helper Value { get; } = new();\n}");

        using var workspace = new AdhocWorkspace();
        var solution = WorkspaceBuilder.Build(workspace, FolderScanner.Scan(folder.Path));

        var project = solution.Projects.Single(p => p.Name == Path.Combine("A", "A.csproj"));
        var compilation = await project.GetCompilationAsync(TestContext.Current.CancellationToken);

        compilation.GetDiagnostics(TestContext.Current.CancellationToken)
            .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
            .Should().BeEmpty();
    }

    [Fact]
    public void Build_ProjectReferenceCycle_IsSkipped()
    {
        using var folder = new TempFolder();
        folder.Write("A/A.csproj", "<Project><ItemGroup><ProjectReference Include=\"..\\B\\B.csproj\" /></ItemGroup></Project>");
        folder.Write("A/A.cs", "class A { }");
        folder.Write("B/B.csproj", "<Project><ItemGroup><ProjectReference Include=\"..\\A\\A.csproj\" /></ItemGroup></Project>");
        folder.Write("B/B.cs", "class B { }");

        using var workspace = new AdhocWorkspace();
        var solution = WorkspaceBuilder.Build(workspace, FolderScanner.Scan(folder.Path));

        solution.Projects.Sum(project => project.ProjectReferences.Count()).Should().Be(1);
    }

    [Fact]
    public async Task Build_ImplicitUsings_MakeBclTypeKnown()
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
        folder.Write("A/X.cs", "public class X\n{\n    public List<int> Items { get; } = new();\n}");

        using var workspace = new AdhocWorkspace();
        var solution = WorkspaceBuilder.Build(workspace, FolderScanner.Scan(folder.Path));

        var project = solution.Projects.Single();
        project.Documents.Should().Contain(document =>
            document.FilePath == Path.Combine(folder.Path, "A", "obj", WorkspaceBuilder.ImplicitUsingsFileName));

        var compilation = await project.GetCompilationAsync(TestContext.Current.CancellationToken);

        compilation.GetDiagnostics(TestContext.Current.CancellationToken)
            .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
            .Should().BeEmpty();
    }

    [Fact]
    public void Build_DocumentsHaveFullPaths()
    {
        using var folder = new TempFolder();
        folder.Write("A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        var x = folder.Write("A/X.cs", "class X { }");
        var y = folder.Write("A/Sub/Y.cs", "class Y { }");

        using var workspace = new AdhocWorkspace();
        var solution = WorkspaceBuilder.Build(workspace, FolderScanner.Scan(folder.Path));

        solution.Projects.Single().Documents
            .Select(document => document.FilePath)
            .Should().BeEquivalentTo(x, y);
    }

    [Fact]
    public async Task Build_PreprocessorSymbols_AreThoseOfADebugBuildForTheRuntime()
    {
        using var folder = new TempFolder();
        folder.Write("A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        folder.Write(
            "A/X.cs",
            $$"""
            #if NET8_0_OR_GREATER
            class InNet8OrGreater { }
            #else
            class InOldFramework { }
            #endif
            #if NET{{Environment.Version.Major}}_0 && NETCOREAPP && NET
            class InRuntime { }
            #endif
            #if DEBUG && TRACE
            class InDebug { }
            #endif
            #if RELEASE
            class InRelease { }
            #endif
            """);

        using var workspace = new AdhocWorkspace();
        var solution = WorkspaceBuilder.Build(workspace, FolderScanner.Scan(folder.Path));

        var root = await solution.Projects.Single().Documents.Single().GetSyntaxRootAsync(TestContext.Current.CancellationToken);
        root.DescendantNodes().OfType<ClassDeclarationSyntax>()
            .Select(declaration => declaration.Identifier.ValueText)
            .Should().Equal("InNet8OrGreater", "InRuntime", "InDebug");
    }

    [Fact]
    public async Task Build_ReadsEncodingFromByteOrderMark()
    {
        using var folder = new TempFolder();
        folder.Write("A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        var path = folder.Write("A/X.cs", string.Empty);
        await File.WriteAllTextAsync(path, "// Æble\r\nclass X { }", new UTF8Encoding(encoderShouldEmitUTF8Identifier: true), TestContext.Current.CancellationToken);

        using var workspace = new AdhocWorkspace();
        var solution = WorkspaceBuilder.Build(workspace, FolderScanner.Scan(folder.Path));

        var text = await solution.Projects.Single().Documents.Single().GetTextAsync(TestContext.Current.CancellationToken);
        text.ToString().Should().Be("// Æble\r\nclass X { }");
    }

    [Fact]
    public async Task Build_EditorConfigIsAnAnalyzerConfigDocument()
    {
        using var folder = new TempFolder();
        var editorConfig = folder.Write(
            ".editorconfig",
            "root = true\n\n[*.cs]\ndotnet_diagnostic.ATC201.max_line_length = 120\ndotnet_diagnostic.ATC240.severity = none\n");
        folder.Write("A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        folder.Write("A/X.cs", "class X { }");

        using var workspace = new AdhocWorkspace();
        var solution = WorkspaceBuilder.Build(workspace, FolderScanner.Scan(folder.Path));

        var project = solution.Projects.Single();
        var configDocument = project.AnalyzerConfigDocuments.Should().ContainSingle().Subject;
        configDocument.FilePath.Should().Be(editorConfig);

        var tree = await project.Documents.Single().GetSyntaxTreeAsync(TestContext.Current.CancellationToken);
        var options = project.AnalyzerOptions.AnalyzerConfigOptionsProvider.GetOptions(tree);
        options.TryGetValue("dotnet_diagnostic.ATC201.max_line_length", out var maxLineLength).Should().BeTrue();
        maxLineLength.Should().Be("120");
        options.TryGetValue("dotnet_diagnostic.ATC240.severity", out _).Should().BeFalse();
    }

    [Fact]
    public void StripRuleSeverities_RemovesAtcSeveritiesAndBulkSettings_KeepsOptions()
    {
        const string text = "root = true\r\n" +
                            "[*.cs]\r\n" +
                            "dotnet_diagnostic.ATC240.severity = none\r\n" +
                            "  DOTNET_DIAGNOSTIC.atc201.SEVERITY=warning\r\n" +
                            "dotnet_diagnostic.ATC201.max_line_length = 120\r\n" +
                            "dotnet_diagnostic.CA1000.severity = none\r\n" +
                            "dotnet_analyzer_diagnostic.category-Style.severity = none\r\n" +
                            "dotnet_analyzer_diagnostic.severity = none";

        var stripped = WorkspaceBuilder.StripRuleSeverities(text);

        stripped.Should().Be(
            "root = true\r\n" +
            "[*.cs]\r\n" +
            "dotnet_diagnostic.ATC201.max_line_length = 120\r\n" +
            "dotnet_diagnostic.CA1000.severity = none\r\n");
    }
}