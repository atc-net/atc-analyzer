namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// Helpers for text spans.
/// </summary>
internal static class TextSpans
{
    /// <summary>
    /// Gets whether a span touches a region: they overlap, or the empty one lies inside the other.
    /// </summary>
    /// <param name="span">The span.</param>
    /// <param name="region">The region.</param>
    /// <returns><c>true</c> when the span touches the region.</returns>
    public static bool Touches(
        TextSpan span,
        TextSpan region)
    {
        if (span.IsEmpty)
        {
            return region.IsEmpty
                ? span.Start == region.Start
                : region.Contains(span.Start) || span.Start == region.End;
        }

        return region.IsEmpty
            ? span.Contains(region.Start) || region.Start == span.End
            : span.OverlapsWith(region);
    }
}