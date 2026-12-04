namespace Atc.Analyzer.Rules.Style;

/// <summary>
/// Moves using directives to GlobalUsings.cs.
/// Used by both the single code fix and the Fix All provider of ATC220 and ATC221,
/// so a single fix applied repeatedly and a Fix All give the same result.
/// </summary>
internal static class GlobalUsingsCodeFixEngine
{
    public const string Title = "Move to GlobalUsings.cs";

    /// <summary>
    /// Removes the using directives found at the given locations and adds them as global usings
    /// to the GlobalUsings.cs file of each affected project. GlobalUsings.cs is created when missing.
    /// </summary>
    /// <param name="solution">The solution to change.</param>
    /// <param name="locations">The documents and spans of the using directives to move.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed solution.</returns>
    public static async Task<Solution> MoveToGlobalUsingsAsync(
        Solution solution,
        IEnumerable<(DocumentId DocumentId, TextSpan Span)> locations,
        CancellationToken cancellationToken)
    {
        foreach (var projectLocations in locations.GroupBy(l => l.DocumentId.ProjectId))
        {
            var solutionBeforeProject = solution;
            var globalUsingsRoot = await GetGlobalUsingsRootAsync(
                solution.GetProject(projectLocations.Key),
                cancellationToken).ConfigureAwait(false);

            var movedNamespaces = new MovedNamespaces();
            Document? sourceDocument = null;

            foreach (var documentLocations in projectLocations.GroupBy(l => l.DocumentId))
            {
                var document = solution.GetDocument(documentLocations.Key);
                if (document is null)
                {
                    continue;
                }

                var newRoot = await RemoveUsingDirectivesAsync(
                    document,
                    documentLocations.Select(l => l.Span),
                    namespaceName => CanImport(globalUsingsRoot, namespaceName),
                    movedNamespaces,
                    cancellationToken).ConfigureAwait(false);

                if (newRoot is null)
                {
                    continue;
                }

                solution = solution.WithDocumentSyntaxRoot(document.Id, newRoot);
                sourceDocument ??= document;
            }

            if (sourceDocument is null)
            {
                continue;
            }

            // When GlobalUsings.cs cannot take the usings safely, the usings stay where they are
            solution = await AddToGlobalUsingsAsync(
                solution,
                sourceDocument,
                movedNamespaces,
                cancellationToken).ConfigureAwait(false) ?? solutionBeforeProject;
        }

        return solution;
    }

    /// <summary>
    /// Determines whether the using directive can be moved: GlobalUsings.cs is missing, already imports the namespace
    /// outside every <c>#if</c> block, or has a place for it outside every <c>#if</c> block.
    /// </summary>
    /// <param name="document">The document with the using directive.</param>
    /// <param name="usingDirective">The using directive to move.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><c>true</c> when the using directive can be moved.</returns>
    public static async Task<bool> CanMoveAsync(
        Document document,
        UsingDirectiveSyntax usingDirective,
        CancellationToken cancellationToken)
    {
        var semanticModel = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
        var namespaceName = GetQualifiedNamespaceName(usingDirective, semanticModel, cancellationToken);
        if (namespaceName is null)
        {
            return false;
        }

        var globalUsingsRoot = await GetGlobalUsingsRootAsync(document.Project, cancellationToken).ConfigureAwait(false);
        return CanImport(globalUsingsRoot, namespaceName);
    }

    private static Document? FindGlobalUsingsDocument(Project? project)
        => project?.Documents.FirstOrDefault(d => GlobalUsingsHelper.IsGlobalUsingsFile(d.FilePath ?? d.Name));

    private static async Task<CompilationUnitSyntax?> GetGlobalUsingsRootAsync(
        Project? project,
        CancellationToken cancellationToken)
    {
        var globalUsingsDocument = FindGlobalUsingsDocument(project);
        if (globalUsingsDocument is null)
        {
            return null;
        }

        return await globalUsingsDocument.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false) as CompilationUnitSyntax;
    }

    /// <summary>
    /// A namespace can be imported when there is no GlobalUsings.cs yet, or when adding it to GlobalUsings.cs
    /// neither makes it conditional nor duplicates a global using inside an <c>#if</c> block.
    /// </summary>
    private static bool CanImport(
        CompilationUnitSyntax? globalUsingsRoot,
        string namespaceName)
        => globalUsingsRoot is null ||
           AddGlobalUsings(globalUsingsRoot, [namespaceName], SyntaxFactory.LineFeed) is not null;

    /// <summary>
    /// Removes the movable using directives at the spans from the document, except those whose namespace
    /// GlobalUsings.cs cannot import, and adds their fully qualified namespaces to <paramref name="movedNamespaces"/>.
    /// </summary>
    /// <returns>The new syntax root, or <c>null</c> when nothing was removed.</returns>
    private static async Task<SyntaxNode?> RemoveUsingDirectivesAsync(
        Document document,
        IEnumerable<TextSpan> spans,
        Func<string, bool> canImport,
        MovedNamespaces movedNamespaces,
        CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        if (root is null)
        {
            return null;
        }

        var usingDirectives = FindMovableUsingDirectives(root, spans);
        if (usingDirectives.Count == 0)
        {
            return null;
        }

        var semanticModel = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
        var movedUsingDirectives = new List<UsingDirectiveSyntax>();
        foreach (var usingDirective in usingDirectives)
        {
            var namespaceName = GetQualifiedNamespaceName(usingDirective, semanticModel, cancellationToken);
            if (namespaceName is null || !canImport(namespaceName))
            {
                continue;
            }

            movedNamespaces.Add(namespaceName, GetTrailingComment(usingDirective));
            movedUsingDirectives.Add(usingDirective);
        }

        return movedUsingDirectives.Count == 0
            ? null
            : RemoveUsingDirectives(root, movedUsingDirectives);
    }

    private static List<UsingDirectiveSyntax> FindMovableUsingDirectives(
        SyntaxNode root,
        IEnumerable<TextSpan> spans)
    {
        var usingDirectives = new List<UsingDirectiveSyntax>();
        foreach (var span in spans)
        {
            if (!root.FullSpan.Contains(span))
            {
                continue;
            }

            var node = root.FindNode(span);
            var usingDirective = node as UsingDirectiveSyntax ?? node.FirstAncestorOrSelf<UsingDirectiveSyntax>();
            if (usingDirective is null ||
                usingDirective.GlobalKeyword.IsKind(SyntaxKind.GlobalKeyword) ||
                !GlobalUsingsHelper.IsNamespaceImport(usingDirective) ||
                usingDirectives.Contains(usingDirective))
            {
                continue;
            }

            usingDirectives.Add(usingDirective);
        }

        return usingDirectives
            .OrderBy(u => u.SpanStart)
            .ToList();
    }

    /// <summary>
    /// Gets the fully qualified namespace of the using directive.
    /// A using directive inside a namespace declaration can be relative to that namespace
    /// (e.g. <c>using Models;</c> inside <c>namespace Company.Product</c>), so the semantic model
    /// is used when the name can be resolved. Otherwise the written name is used.
    /// </summary>
    private static string? GetQualifiedNamespaceName(
        UsingDirectiveSyntax usingDirective,
        SemanticModel? semanticModel,
        CancellationToken cancellationToken)
        => GlobalUsingsHelper.GetQualifiedNamespaceName(usingDirective, semanticModel, cancellationToken);

    /// <summary>
    /// Gets the comment at the end of the using directive's line (e.g. <c>// Needed for ...</c>),
    /// preceded by a single space, or an empty list when there is none.
    /// </summary>
    private static SyntaxTriviaList GetTrailingComment(UsingDirectiveSyntax usingDirective)
    {
        var trivia = usingDirective
            .GetTrailingTrivia()
            .TakeWhile(t => !t.IsKind(SyntaxKind.EndOfLineTrivia))
            .SkipWhile(t => t.IsKind(SyntaxKind.WhitespaceTrivia))
            .ToList();

        while (trivia.Count > 0 && trivia[trivia.Count - 1].IsKind(SyntaxKind.WhitespaceTrivia))
        {
            trivia.RemoveAt(trivia.Count - 1);
        }

        return trivia.Count == 0
            ? SyntaxFactory.TriviaList()
            : SyntaxFactory.TriviaList(trivia).Insert(0, SyntaxFactory.Space);
    }

    private static SyntaxNode RemoveUsingDirectives(
        SyntaxNode root,
        IReadOnlyList<UsingDirectiveSyntax> usingDirectives)
    {
        var namespaceDeclarations = usingDirectives
            .Select(u => u.Parent)
            .OfType<NamespaceDeclarationSyntax>()
            .Distinct()
            .ToList();

        var currentRoot = root.TrackNodes(usingDirectives.Cast<SyntaxNode>().Concat(namespaceDeclarations));

        foreach (var usingDirective in usingDirectives)
        {
            currentRoot = RemoveUsingDirective(currentRoot, usingDirective);
        }

        // Removing the first usings of a namespace block must not leave a blank line after the '{'
        foreach (var namespaceDeclaration in namespaceDeclarations)
        {
            var currentNamespaceDeclaration = currentRoot.GetCurrentNode(namespaceDeclaration);
            if (currentNamespaceDeclaration is not null)
            {
                currentRoot = RemoveLeadingBlankLines(
                    currentRoot,
                    currentNamespaceDeclaration.OpenBraceToken.GetNextToken(includeZeroWidth: true));
            }
        }

        // The file must not start with blank lines
        return RemoveLeadingBlankLines(currentRoot, currentRoot.GetFirstToken(includeZeroWidth: true));
    }

    private static SyntaxNode RemoveUsingDirective(
        SyntaxNode root,
        UsingDirectiveSyntax trackedUsingDirective)
    {
        var usingDirective = root.GetCurrentNode(trackedUsingDirective);
        if (usingDirective is null)
        {
            return root;
        }

        // Comments and preprocessor directives above the using directive (file header, #nullable,
        // #if/#endif, #region, ...) are kept by moving them to the next token.
        var leadingTrivia = usingDirective.GetLeadingTrivia();
        if (leadingTrivia.Any(IsSignificantTrivia))
        {
            var nextToken = usingDirective.GetLastToken().GetNextToken(includeZeroWidth: true);
            if (!nextToken.IsKind(SyntaxKind.None))
            {
                root = root.ReplaceToken(
                    nextToken,
                    nextToken.WithLeadingTrivia(MergeLeadingTrivia(leadingTrivia, nextToken.LeadingTrivia)));

                usingDirective = root.GetCurrentNode(trackedUsingDirective);
                if (usingDirective is null)
                {
                    return root;
                }
            }
        }

        return root.RemoveNode(usingDirective, SyntaxRemoveOptions.KeepNoTrivia) ?? root;
    }

    private static SyntaxTriviaList MergeLeadingTrivia(
        SyntaxTriviaList keptTrivia,
        SyntaxTriviaList nextTokenLeadingTrivia)
    {
        // Drop the indentation of the removed using directive; the next token keeps its own
        var kept = keptTrivia.ToList();
        while (kept.Count > 0 && kept[kept.Count - 1].IsKind(SyntaxKind.WhitespaceTrivia))
        {
            kept.RemoveAt(kept.Count - 1);
        }

        // Avoid two blank lines in a row when the kept trivia already ends with a blank line
        var following = EndsWithBlankLine(kept)
            ? TrimLeadingBlankLines(nextTokenLeadingTrivia)
            : nextTokenLeadingTrivia;

        return SyntaxFactory.TriviaList(kept.Concat(following));
    }

    private static bool EndsWithBlankLine(List<SyntaxTrivia> trivia)
    {
        var index = trivia.Count - 1;
        if (index < 0 || !trivia[index].IsKind(SyntaxKind.EndOfLineTrivia))
        {
            return false;
        }

        index--;
        while (index >= 0 && trivia[index].IsKind(SyntaxKind.WhitespaceTrivia))
        {
            index--;
        }

        return index < 0 ||
               trivia[index].IsKind(SyntaxKind.EndOfLineTrivia) ||
               trivia[index].IsKind(SyntaxKind.DisabledTextTrivia) ||
               trivia[index].IsDirective;
    }

    private static SyntaxNode RemoveLeadingBlankLines(
        SyntaxNode root,
        SyntaxToken token)
    {
        if (token.IsKind(SyntaxKind.None))
        {
            return root;
        }

        var leadingTrivia = token.LeadingTrivia;
        var trimmedTrivia = TrimLeadingBlankLines(leadingTrivia);

        return trimmedTrivia.Count == leadingTrivia.Count
            ? root
            : root.ReplaceToken(token, token.WithLeadingTrivia(trimmedTrivia));
    }

    private static SyntaxTriviaList TrimLeadingBlankLines(SyntaxTriviaList trivia)
    {
        var lastBlankLineEnd = -1;
        for (var i = 0; i < trivia.Count; i++)
        {
            if (trivia[i].IsKind(SyntaxKind.EndOfLineTrivia))
            {
                lastBlankLineEnd = i;
                continue;
            }

            if (!trivia[i].IsKind(SyntaxKind.WhitespaceTrivia))
            {
                break;
            }
        }

        return lastBlankLineEnd < 0
            ? trivia
            : SyntaxFactory.TriviaList(trivia.Skip(lastBlankLineEnd + 1));
    }

    private static bool IsSignificantTrivia(SyntaxTrivia trivia)
        => !trivia.IsKind(SyntaxKind.WhitespaceTrivia) &&
           !trivia.IsKind(SyntaxKind.EndOfLineTrivia);

    /// <summary>
    /// Adds the namespaces to GlobalUsings.cs, creating it when missing.
    /// </summary>
    /// <returns>The changed solution, or <c>null</c> when GlobalUsings.cs has no place outside an <c>#if</c> block.</returns>
    private static async Task<Solution?> AddToGlobalUsingsAsync(
        Solution solution,
        Document sourceDocument,
        MovedNamespaces movedNamespaces,
        CancellationToken cancellationToken)
    {
        var project = solution.GetProject(sourceDocument.Project.Id);
        if (project is null)
        {
            return solution;
        }

        var sourceRoot = await sourceDocument.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        var globalUsingsDocument = FindGlobalUsingsDocument(project);
        if (globalUsingsDocument is null)
        {
            var sourceText = await sourceDocument.GetTextAsync(cancellationToken).ConfigureAwait(false);
            return CreateGlobalUsingsDocument(
                project,
                sourceDocument,
                movedNamespaces,
                FindEndOfLine(sourceRoot) ?? SyntaxFactory.CarriageReturnLineFeed,
                sourceText);
        }

        if (await globalUsingsDocument.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false) is not CompilationUnitSyntax globalUsingsRoot)
        {
            return solution;
        }

        var endOfLine = FindEndOfLine(globalUsingsRoot) ??
                        FindEndOfLine(sourceRoot) ??
                        SyntaxFactory.CarriageReturnLineFeed;

        var newGlobalUsingsRoot = AddGlobalUsings(globalUsingsRoot, movedNamespaces.Names, endOfLine);
        if (newGlobalUsingsRoot is null)
        {
            return null;
        }

        newGlobalUsingsRoot = AddTrailingComments(newGlobalUsingsRoot, movedNamespaces.Comments);

        return newGlobalUsingsRoot == globalUsingsRoot
            ? solution
            : solution.WithDocumentSyntaxRoot(globalUsingsDocument.Id, newGlobalUsingsRoot);
    }

    private static SyntaxTrivia? FindEndOfLine(SyntaxNode? root)
    {
        var endOfLine = root?
            .DescendantTrivia()
            .FirstOrDefault(t => t.IsKind(SyntaxKind.EndOfLineTrivia));

        return endOfLine is { } trivia && trivia.IsKind(SyntaxKind.EndOfLineTrivia)
            ? trivia
            : null;
    }

    private static Solution CreateGlobalUsingsDocument(
        Project project,
        Document sourceDocument,
        MovedNamespaces movedNamespaces,
        SyntaxTrivia endOfLine,
        SourceText sourceText)
    {
        var usingDirectives = SortNamespaces(movedNamespaces.Names.Distinct(StringComparer.Ordinal))
            .Select(n => CreateGlobalUsingDirective(n, endOfLine))
            .ToList();

        var lastIndex = usingDirectives.Count - 1;
        usingDirectives[lastIndex] = usingDirectives[lastIndex].WithoutTrailingTrivia();

        var compilationUnit = AddTrailingComments(
            SyntaxFactory.CompilationUnit().WithUsings(SyntaxFactory.List(usingDirectives)),
            movedNamespaces.Comments);

        // Place GlobalUsings.cs next to the project file, or next to the source file
        // when the project has no file path (e.g. a loose file).
        var directory = GetDirectoryName(project.FilePath) ?? GetDirectoryName(sourceDocument.FilePath);
        var filePath = directory is null
            ? null
            : Path.Combine(directory, GlobalUsingsHelper.GlobalUsingsFileName);

        // Use the same encoding as the source file
        var text = SourceText.From(
            compilationUnit.ToFullString(),
            sourceText.Encoding,
            sourceText.ChecksumAlgorithm);

        return project
            .AddDocument(GlobalUsingsHelper.GlobalUsingsFileName, text, folders: null, filePath)
            .Project
            .Solution;
    }

    private static string? GetDirectoryName(string? filePath)
    {
        if (string.IsNullOrEmpty(filePath))
        {
            return null;
        }

        var directory = Path.GetDirectoryName(filePath);
        return string.IsNullOrEmpty(directory)
            ? null
            : directory;
    }

    [SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK.")]
    private static CompilationUnitSyntax? AddGlobalUsings(
        CompilationUnitSyntax root,
        IReadOnlyList<string> namespaces,
        SyntaxTrivia endOfLine)
    {
        var existingUsings = root.Usings;

        // Only plain global usings count as already present; an alias or a static using
        // does not import the namespace, and a global using inside an #if block only does in some builds.
        var knownNamespaces = new HashSet<string>(StringComparer.Ordinal);
        var conditionalNamespaces = new HashSet<string>(StringComparer.Ordinal);
        foreach (var usingDirective in existingUsings.Where(IsPlainGlobalUsing))
        {
            if (GlobalUsingsHelper.GetNamespaceName(usingDirective) is not { } name)
            {
                continue;
            }

            var namespaceSet = GlobalUsingsHelper.GetConditionalDepth(root, usingDirective.SpanStart) > 0
                ? conditionalNamespaces
                : knownNamespaces;

            namespaceSet.Add(name);
        }

        var newNamespaces = namespaces
            .Where(knownNamespaces.Add)
            .ToList();

        if (newNamespaces.Count == 0)
        {
            return root;
        }

        // Adding a namespace that is only imported inside an #if block would import it twice in the builds
        // where the condition is true
        if (newNamespaces.Any(conditionalNamespaces.Contains))
        {
            return null;
        }

        if (existingUsings.Count == 0)
        {
            return AddGlobalUsingsToFileWithoutUsings(root, newNamespaces, endOfLine);
        }

        // Sorting would carry #if/#endif (and #region/#endregion) along with the usings they are attached to,
        // making other usings conditional or leaving the directives unbalanced
        if (HasStructureDirectivesBetweenUsings(root))
        {
            return InsertGlobalUsingsWithoutReordering(root, newNamespaces, endOfLine);
        }

        // The leading trivia of the first using directive is the file header; it stays at the top
        var hasHeader = root.Externs.Count == 0;
        var header = hasHeader
            ? existingUsings[0].GetLeadingTrivia()
            : SyntaxFactory.TriviaList();

        var lastUsingEndsWithNewLine = EndsWithEndOfLine(existingUsings[existingUsings.Count - 1].GetTrailingTrivia());

        var entries = existingUsings
            .Select((u, i) => new UsingEntry(
                i == 0 && hasHeader ? u.WithLeadingTrivia(SyntaxFactory.TriviaList()) : u,
                isNew: false))
            .Concat(newNamespaces.Select(n => new UsingEntry(CreateGlobalUsingDirective(n, endOfLine), isNew: true)))
            .ToList();

        // Plain global usings are sorted; static and alias usings keep their order after them
        var orderedEntries = entries
            .Where(e => e.IsPlain)
            .OrderBy(e => GetNamespaceGroup(e.Name))
            .ThenBy(e => e.Name, StringComparer.Ordinal)
            .Concat(entries.Where(e => !e.IsPlain))
            .ToList();

        MoveGroupSeparatorsToNewUsings(orderedEntries);

        var usingDirectives = new List<UsingDirectiveSyntax>(orderedEntries.Count);
        for (var i = 0; i < orderedEntries.Count; i++)
        {
            var usingDirective = orderedEntries[i].Directive;

            if (i == 0 && hasHeader)
            {
                usingDirective = usingDirective.WithLeadingTrivia(
                    header.AddRange(TrimLeadingBlankLines(usingDirective.GetLeadingTrivia())));
            }

            var isLast = i == orderedEntries.Count - 1;
            var trailingTrivia = usingDirective.GetTrailingTrivia();
            trailingTrivia = !isLast || lastUsingEndsWithNewLine
                ? EnsureEndsWithEndOfLine(trailingTrivia, endOfLine)
                : RemoveTrailingEndOfLine(trailingTrivia);

            usingDirectives.Add(usingDirective.WithTrailingTrivia(trailingTrivia));
        }

        return root.WithUsings(SyntaxFactory.List(usingDirectives));
    }

    /// <summary>
    /// Determines whether GlobalUsings.cs has <c>#if</c>/<c>#elif</c>/<c>#else</c>/<c>#endif</c> directives among or
    /// right after its usings, or <c>#region</c>/<c>#endregion</c> directives between them
    /// (a region around all usings, in the file header and after the last using, is fine).
    /// </summary>
    private static bool HasStructureDirectivesBetweenUsings(CompilationUnitSyntax root)
    {
        var usings = root.Usings;
        var firstUsing = usings[0];
        var lastUsing = usings[usings.Count - 1];
        var nextToken = lastUsing
            .GetLastToken()
            .GetNextToken(includeZeroWidth: true);

        var end = nextToken.IsKind(SyntaxKind.None)
            ? lastUsing.FullSpan.End
            : nextToken.SpanStart;

        for (var directive = root.GetFirstDirective();
             directive is not null && directive.SpanStart < end;
             directive = directive.GetNextDirective())
        {
            if (directive.SpanStart < firstUsing.FullSpan.Start)
            {
                continue;
            }

            if (directive is ConditionalDirectiveTriviaSyntax or EndIfDirectiveTriviaSyntax or ElseDirectiveTriviaSyntax)
            {
                return true;
            }

            if (directive is RegionDirectiveTriviaSyntax or EndRegionDirectiveTriviaSyntax &&
                directive.SpanStart >= firstUsing.SpanStart &&
                directive.SpanStart < lastUsing.FullSpan.End)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Inserts the new global usings without moving the existing ones, each at the position closest to where
    /// it sorts that is outside every <c>#if</c> block and below the file header.
    /// </summary>
    /// <returns>The new root, or <c>null</c> when there is no such position.</returns>
    private static CompilationUnitSyntax? InsertGlobalUsingsWithoutReordering(
        CompilationUnitSyntax root,
        IReadOnlyList<string> newNamespaces,
        SyntaxTrivia endOfLine)
    {
        var existingUsings = root.Usings;
        var count = existingUsings.Count;
        var hasHeader = existingUsings[0].GetLeadingTrivia().Any(IsSignificantTrivia);

        // Index k inserts before existing using k (before its leading trivia); index count appends after the last one
        var candidates = Enumerable
            .Range(0, count + 1)
            .Where(k => !(k == 0 && hasHeader))
            .Where(k => GlobalUsingsHelper.GetConditionalDepth(
                root,
                k < count ? existingUsings[k].FullSpan.Start : existingUsings[count - 1].FullSpan.End) == 0)
            .ToList();

        if (candidates.Count == 0)
        {
            return null;
        }

        var insertions = new Dictionary<int, List<UsingDirectiveSyntax>>();
        foreach (var namespaceName in SortNamespaces(newNamespaces))
        {
            var ideal = GetSortedIndex(existingUsings, namespaceName);
            var index = candidates
                .Where(k => k <= ideal)
                .DefaultIfEmpty(candidates[0])
                .Last();

            if (!insertions.TryGetValue(index, out var list))
            {
                list = [];
                insertions[index] = list;
            }

            list.Add(CreateGlobalUsingDirective(namespaceName, endOfLine));
        }

        var usingDirectives = new List<UsingDirectiveSyntax>(count + newNamespaces.Count);
        for (var k = 0; k <= count; k++)
        {
            if (insertions.TryGetValue(k, out var inserted))
            {
                usingDirectives.AddRange(inserted);
            }

            if (k < count)
            {
                usingDirectives.Add(existingUsings[k]);
            }
        }

        SetLineEnds(
            usingDirectives,
            EndsWithEndOfLine(existingUsings[count - 1].GetTrailingTrivia()),
            endOfLine);

        return root.WithUsings(SyntaxFactory.List(usingDirectives));
    }

    /// <summary>
    /// Ends every using directive with a line break, except the last one when the file did not end with one.
    /// </summary>
    private static void SetLineEnds(
        List<UsingDirectiveSyntax> usingDirectives,
        bool lastUsingEndsWithNewLine,
        SyntaxTrivia endOfLine)
    {
        for (var i = 0; i < usingDirectives.Count; i++)
        {
            var trailingTrivia = usingDirectives[i].GetTrailingTrivia();
            trailingTrivia = i < usingDirectives.Count - 1 || lastUsingEndsWithNewLine
                ? EnsureEndsWithEndOfLine(trailingTrivia, endOfLine)
                : RemoveTrailingEndOfLine(trailingTrivia);

            usingDirectives[i] = usingDirectives[i].WithTrailingTrivia(trailingTrivia);
        }
    }

    /// <summary>
    /// Gets the index of the first existing plain global using the namespace sorts before,
    /// or the index after the last plain global using.
    /// </summary>
    private static int GetSortedIndex(
        SyntaxList<UsingDirectiveSyntax> existingUsings,
        string namespaceName)
    {
        var lastPlainIndex = -1;
        for (var k = 0; k < existingUsings.Count; k++)
        {
            if (!IsPlainGlobalUsing(existingUsings[k]))
            {
                continue;
            }

            if (CompareNamespaces(namespaceName, GlobalUsingsHelper.GetNamespaceName(existingUsings[k]) ?? string.Empty) < 0)
            {
                return k;
            }

            lastPlainIndex = k;
        }

        return lastPlainIndex + 1;
    }

    private static int CompareNamespaces(
        string x,
        string y)
    {
        var group = GetNamespaceGroup(x).CompareTo(GetNamespaceGroup(y));
        return group != 0
            ? group
            : string.CompareOrdinal(x, y);
    }

    /// <summary>
    /// Adds the global usings to a GlobalUsings.cs without usings, below its file header.
    /// </summary>
    /// <returns>The new root, or <c>null</c> when the usings would end up inside an <c>#if</c> block.</returns>
    private static CompilationUnitSyntax? AddGlobalUsingsToFileWithoutUsings(
        CompilationUnitSyntax root,
        IReadOnlyList<string> namespaces,
        SyntaxTrivia endOfLine)
    {
        var insertPosition = root.Externs.Count > 0
            ? root.Externs[root.Externs.Count - 1].FullSpan.End
            : root.GetFirstToken(includeZeroWidth: true).SpanStart;

        if (GlobalUsingsHelper.GetConditionalDepth(root, insertPosition) > 0)
        {
            return null;
        }

        var usingDirectives = SortNamespaces(namespaces)
            .Select(n => CreateGlobalUsingDirective(n, endOfLine))
            .ToList();

        if (root.Externs.Count == 0)
        {
            // Keep the file header (comments) above the new usings, on its own lines
            var firstToken = root.GetFirstToken(includeZeroWidth: true);
            var header = firstToken.LeadingTrivia;
            if (header.Any(IsSignificantTrivia) &&
                !header.ToFullString().TrimEnd(' ', '\t').EndsWith("\n", StringComparison.Ordinal))
            {
                header = header.Add(endOfLine);
            }

            usingDirectives[0] = usingDirectives[0].WithLeadingTrivia(header);
            root = root.ReplaceToken(firstToken, firstToken.WithLeadingTrivia(SyntaxFactory.TriviaList()));
        }

        if (root.AttributeLists.Count == 0 && root.Members.Count == 0)
        {
            var lastIndex = usingDirectives.Count - 1;
            usingDirectives[lastIndex] = usingDirectives[lastIndex].WithoutTrailingTrivia();
        }

        return root.WithUsings(SyntaxFactory.List(usingDirectives));
    }

    /// <summary>
    /// Keeps blank lines that separate groups of usings in GlobalUsings.cs above the group they belong to.
    /// When new usings are inserted directly before an existing using that starts a group
    /// (has blank lines above it), the blank lines move to the first new using that belongs to that group.
    /// </summary>
    private static void MoveGroupSeparatorsToNewUsings(List<UsingEntry> orderedEntries)
    {
        for (var i = 0; i < orderedEntries.Count; i++)
        {
            var groupStart = orderedEntries[i];
            if (groupStart.IsNew ||
                !groupStart.IsPlain ||
                !IsBlankLines(groupStart.Directive.GetLeadingTrivia()))
            {
                continue;
            }

            var runStart = i;
            while (runStart > 0 && orderedEntries[runStart - 1].IsNew)
            {
                runStart--;
            }

            var previousName = runStart > 0
                ? orderedEntries[runStart - 1].Name
                : null;

            for (var k = runStart; k < i; k++)
            {
                if (!BelongsToFollowingGroup(orderedEntries[k].Name, previousName, groupStart.Name))
                {
                    continue;
                }

                orderedEntries[k].Directive = orderedEntries[k].Directive.WithLeadingTrivia(groupStart.Directive.GetLeadingTrivia());
                groupStart.Directive = groupStart.Directive.WithLeadingTrivia(SyntaxFactory.TriviaList());
                break;
            }
        }
    }

    private static bool BelongsToFollowingGroup(
        string namespaceName,
        string? previousNamespaceName,
        string nextNamespaceName)
    {
        if (previousNamespaceName is null)
        {
            return true;
        }

        var sameRootAsNext = HaveSameRootNamespace(namespaceName, nextNamespaceName);
        var sameRootAsPrevious = HaveSameRootNamespace(namespaceName, previousNamespaceName);
        if (sameRootAsNext || sameRootAsPrevious)
        {
            return sameRootAsNext && !sameRootAsPrevious;
        }

        var group = GetNamespaceGroup(namespaceName);
        return group == GetNamespaceGroup(nextNamespaceName) &&
               group != GetNamespaceGroup(previousNamespaceName);
    }

    private static bool HaveSameRootNamespace(
        string namespaceName1,
        string namespaceName2)
        => string.Equals(GetRootNamespace(namespaceName1), GetRootNamespace(namespaceName2), StringComparison.Ordinal);

    private static string GetRootNamespace(string namespaceName)
    {
        var index = namespaceName.IndexOf('.');
        return index < 0
            ? namespaceName
            : namespaceName.Substring(0, index);
    }

    private static bool IsBlankLines(SyntaxTriviaList trivia)
        => trivia.Any(t => t.IsKind(SyntaxKind.EndOfLineTrivia)) &&
           trivia.All(t => t.IsKind(SyntaxKind.EndOfLineTrivia) || t.IsKind(SyntaxKind.WhitespaceTrivia));

    private static bool EndsWithEndOfLine(SyntaxTriviaList trivia)
        => trivia.Reverse().SkipWhile(t => t.IsKind(SyntaxKind.WhitespaceTrivia)).FirstOrDefault().IsKind(SyntaxKind.EndOfLineTrivia);

    private static SyntaxTriviaList EnsureEndsWithEndOfLine(
        SyntaxTriviaList trivia,
        SyntaxTrivia endOfLine)
        => EndsWithEndOfLine(trivia)
            ? trivia
            : trivia.Add(endOfLine);

    private static SyntaxTriviaList RemoveTrailingEndOfLine(SyntaxTriviaList trivia)
    {
        var list = trivia.ToList();
        while (list.Count > 0 &&
               (list[list.Count - 1].IsKind(SyntaxKind.EndOfLineTrivia) ||
                list[list.Count - 1].IsKind(SyntaxKind.WhitespaceTrivia)))
        {
            list.RemoveAt(list.Count - 1);
        }

        return SyntaxFactory.TriviaList(list);
    }

    /// <summary>
    /// Adds the comment that was at the end of a moved using directive's line to the global using of its namespace,
    /// unless that line already has a comment.
    /// </summary>
    private static CompilationUnitSyntax AddTrailingComments(
        CompilationUnitSyntax root,
        IReadOnlyDictionary<string, SyntaxTriviaList> comments)
    {
        if (comments.Count == 0)
        {
            return root;
        }

        var commentsToAdd = new Dictionary<UsingDirectiveSyntax, SyntaxTriviaList>();
        foreach (var usingDirective in root.Usings)
        {
            if (IsPlainGlobalUsing(usingDirective) &&
                GlobalUsingsHelper.GetNamespaceName(usingDirective) is { } name &&
                comments.TryGetValue(name, out var comment) &&
                !usingDirective.GetTrailingTrivia().Any(IsComment) &&
                GlobalUsingsHelper.GetConditionalDepth(root, usingDirective.SpanStart) == 0)
            {
                commentsToAdd[usingDirective] = comment;
            }
        }

        return root.ReplaceNodes(
            commentsToAdd.Keys,
            (original, rewritten) => rewritten.WithTrailingTrivia(
                commentsToAdd[original].AddRange(
                    rewritten.GetTrailingTrivia().SkipWhile(t => t.IsKind(SyntaxKind.WhitespaceTrivia)))));
    }

    private static bool IsComment(SyntaxTrivia trivia)
        => trivia.IsKind(SyntaxKind.SingleLineCommentTrivia) ||
           trivia.IsKind(SyntaxKind.MultiLineCommentTrivia);

    private static bool IsPlainGlobalUsing(UsingDirectiveSyntax usingDirective)
        => usingDirective.GlobalKeyword.IsKind(SyntaxKind.GlobalKeyword) &&
           GlobalUsingsHelper.IsNamespaceImport(usingDirective);

    private static UsingDirectiveSyntax CreateGlobalUsingDirective(
        string namespaceName,
        SyntaxTrivia endOfLine)
        => SyntaxFactory.UsingDirective(SyntaxFactory.ParseName(namespaceName))
            .WithGlobalKeyword(SyntaxFactory.Token(SyntaxKind.GlobalKeyword))
            .NormalizeWhitespace()
            .WithTrailingTrivia(endOfLine);

    private static IEnumerable<string> SortNamespaces(IEnumerable<string> namespaces)
        => namespaces
            .OrderBy(GetNamespaceGroup)
            .ThenBy(n => n, StringComparer.Ordinal);

    /// <summary>
    /// System namespaces come first (group 0); all other namespaces follow (group 1).
    /// </summary>
    private static int GetNamespaceGroup(string namespaceName)
        => GlobalUsingsHelper.IsSystemNamespace(namespaceName) ? 0 : 1;

    /// <summary>
    /// The namespaces of the moved using directives, in order, with the comments at the end of their lines.
    /// </summary>
    private sealed class MovedNamespaces
    {
        public List<string> Names { get; } = [];

        public Dictionary<string, SyntaxTriviaList> Comments { get; } = new(StringComparer.Ordinal);

        public void Add(
            string name,
            SyntaxTriviaList comment)
        {
            Names.Add(name);
            if (comment.Count > 0 && !Comments.ContainsKey(name))
            {
                Comments[name] = comment;
            }
        }
    }

    private sealed class UsingEntry
    {
        public UsingEntry(
            UsingDirectiveSyntax directive,
            bool isNew)
        {
            Directive = directive;
            IsNew = isNew;
            IsPlain = IsPlainGlobalUsing(directive);
            Name = GlobalUsingsHelper.GetNamespaceName(directive) ?? string.Empty;
        }

        public UsingDirectiveSyntax Directive { get; set; }

        public bool IsNew { get; }

        public bool IsPlain { get; }

        public string Name { get; }
    }
}