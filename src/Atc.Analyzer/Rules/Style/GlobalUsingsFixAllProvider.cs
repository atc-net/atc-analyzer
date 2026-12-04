namespace Atc.Analyzer.Rules.Style;

/// <summary>
/// Fix All provider for the GlobalUsings code fixes (ATC220 and ATC221).
/// </summary>
/// <remarks>
/// The well-known batch fixer merges the text changes of each single fix, which does not work here:
/// every fix edits the same GlobalUsings.cs (so overlapping edits are dropped) and may create it
/// (added documents are dropped). This provider moves all using directives in one pass instead,
/// and updates or creates GlobalUsings.cs once per project.
/// </remarks>
public sealed class GlobalUsingsFixAllProvider : FixAllProvider
{
    public static readonly GlobalUsingsFixAllProvider Instance = new();

    private GlobalUsingsFixAllProvider()
    {
    }

    public override async Task<CodeAction?> GetFixAsync(FixAllContext fixAllContext)
    {
        if (fixAllContext is null)
        {
            throw new ArgumentNullException(nameof(fixAllContext));
        }

        var locations = new List<(DocumentId DocumentId, TextSpan Span)>();
        foreach (var document in GetDocumentsInScope(fixAllContext))
        {
            var diagnostics = await fixAllContext
                .GetDocumentDiagnosticsAsync(document)
                .ConfigureAwait(false);

            locations.AddRange(diagnostics
                .Where(d => d.Location.IsInSource)
                .Select(d => (document.Id, d.Location.SourceSpan)));
        }

        if (locations.Count == 0)
        {
            return null;
        }

        return CodeAction.Create(
            title: GlobalUsingsCodeFixEngine.Title,
            createChangedSolution: ct => GlobalUsingsCodeFixEngine.MoveToGlobalUsingsAsync(
                fixAllContext.Solution,
                locations,
                ct),
            equivalenceKey: fixAllContext.CodeActionEquivalenceKey);
    }

    private static IEnumerable<Document> GetDocumentsInScope(FixAllContext fixAllContext)
        => fixAllContext.Scope switch
        {
            FixAllScope.Project => fixAllContext.Project.Documents,
            FixAllScope.Solution => fixAllContext.Solution.Projects.SelectMany(p => p.Documents),
            _ => fixAllContext.Document is null
                ? []
                : [fixAllContext.Document],
        };
}