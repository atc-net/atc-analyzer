namespace Atc.Analyzer.RuleTester.Tests.Engine;

public sealed class ProjectFileReaderTests
{
    [Theory]
    [InlineData("enable", true)]
    [InlineData("true", true)]
    [InlineData("Enable", true)]
    [InlineData("disable", false)]
    public void Read_SdkAndImplicitUsings(
        string implicitUsings,
        bool expected)
    {
        using var folder = new TempFolder();
        var path = folder.Write(
            "A/A.csproj",
            $"""
             <Project Sdk="Microsoft.NET.Sdk.Web">
               <PropertyGroup>
                 <ImplicitUsings>{implicitUsings}</ImplicitUsings>
               </PropertyGroup>
             </Project>
             """);

        var info = ProjectFileReader.Read(path);

        info.Sdk.Should().Be("Microsoft.NET.Sdk.Web");
        info.ImplicitUsings.Should().Be(expected);
    }

    [Fact]
    public void Read_DirectoryBuildPropsChain_GivesImplicitUsingsAndUsings()
    {
        using var folder = new TempFolder();
        folder.Write(
            "Directory.Build.props",
            """
            <Project>
              <PropertyGroup>
                <ImplicitUsings>enable</ImplicitUsings>
              </PropertyGroup>
              <ItemGroup>
                <Using Include="Root.Namespace" />
              </ItemGroup>
            </Project>
            """);
        folder.Write("test/Directory.Build.props", ImportingProps("Test.Namespace"));
        var path = folder.Write("test/A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");

        var info = ProjectFileReader.Read(path);

        info.ImplicitUsings.Should().BeTrue();
        info.Usings.Select(item => item.Name).Should().Equal("Root.Namespace", "Test.Namespace");
    }

    [Fact]
    public void Read_ProjectFileImplicitUsings_WinsOverDirectoryBuildProps()
    {
        using var folder = new TempFolder();
        folder.Write("Directory.Build.props", "<Project><PropertyGroup><ImplicitUsings>enable</ImplicitUsings></PropertyGroup></Project>");
        var path = folder.Write(
            "A/A.csproj",
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><ImplicitUsings>disable</ImplicitUsings></PropertyGroup></Project>");

        ProjectFileReader.Read(path).ImplicitUsings.Should().BeFalse();
    }

    [Fact]
    public void Read_DirectoryBuildPropsWithoutImport_HidesTheOnesAbove()
    {
        using var folder = new TempFolder();
        folder.Write("Directory.Build.props", "<Project><ItemGroup><Using Include=\"Root.Namespace\" /></ItemGroup></Project>");
        folder.Write("test/Directory.Build.props", "<Project><ItemGroup><Using Include=\"Test.Namespace\" /></ItemGroup></Project>");
        var path = folder.Write("test/A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />");

        ProjectFileReader.Read(path).Usings.Select(item => item.Name).Should().Equal("Test.Namespace");
    }

    [Fact]
    public void Read_UsingItems()
    {
        using var folder = new TempFolder();
        var path = folder.Write(
            "A/A.csproj",
            """
            <Project Sdk="Microsoft.NET.Sdk">
              <ItemGroup>
                <Using Include="A.B" />
                <Using Include="C" Static="true" />
                <Using Include="D.E" Alias="F" />
                <Using Remove="System.IO" />
              </ItemGroup>
            </Project>
            """);

        var info = ProjectFileReader.Read(path);

        info.Usings.Should().Equal(
            new ProjectUsing("A.B", Alias: null, IsStatic: false),
            new ProjectUsing("C", Alias: null, IsStatic: true),
            new ProjectUsing("D.E", Alias: "F", IsStatic: false));

        info.RemovedUsings.Should().Equal("System.IO");
    }

    [Fact]
    public void Read_ProjectReferences_AreFullPaths()
    {
        using var folder = new TempFolder();
        var path = folder.Write(
            "src/A/A.csproj",
            """
            <Project Sdk="Microsoft.NET.Sdk">
              <ItemGroup>
                <ProjectReference Include="..\B\B.csproj" />
              </ItemGroup>
            </Project>
            """);

        var info = ProjectFileReader.Read(path);

        info.ProjectReferences.Should().Equal(Path.Combine(folder.Path, "src", "B", "B.csproj"));
    }

    [Fact]
    public void Read_DefaultSdkWhenMissing()
    {
        using var folder = new TempFolder();
        var path = folder.Write("A/A.csproj", "<Project ToolsVersion=\"15.0\" />");

        var info = ProjectFileReader.Read(path);

        info.Sdk.Should().Be("Microsoft.NET.Sdk");
    }

    [Fact]
    public void Read_MalformedXml_ReturnsDefault()
    {
        using var folder = new TempFolder();
        var path = folder.Write("A/A.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\"");

        var info = ProjectFileReader.Read(path);

        info.Should().Be(ProjectFileInfo.Default);
    }

    // An inner Directory.Build.props that imports the one above, as atc-net repositories do
    private static string ImportingProps(string usingNamespace)
        => $"""
            <Project>
              <Import Project="$([MSBuild]::GetDirectoryNameOfFileAbove($(MSBuildThisFileDirectory).., Directory.Build.props))\Directory.Build.props" />
              <ItemGroup>
                <Using Include="{usingNamespace}" />
              </ItemGroup>
            </Project>
            """;
}