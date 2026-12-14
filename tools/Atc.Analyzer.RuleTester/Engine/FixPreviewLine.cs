namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// A line of a fix preview.
/// </summary>
/// <param name="Kind">The kind of line.</param>
/// <param name="Text">The text of the line, without its end-of-line.</param>
internal sealed record FixPreviewLine(
    FixPreviewLineKind Kind,
    string Text);