namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// The changes a fix made to one document.
/// </summary>
/// <param name="RelativePath">The path of the document, relative to the scanned folder.</param>
/// <param name="IsNew">Whether the fix added the document.</param>
/// <param name="Lines">The changed lines with their context; every line when the document is new.</param>
internal sealed record FixPreviewDocument(
    string RelativePath,
    bool IsNew,
    ImmutableArray<FixPreviewLine> Lines);