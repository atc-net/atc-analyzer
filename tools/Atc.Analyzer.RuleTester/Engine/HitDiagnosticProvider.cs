namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// Gives a Fix All the diagnostics of the hits of one document.
/// </summary>
/// <param name="documentId">The document.</param>
/// <param name="diagnostics">The diagnostics of the hits in the document.</param>
internal sealed class HitDiagnosticProvider(
    DocumentId documentId,
    ImmutableArray<Diagnostic> diagnostics) : FixAllContext.DiagnosticProvider
{
    public override Task<IEnumerable<Diagnostic>> GetDocumentDiagnosticsAsync(
        Document document,
        CancellationToken cancellationToken)
        => Task.FromResult<IEnumerable<Diagnostic>>(document?.Id == documentId ? diagnostics : []);

    public override Task<IEnumerable<Diagnostic>> GetProjectDiagnosticsAsync(
        Project project,
        CancellationToken cancellationToken)
        => Task.FromResult<IEnumerable<Diagnostic>>([]);

    public override Task<IEnumerable<Diagnostic>> GetAllDiagnosticsAsync(
        Project project,
        CancellationToken cancellationToken)
        => Task.FromResult<IEnumerable<Diagnostic>>(project?.Id == documentId.ProjectId ? diagnostics : []);
}