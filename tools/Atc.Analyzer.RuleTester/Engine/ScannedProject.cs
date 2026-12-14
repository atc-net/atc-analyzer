namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// A project found in the scanned folder, with the source files that belong to it.
/// </summary>
/// <param name="Name">The path of the project file relative to the scanned folder, or <c>(no project)</c>.</param>
/// <param name="DirectoryPath">The folder of the project file, or the scanned folder for files without a project.</param>
/// <param name="ProjectFilePath">The full path of the project file, or <c>null</c> for files without a project.</param>
/// <param name="ProjectFile">The information read from the project file.</param>
/// <param name="SourceFiles">The full paths of the <c>.cs</c> files, sorted ordinally.</param>
internal sealed record ScannedProject(
    string Name,
    string DirectoryPath,
    string? ProjectFilePath,
    ProjectFileInfo ProjectFile,
    ImmutableArray<string> SourceFiles);