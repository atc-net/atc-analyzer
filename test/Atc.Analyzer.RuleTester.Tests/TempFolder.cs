namespace Atc.Analyzer.RuleTester.Tests;

/// <summary>
/// A temporary folder on disk for a test, deleted when disposed.
/// </summary>
internal sealed class TempFolder : IDisposable
{
    public TempFolder()
    {
        Path = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(),
            "Atc.Analyzer.RuleTester.Tests",
            Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(Path);
    }

    /// <summary>
    /// Gets the full path of the folder.
    /// </summary>
    public string Path { get; }

    /// <summary>
    /// Writes a file in the folder, creating its folders.
    /// </summary>
    /// <param name="relativePath">The path of the file, relative to the folder, with '/' as separator.</param>
    /// <param name="content">The content of the file.</param>
    /// <returns>The full path of the file.</returns>
    public string Write(
        string relativePath,
        string content)
    {
        var fullPath = System.IO.Path.GetFullPath(
            System.IO.Path.Combine(Path, relativePath.Replace('/', System.IO.Path.DirectorySeparatorChar)));

        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(fullPath));
        File.WriteAllText(fullPath, content);
        return fullPath;
    }

    public void Dispose()
    {
        if (Directory.Exists(Path))
        {
            Directory.Delete(Path, recursive: true);
        }
    }
}