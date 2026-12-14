namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// The parts of a <c>.csproj</c> file that the rule tester uses.
/// </summary>
/// <param name="Sdk">The project SDK, such as <c>Microsoft.NET.Sdk</c>.</param>
/// <param name="ImplicitUsings">Whether <c>ImplicitUsings</c> is enabled.</param>
/// <param name="Usings">The <c>&lt;Using Include="..."/&gt;</c> items.</param>
/// <param name="RemovedUsings">The <c>&lt;Using Remove="..."/&gt;</c> items.</param>
/// <param name="ProjectReferences">The full, normalized paths of the referenced project files.</param>
internal sealed record ProjectFileInfo(
    string Sdk,
    bool ImplicitUsings,
    ImmutableArray<ProjectUsing> Usings,
    ImmutableArray<string> RemovedUsings,
    ImmutableArray<string> ProjectReferences)
{
    /// <summary>
    /// The SDK used when a project file names none.
    /// </summary>
    public const string DefaultSdk = "Microsoft.NET.Sdk";

    /// <summary>
    /// Gets the information used for files without a project, and for a project file that cannot be read.
    /// </summary>
    public static ProjectFileInfo Default { get; } = new(
        DefaultSdk,
        ImplicitUsings: false,
        Usings: [],
        RemovedUsings: [],
        ProjectReferences: []);
}