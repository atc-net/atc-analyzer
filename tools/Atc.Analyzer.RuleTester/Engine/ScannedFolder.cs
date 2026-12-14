namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// The result of scanning a folder: its projects and the <c>.editorconfig</c> files that apply to it.
/// </summary>
/// <param name="RootPath">The full path of the scanned folder.</param>
/// <param name="Projects">The projects with at least one source file, sorted by name.</param>
/// <param name="EditorConfigFiles">
/// The full paths of the <c>.editorconfig</c> files inside the folder, and above it up to the first with <c>root = true</c>.
/// </param>
internal sealed record ScannedFolder(
    string RootPath,
    ImmutableArray<ScannedProject> Projects,
    ImmutableArray<string> EditorConfigFiles);