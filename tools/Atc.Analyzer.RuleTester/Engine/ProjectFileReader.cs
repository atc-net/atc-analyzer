namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// Reads the parts of a <c>.csproj</c> file that the rule tester uses, as plain XML.
/// </summary>
/// <remarks>
/// <c>ImplicitUsings</c> and <c>Using</c> items also come from the <c>Directory.Build.props</c> files MSBuild imports.
/// Other properties, conditions and MSBuild expressions are not evaluated.
/// </remarks>
internal static class ProjectFileReader
{
    private const string DirectoryBuildProps = "Directory.Build.props";
    private const int MaxDirectoryBuildProps = 16;

    /// <summary>
    /// Reads a project file.
    /// </summary>
    /// <param name="projectFilePath">The path of the project file.</param>
    /// <returns>The information read, or <see cref="ProjectFileInfo.Default"/> when the file cannot be read.</returns>
    public static ProjectFileInfo Read(string projectFilePath)
    {
        if (Load(projectFilePath) is not { } project)
        {
            return ProjectFileInfo.Default;
        }

        var projectElements = project
            .DescendantsAndSelf()
            .ToList();

        var projectDirectory = Path.GetDirectoryName(Path.GetFullPath(projectFilePath)) ?? string.Empty;

        // MSBuild imports Directory.Build.props before the project body, so the project's own values win
        var elements = ReadDirectoryBuildProps(projectDirectory)
            .Concat(projectElements)
            .ToList();

        return new ProjectFileInfo(
            GetSdk(project, projectElements),
            IsImplicitUsingsEnabled(elements),
            GetUsings(elements),
            GetItemValues(elements, "Using", "Remove").ToImmutableArray(),
            GetItemValues(projectElements, "ProjectReference", "Include")
                .Select(include => ToFullPath(projectDirectory, include))
                .ToImmutableArray());
    }

    private static XElement? Load(string path)
    {
        try
        {
            return XDocument.Load(path).Root;
        }
        catch (Exception exception) when (exception is XmlException or IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    // The ImplicitUsings and Using elements of the Directory.Build.props files MSBuild imports for a project, outermost
    // first: the nearest one above the project, and each one above that the previous one imports, as atc-net
    // repositories do with GetDirectoryNameOfFileAbove
    private static List<XElement> ReadDirectoryBuildProps(string projectDirectory)
    {
        var chain = new List<List<XElement>>();
        var directory = projectDirectory;
        while (chain.Count < MaxDirectoryBuildProps &&
               FindFileAbove(directory, DirectoryBuildProps) is { } propsPath &&
               Load(propsPath) is { } props)
        {
            var elements = props
                .DescendantsAndSelf()
                .ToList();

            chain.Insert(0, elements.Where(element => element.Name.LocalName is "ImplicitUsings" or "Using").ToList());

            var importsAbove = elements.Exists(element =>
                element.Name.LocalName == "Import" &&
                (element.Attribute("Project")?.Value ?? string.Empty).Contains(DirectoryBuildProps, StringComparison.OrdinalIgnoreCase));
            if (!importsAbove || Path.GetDirectoryName(Path.GetDirectoryName(propsPath)) is not { } above)
            {
                break;
            }

            directory = above;
        }

        return chain
            .SelectMany(elements => elements)
            .ToList();
    }

    private static string? FindFileAbove(
        string directory,
        string fileName)
    {
        for (var current = new DirectoryInfo(directory); current is not null; current = current.Parent)
        {
            var candidate = Path.Combine(current.FullName, fileName);
            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        return null;
    }

    private static string GetSdk(
        XElement root,
        List<XElement> elements)
    {
        var sdk = root.Attribute("Sdk")?.Value ??
                  elements
                      .Where(element => element.Name.LocalName == "Sdk")
                      .Select(element => element.Attribute("Name")?.Value)
                      .FirstOrDefault(name => !string.IsNullOrWhiteSpace(name));

        if (string.IsNullOrWhiteSpace(sdk))
        {
            return ProjectFileInfo.DefaultSdk;
        }

        // "Microsoft.NET.Sdk/1.0.0" or "Microsoft.NET.Sdk;Other.Sdk"
        return sdk
            .Split(';')[0]
            .Split('/')[0]
            .Trim();
    }

    private static bool IsImplicitUsingsEnabled(List<XElement> elements)
    {
        var value = elements
            .Where(element => element.Name.LocalName == "ImplicitUsings")
            .Select(element => element.Value.Trim())
            .LastOrDefault();

        return string.Equals(value, "enable", StringComparison.OrdinalIgnoreCase) ||
               string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);
    }

    private static ImmutableArray<ProjectUsing> GetUsings(List<XElement> elements)
        => elements
            .Where(element => element.Name.LocalName == "Using")
            .SelectMany(element => SplitItems(element.Attribute("Include")?.Value)
                .Select(name => new ProjectUsing(
                    name,
                    NullIfEmpty(element.Attribute("Alias")?.Value),
                    string.Equals(element.Attribute("Static")?.Value?.Trim(), "true", StringComparison.OrdinalIgnoreCase))))
            .ToImmutableArray();

    private static IEnumerable<string> GetItemValues(
        List<XElement> elements,
        string itemName,
        string attributeName)
        => elements
            .Where(element => element.Name.LocalName == itemName)
            .SelectMany(element => SplitItems(element.Attribute(attributeName)?.Value));

    // An item attribute can hold several values separated by ';'; values with MSBuild expressions are skipped
    private static IEnumerable<string> SplitItems(string? value)
        => (value ?? string.Empty)
            .Split(';')
            .Select(item => item.Trim())
            .Where(item => item.Length > 0 && !item.Contains("$(", StringComparison.Ordinal));

    private static string? NullIfEmpty(string? value)
        => string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();

    private static string ToFullPath(
        string projectDirectory,
        string include)
        => Path.GetFullPath(
            Path.Combine(
                projectDirectory,
                include
                    .Replace('\\', Path.DirectorySeparatorChar)
                    .Replace('/', Path.DirectorySeparatorChar)));
}