namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// Builds an in-memory Roslyn solution from a scanned folder.
/// </summary>
internal static class WorkspaceBuilder
{
    /// <summary>
    /// The file name of the generated document that holds a project's implicit usings.
    /// </summary>
    public const string ImplicitUsingsFileName = "Atc.Analyzer.RuleTester.GlobalUsings.g.cs";

    // Code under #if is analyzed as in a Debug build for the .NET version the references come from
    private static readonly CSharpParseOptions ParseOptions = new(
        LanguageVersion.Preview,
        DocumentationMode.Diagnose,
        preprocessorSymbols: GetPreprocessorSymbols(Environment.Version.Major));

    private static readonly CSharpCompilationOptions CompilationOptions = new(
        OutputKind.DynamicallyLinkedLibrary,
        nullableContextOptions: NullableContextOptions.Enable,
        allowUnsafe: true);

    // Lines that set the severity of an ATC rule, or of many rules at once
    private static readonly Regex RuleSeverityLine = new(
        @"^[ \t]*(dotnet_diagnostic\.ATC\d+\.severity[ \t]*=|dotnet_analyzer_diagnostic\.).*(\n|\z)",
        RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture,
        TimeSpan.FromSeconds(5));

    /// <summary>
    /// Adds a project for each scanned project to the workspace.
    /// </summary>
    /// <param name="workspace">The workspace to add the projects to.</param>
    /// <param name="folder">The scanned folder.</param>
    /// <returns>The solution of the workspace.</returns>
    public static Solution Build(
        AdhocWorkspace workspace,
        ScannedFolder folder)
    {
        ArgumentNullException.ThrowIfNull(workspace);
        ArgumentNullException.ThrowIfNull(folder);

        var editorConfigs = ReadEditorConfigs(folder.EditorConfigFiles);
        var projectIds = folder.Projects.ToDictionary(project => project, _ => ProjectId.CreateNewId());
        var projectReferences = GetProjectReferences(folder.Projects, projectIds);

        var projects = folder.Projects
            .Select(project => CreateProjectInfo(
                project,
                projectIds[project],
                editorConfigs,
                projectReferences.TryGetValue(projectIds[project], out var references) ? references : []))
            .ToList();

        workspace.AddSolution(SolutionInfo.Create(SolutionId.CreateNewId(), VersionStamp.Create(), projects: projects));
        return workspace.CurrentSolution;
    }

    /// <summary>
    /// Gets the preprocessor symbols of a Debug build for a .NET version, as the SDK defines them.
    /// </summary>
    /// <param name="netVersion">The major .NET version, such as 10.</param>
    /// <returns>The symbols, such as DEBUG, TRACE, NET, NETCOREAPP, NET10_0 and NET5_0_OR_GREATER to NET10_0_OR_GREATER.</returns>
    public static ImmutableArray<string> GetPreprocessorSymbols(int netVersion)
    {
        string[] netCoreApp = ["1_0", "1_1", "2_0", "2_1", "2_2", "3_0", "3_1"];
        return
        [
            "DEBUG",
            "TRACE",
            "NET",
            "NETCOREAPP",
            $"NET{netVersion}_0",
            .. Enumerable.Range(5, System.Math.Max(0, netVersion - 4)).Select(version => $"NET{version}_0_OR_GREATER"),
            .. netCoreApp.Select(version => $"NETCOREAPP{version}_OR_GREATER"),
        ];
    }

    /// <summary>
    /// Removes the lines of an <c>.editorconfig</c> file that set the severity of ATC rules, or of many rules at once,
    /// so every ATC rule reports. Other lines, such as rule options, are kept.
    /// </summary>
    /// <param name="editorConfigText">The text of the file.</param>
    /// <returns>The text without those lines.</returns>
    public static string StripRuleSeverities(string editorConfigText)
        => RuleSeverityLine.Replace(editorConfigText, string.Empty);

    private static List<(string Path, SourceText Text)> ReadEditorConfigs(ImmutableArray<string> paths)
    {
        var editorConfigs = new List<(string Path, SourceText Text)>();
        foreach (var path in paths)
        {
            try
            {
                editorConfigs.Add((path, SourceText.From(StripRuleSeverities(File.ReadAllText(path)))));
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                // A file that cannot be read is left out
            }
        }

        return editorConfigs;
    }

    private static Dictionary<ProjectId, List<ProjectReference>> GetProjectReferences(
        ImmutableArray<ScannedProject> projects,
        Dictionary<ScannedProject, ProjectId> projectIds)
    {
        var idByPath = projects
            .Where(project => project.ProjectFilePath is not null)
            .ToDictionary(project => project.ProjectFilePath!, project => projectIds[project], FilePaths.Comparer);

        var edges = new Dictionary<ProjectId, List<ProjectReference>>();
        foreach (var project in projects)
        {
            var projectId = projectIds[project];
            foreach (var referencePath in project.ProjectFile.ProjectReferences)
            {
                if (!idByPath.TryGetValue(referencePath, out var referencedId) ||
                    referencedId == projectId ||
                    Reaches(edges, referencedId, projectId))
                {
                    // Not a scanned project, or a reference that would make a cycle
                    continue;
                }

                if (!edges.TryGetValue(projectId, out var references))
                {
                    references = [];
                    edges.Add(projectId, references);
                }

                if (references.TrueForAll(reference => reference.ProjectId != referencedId))
                {
                    references.Add(new ProjectReference(referencedId));
                }
            }
        }

        return edges;
    }

    private static bool Reaches(
        Dictionary<ProjectId, List<ProjectReference>> edges,
        ProjectId from,
        ProjectId to)
    {
        var visited = new HashSet<ProjectId>();
        var pending = new Stack<ProjectId>();
        pending.Push(from);

        while (pending.Count > 0)
        {
            var current = pending.Pop();
            if (current == to)
            {
                return true;
            }

            if (!visited.Add(current) || !edges.TryGetValue(current, out var references))
            {
                continue;
            }

            foreach (var reference in references)
            {
                pending.Push(reference.ProjectId);
            }
        }

        return false;
    }

    private static ProjectInfo CreateProjectInfo(
        ScannedProject project,
        ProjectId projectId,
        List<(string Path, SourceText Text)> editorConfigs,
        List<ProjectReference> projectReferences)
    {
        var documents = CreateSourceDocuments(projectId, project.SourceFiles);

        var implicitUsingsText = ImplicitUsings.BuildDocumentText(project.ProjectFile);
        if (implicitUsingsText is not null)
        {
            documents.Add(CreateDocument(
                projectId,
                Path.Combine(project.DirectoryPath, "obj", ImplicitUsingsFileName),
                SourceText.From(implicitUsingsText, Encoding.UTF8)));
        }

        var assemblyName = project.ProjectFilePath is null
            ? "NoProject"
            : Path.GetFileNameWithoutExtension(project.ProjectFilePath);

        return ProjectInfo.Create(
                projectId,
                VersionStamp.Create(),
                project.Name,
                assemblyName,
                LanguageNames.CSharp,
                filePath: project.ProjectFilePath,
                compilationOptions: CompilationOptions,
                parseOptions: ParseOptions,
                documents: documents,
                projectReferences: projectReferences,
                metadataReferences: FrameworkReferences.All)
            .WithAnalyzerConfigDocuments(
                editorConfigs.Select(editorConfig => CreateDocument(projectId, editorConfig.Path, editorConfig.Text)));
    }

    private static List<DocumentInfo> CreateSourceDocuments(
        ProjectId projectId,
        ImmutableArray<string> sourceFiles)
    {
        var documents = new List<DocumentInfo>(sourceFiles.Length + 1);
        foreach (var path in sourceFiles)
        {
            SourceText text;
            try
            {
                // Without an encoding, the byte order mark decides it, and UTF-8 is used when there is none
                using var stream = File.OpenRead(path);
                text = SourceText.From(stream);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                continue;
            }

            documents.Add(CreateDocument(projectId, path, text));
        }

        return documents;
    }

    private static DocumentInfo CreateDocument(
        ProjectId projectId,
        string path,
        SourceText text)
        => DocumentInfo.Create(
            DocumentId.CreateNewId(projectId, path),
            Path.GetFileName(path),
            loader: TextLoader.From(TextAndVersion.Create(text, VersionStamp.Create(), path)),
            filePath: path);
}