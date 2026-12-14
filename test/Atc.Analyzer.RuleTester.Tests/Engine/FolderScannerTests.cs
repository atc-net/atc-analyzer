namespace Atc.Analyzer.RuleTester.Tests.Engine;

public sealed class FolderScannerTests
{
    [Fact]
    public void Scan_SkipsBuildAndDotFolders()
    {
        using var folder = new TempFolder();
        folder.Write("src/A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        folder.Write("src/A/A.cs", "class A { }");
        folder.Write("src/A/bin/B.cs", "class B { }");
        folder.Write("src/A/obj/O.cs", "class O { }");
        folder.Write("src/A/node_modules/N.cs", "class N { }");
        folder.Write("src/A/TestResults/T.cs", "class T { }");
        folder.Write(".git/G.cs", "class G { }");
        folder.Write("src/.vs/V.cs", "class V { }");

        var scanned = FolderScanner.Scan(folder.Path);

        var files = scanned.Projects
            .SelectMany(project => project.SourceFiles)
            .Select(file => Path.GetFileName(file))
            .ToList();

        files.Should().Equal("A.cs");
    }

    [Fact]
    public void Scan_GroupsFilesUnderNearestProject()
    {
        using var folder = new TempFolder();
        folder.Write("src/A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        var x = folder.Write("src/A/X.cs", "class X { }");
        var y = folder.Write("src/A/Sub/Y.cs", "class Y { }");
        folder.Write("src/A/Nested/N.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        var z = folder.Write("src/A/Nested/Z.cs", "class Z { }");

        var scanned = FolderScanner.Scan(folder.Path);

        scanned.Projects.Select(project => project.Name).Should().Equal(
            Path.Combine("src", "A", "A.csproj"),
            Path.Combine("src", "A", "Nested", "N.csproj"));

        scanned.Projects[0].SourceFiles.Should().Equal(y, x);
        scanned.Projects[1].SourceFiles.Should().Equal(z);
        scanned.Projects[1].DirectoryPath.Should().Be(Path.Combine(folder.Path, "src", "A", "Nested"));
    }

    [Fact]
    public void Scan_FilesWithoutProject_FormNoProjectGroup()
    {
        using var folder = new TempFolder();
        var tool = folder.Write("scripts/Tool.cs", "class Tool { }");

        var scanned = FolderScanner.Scan(folder.Path);

        scanned.Projects.Should().ContainSingle();
        scanned.Projects[0].Name.Should().Be("(no project)");
        scanned.Projects[0].ProjectFilePath.Should().BeNull();
        scanned.Projects[0].ProjectFile.Should().Be(ProjectFileInfo.Default);
        scanned.Projects[0].SourceFiles.Should().Equal(tool);
    }

    [Fact]
    public void Scan_FolderInsideProject_UsesProjectAbove()
    {
        using var folder = new TempFolder();
        var projectFile = folder.Write("A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        folder.Write("A/Outside.cs", "class Outside { }");
        var inside = folder.Write("A/Sub/Inside.cs", "class Inside { }");

        var scanned = FolderScanner.Scan(Path.Combine(folder.Path, "A", "Sub"));

        scanned.Projects.Should().ContainSingle();
        scanned.Projects[0].ProjectFilePath.Should().Be(projectFile);
        scanned.Projects[0].Name.Should().Be(Path.Combine("..", "A.csproj"));
        scanned.Projects[0].SourceFiles.Should().Equal(inside);
    }

    [Fact]
    public void Scan_IncludesEditorConfigsInsideAndAboveUpToRoot()
    {
        using var folder = new TempFolder();
        var aboveRoot = folder.Write(".editorconfig", "[*.cs]\n");
        var root = folder.Write("outer/.editorconfig", "root = true\n\n[*.cs]\n");
        var repository = folder.Write("outer/repo/.editorconfig", "[*.cs]\n");
        var inside = folder.Write("outer/repo/src/.editorconfig", "[*.cs]\n");
        folder.Write("outer/repo/src/A.cs", "class A { }");

        var scanned = FolderScanner.Scan(Path.Combine(folder.Path, "outer", "repo", "src"));

        scanned.EditorConfigFiles.Should().BeEquivalentTo(root, repository, inside);
        scanned.EditorConfigFiles.Should().NotContain(aboveRoot);
    }

    [Fact]
    public void Scan_SortsProjectsAndFilesOrdinally()
    {
        using var folder = new TempFolder();
        folder.Write("b/B.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        folder.Write("b/B.cs", "class BB { }");
        folder.Write("a/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        var second = folder.Write("a/b.cs", "class B { }");
        var first = folder.Write("a/C.cs", "class C { }");

        var scanned = FolderScanner.Scan(folder.Path);

        scanned.Projects.Select(project => project.Name).Should().Equal(
            Path.Combine("a", "A.csproj"),
            Path.Combine("b", "B.csproj"));

        scanned.Projects[0].SourceFiles.Should().Equal(first, second);
    }
}