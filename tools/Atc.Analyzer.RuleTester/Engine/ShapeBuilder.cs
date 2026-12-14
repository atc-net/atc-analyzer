namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// Reduces reported code to its shape, so hits of the same kind can be grouped.
/// </summary>
/// <remarks>
/// Each run of letters, digits and underscores becomes <c>w</c>, and runs of <c>w</c> separated only by spaces
/// become one <c>w</c>. Punctuation, XML and line structure are kept. Lines are trimmed, and consecutive identical
/// lines collapse into one.
/// </remarks>
internal static class ShapeBuilder
{
    private static readonly Regex WordRun = new(
        @"[\p{L}\p{N}_]+",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    private static readonly Regex WordsSeparatedBySpaces = new(
        "w(?:[ \t]+w)+",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    /// <summary>
    /// Gets the shape of a text.
    /// </summary>
    /// <param name="text">The reported code.</param>
    /// <returns>The shape, with lines separated by <c>\n</c>.</returns>
    public static string GetShape(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        var lines = new List<string>();
        foreach (var line in text.Split('\n'))
        {
            var shape = WordsSeparatedBySpaces.Replace(
                WordRun.Replace(line.Trim(), "w"),
                "w");

            if (lines.Count == 0 || !string.Equals(lines[^1], shape, StringComparison.Ordinal))
            {
                lines.Add(shape);
            }
        }

        return string.Join('\n', lines);
    }
}