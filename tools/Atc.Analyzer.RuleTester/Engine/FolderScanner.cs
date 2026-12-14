namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// Finds the projects, source files and <c>.editorconfig</c> files of a folder.
/// </summary>
internal static class FolderScanner
{
    /// <summary>
    /// The name of the group of source files that have no project.
    /// </summary>
    public const string NoProjectName = "(no project)";

    private const string EditorConfigFileName = ".editorconfig";

    private static readonly ImmutableHashSet<string> SkippedFolderNames = ImmutableHashSet.Create(
        StringComparer.OrdinalIgnoreCase,
        "bin",
        "obj",
        "node_modules",
        "TestResults");

    private static readonly Regex RootSetting = new(
        @"^\s*root\s*=\s*true\s*$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    /// <summary>
    /// Scans a folder.
    /// </summary>
    /// <param name="folder">The folder to scan.</param>
    /// <returns>The projects and <c>.editorconfig</c> files of the folder.</returns>
    public static ScannedFolder Scan(string folder)
    {
        var rootPath = NormalizeFolderPath(folder);

        var projectFiles = new List<string>();
        var sourceFiles = new List<string>();
        var editorConfigFiles = new List<string>();
        Walk(rootPath, projectFiles, sourceFiles, editorConfigFiles);

        if (!IsRootEditorConfig(Path.Combine(rootPath, EditorConfigFileName)))
        {
            AddEditorConfigsAbove(rootPath, editorConfigFiles);
        }

        return new ScannedFolder(
            rootPath,
            GroupIntoProjects(rootPath, projectFiles, sourceFiles),
            editorConfigFiles
                .OrderBy(path => path, StringComparer.Ordinal)
                .ToImmutableArray());
    }

    private static string NormalizeFolderPath(string folder)
    {
        var fullPath = Path.GetFullPath(folder);
        var trimmed = fullPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

        // Keep the separator of a drive or file system root, such as "C:\" or "/"
        return trimmed.Length == 0 || trimmed.Length < (Path.GetPathRoot(fullPath)?.Length ?? 0)
            ? fullPath
            : trimmed;
    }

    private static void Walk(
        string directory,
        List<string> projectFiles,
        List<string> sourceFiles,
        List<string> editorConfigFiles)
    {
        IEnumerable<string> files;
        IEnumerable<string> subdirectories;
        try
        {
            files = Directory.EnumerateFiles(directory).ToList();
            subdirectories = Directory.EnumerateDirectories(directory).ToList();
        }
        catch (Exception exception) when (exception is UnauthorizedAccessException or IOException)
        {
            return;
        }

        foreach (var file in files)
        {
            var fileName = Path.GetFileName(file);
            if (fileName.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase))
            {
                projectFiles.Add(file);
            }
            else if (fileName.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
            {
                sourceFiles.Add(file);
            }
            else if (string.Equals(fileName, EditorConfigFileName, StringComparison.OrdinalIgnoreCase))
            {
                editorConfigFiles.Add(file);
            }
        }

        foreach (var subdirectory in subdirectories)
        {
            if (!IsSkipped(subdirectory))
            {
                Walk(subdirectory, projectFiles, sourceFiles, editorConfigFiles);
            }
        }
    }

    private static bool IsSkipped(string directory)
    {
        var name = Path.GetFileName(directory);
        if (name.StartsWith('.') || SkippedFolderNames.Contains(name))
        {
            return true;
        }

        // A link can point back up the tree; following it could loop forever
        try
        {
            return File.GetAttributes(directory).HasFlag(FileAttributes.ReparsePoint);
        }
        catch (Exception exception) when (exception is UnauthorizedAccessException or IOException)
        {
            return true;
        }
    }

    private static void AddEditorConfigsAbove(
        string rootPath,
        List<string> editorConfigFiles)
    {
        for (var directory = Path.GetDirectoryName(rootPath);
             !string.IsNullOrEmpty(directory);
             directory = Path.GetDirectoryName(directory))
        {
            var path = Path.Combine(directory, EditorConfigFileName);
            if (!File.Exists(path))
            {
                continue;
            }

            editorConfigFiles.Add(path);
            if (IsRootEditorConfig(path))
            {
                return;
            }
        }
    }

    // "root = true" counts only in the preamble, before the first [section]
    private static bool IsRootEditorConfig(string path)
    {
        if (!File.Exists(path))
        {
            return false;
        }

        try
        {
            return File
                .ReadLines(path)
                .TakeWhile(line => !line.TrimStart().StartsWith('['))
                .Any(line => RootSetting.IsMatch(line));
        }
        catch (Exception exception) when (exception is UnauthorizedAccessException or IOException)
        {
            return false;
        }
    }

    private static ImmutableArray<ScannedProject> GroupIntoProjects(
        string rootPath,
        List<string> projectFiles,
        List<string> sourceFiles)
    {
        // The first project file of a folder, in ordinal order, owns the folder
        var projectByDirectory = projectFiles
            .OrderBy(path => path, StringComparer.Ordinal)
            .GroupBy(path => Path.GetDirectoryName(path) ?? string.Empty, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal);

        var projectAboveRoot = FindProjectFileAbove(rootPath);

        var filesByProject = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        foreach (var sourceFile in sourceFiles)
        {
            var projectFile = FindOwningProject(sourceFile, rootPath, projectByDirectory) ??
                              projectAboveRoot ??
                              NoProjectName;

            if (!filesByProject.TryGetValue(projectFile, out var files))
            {
                files = [];
                filesByProject.Add(projectFile, files);
            }

            files.Add(sourceFile);
        }

        return filesByProject
            .Select(pair => CreateProject(rootPath, pair.Key, pair.Value))
            .OrderBy(project => project.Name, StringComparer.Ordinal)
            .ToImmutableArray();
    }

    private static string? FindOwningProject(
        string sourceFile,
        string rootPath,
        Dictionary<string, string> projectByDirectory)
    {
        for (var directory = Path.GetDirectoryName(sourceFile);
             !string.IsNullOrEmpty(directory) && directory.Length >= rootPath.Length;
             directory = Path.GetDirectoryName(directory))
        {
            if (projectByDirectory.TryGetValue(directory, out var projectFile))
            {
                return projectFile;
            }
        }

        return null;
    }

    private static string? FindProjectFileAbove(string rootPath)
    {
        for (var directory = Path.GetDirectoryName(rootPath);
             !string.IsNullOrEmpty(directory);
             directory = Path.GetDirectoryName(directory))
        {
            string? projectFile;
            try
            {
                projectFile = Directory
                    .EnumerateFiles(directory, "*.csproj")
                    .OrderBy(path => path, StringComparer.Ordinal)
                    .FirstOrDefault();
            }
            catch (Exception exception) when (exception is UnauthorizedAccessException or IOException)
            {
                return null;
            }

            if (projectFile is not null)
            {
                return projectFile;
            }
        }

        return null;
    }

    private static ScannedProject CreateProject(
        string rootPath,
        string projectFile,
        List<string> files)
    {
        var sortedFiles = files
            .OrderBy(path => path, StringComparer.Ordinal)
            .ToImmutableArray();

        if (projectFile == NoProjectName)
        {
            return new ScannedProject(NoProjectName, rootPath, ProjectFilePath: null, ProjectFileInfo.Default, sortedFiles);
        }

        return new ScannedProject(
            Path.GetRelativePath(rootPath, projectFile),
            Path.GetDirectoryName(projectFile) ?? rootPath,
            projectFile,
            ProjectFileReader.Read(projectFile),
            sortedFiles);
    }
}