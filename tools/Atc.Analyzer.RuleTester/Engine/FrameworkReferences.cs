namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// The .NET libraries the rule tester runs on, used as references for every project.
/// </summary>
internal static class FrameworkReferences
{
    private static readonly Lazy<ImmutableArray<MetadataReference>> References = new(Load);

    /// <summary>
    /// Gets a reference for every assembly of the .NET runtime folder.
    /// </summary>
    /// <remarks>
    /// Only the runtime folder is used, so the tool's own dependencies (Roslyn, Spectre.Console) never become
    /// references of the analyzed code.
    /// </remarks>
    public static ImmutableArray<MetadataReference> All => References.Value;

    private static ImmutableArray<MetadataReference> Load()
    {
        var runtimeDirectory = Path.GetDirectoryName(typeof(object).Assembly.Location) ?? string.Empty;
        var trustedAssemblies = AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") as string ?? string.Empty;

        return trustedAssemblies
            .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
            .Where(path => FilePaths.Comparer.Equals(Path.GetDirectoryName(path), runtimeDirectory))
            .Order(StringComparer.Ordinal)
            .Select(path => (MetadataReference)MetadataReference.CreateFromFile(path))
            .ToImmutableArray();
    }
}