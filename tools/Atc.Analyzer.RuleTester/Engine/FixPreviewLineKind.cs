namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// The kind of a line of a fix preview.
/// </summary>
internal enum FixPreviewLineKind
{
    /// <summary>
    /// An unchanged line around a change.
    /// </summary>
    Context,

    /// <summary>
    /// A line the fix removed.
    /// </summary>
    Removed,

    /// <summary>
    /// A line the fix added.
    /// </summary>
    Added,

    /// <summary>
    /// Unchanged lines left out between two changes.
    /// </summary>
    Separator,
}