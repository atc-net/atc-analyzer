namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// Compares file paths the way the file system of the current operating system does.
/// </summary>
internal static class FilePaths
{
    /// <summary>
    /// Gets the comparer for file paths: case-insensitive on Windows, case-sensitive elsewhere.
    /// </summary>
    public static StringComparer Comparer { get; } = OperatingSystem.IsWindows()
        ? StringComparer.OrdinalIgnoreCase
        : StringComparer.Ordinal;
}