namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// A diagnostic that a rule reported.
/// </summary>
/// <param name="RuleId">The rule id.</param>
/// <param name="RelativePath">The path of the file, relative to the scanned folder.</param>
/// <param name="Line">The 1-based line of the start of the reported code.</param>
/// <param name="Column">The 1-based column of the start of the reported code.</param>
/// <param name="Message">The diagnostic message.</param>
/// <param name="ReportedText">The reported code.</param>
/// <param name="SourceLine">The first line of the reported code, without its end-of-line.</param>
/// <param name="HighlightStart">The 0-based start of the reported code in <paramref name="SourceLine"/>.</param>
/// <param name="HighlightLength">The length of the reported code in <paramref name="SourceLine"/>.</param>
/// <param name="IsUncertain">Whether the compiler could not resolve a name in the reported code.</param>
/// <param name="DocumentId">The document of the reported code.</param>
/// <param name="Diagnostic">The diagnostic.</param>
internal sealed record RuleHit(
    string RuleId,
    string RelativePath,
    int Line,
    int Column,
    string Message,
    string ReportedText,
    string SourceLine,
    int HighlightStart,
    int HighlightLength,
    bool IsUncertain,
    DocumentId DocumentId,
    Diagnostic Diagnostic);