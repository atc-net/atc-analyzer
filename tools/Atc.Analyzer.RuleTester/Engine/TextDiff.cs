namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// A line-based difference between two texts, with context lines around each change.
/// </summary>
internal static class TextDiff
{
    // Above this many cells, the changed region is shown as removed and then added, without a line-by-line match
    private const int MaxMatchCells = 4_000_000;

    /// <summary>
    /// Builds the changed lines of two texts.
    /// </summary>
    /// <param name="oldText">The text before the change.</param>
    /// <param name="newText">The text after the change.</param>
    /// <param name="contextLines">The number of unchanged lines shown around each change.</param>
    /// <returns>The lines; empty when the texts have the same lines.</returns>
    public static ImmutableArray<FixPreviewLine> Build(
        SourceText oldText,
        SourceText newText,
        int contextLines)
    {
        ArgumentNullException.ThrowIfNull(oldText);
        ArgumentNullException.ThrowIfNull(newText);

        var lines = Diff(GetLines(oldText), GetLines(newText));
        return WithContext(lines, contextLines);
    }

    /// <summary>
    /// Gets the lines of a text, without their end-of-line.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <returns>The lines.</returns>
    public static List<string> GetLines(SourceText text)
    {
        ArgumentNullException.ThrowIfNull(text);

        return text.Lines
            .Select(line => line.ToString())
            .ToList();
    }

    /// <summary>
    /// Gets the changed regions of two texts: each run of changed lines, narrowed to the characters that differ. These
    /// are the changes the preview shows, wherever the same code appears again in the text.
    /// </summary>
    /// <param name="oldText">The text before the change.</param>
    /// <param name="newText">The text after the change.</param>
    /// <returns>The changed regions, in order; empty when the texts have the same lines.</returns>
    public static ImmutableArray<(TextSpan OldSpan, TextSpan NewSpan)> GetChangedSpans(
        SourceText oldText,
        SourceText newText)
    {
        ArgumentNullException.ThrowIfNull(oldText);
        ArgumentNullException.ThrowIfNull(newText);

        var lines = Diff(GetLines(oldText), GetLines(newText));
        var result = ImmutableArray.CreateBuilder<(TextSpan OldSpan, TextSpan NewSpan)>();
        int oldLine = 0, newLine = 0, index = 0;
        while (index < lines.Count)
        {
            if (lines[index].Kind == FixPreviewLineKind.Context)
            {
                oldLine++;
                newLine++;
                index++;
                continue;
            }

            var (oldFrom, newFrom) = (oldLine, newLine);
            for (; index < lines.Count && lines[index].Kind != FixPreviewLineKind.Context; index++)
            {
                if (lines[index].Kind == FixPreviewLineKind.Removed)
                {
                    oldLine++;
                }
                else
                {
                    newLine++;
                }
            }

            result.Add(Narrow(
                oldText,
                GetLinesSpan(oldText, oldFrom, oldLine),
                newText,
                GetLinesSpan(newText, newFrom, newLine)));
        }

        return result.ToImmutable();
    }

    // The lines from (inclusive) to (exclusive) with their line breaks; empty at the start of line "from" for no lines
    private static TextSpan GetLinesSpan(
        SourceText text,
        int from,
        int to)
    {
        var start = from < text.Lines.Count
            ? text.Lines[from].Start
            : text.Length;
        return to > from
            ? TextSpan.FromBounds(start, text.Lines[to - 1].EndIncludingLineBreak)
            : new TextSpan(start, 0);
    }

    // Drops the characters the two regions start and end with
    private static (TextSpan OldSpan, TextSpan NewSpan) Narrow(
        SourceText oldText,
        TextSpan oldSpan,
        SourceText newText,
        TextSpan newSpan)
    {
        var oldPart = oldText.ToString(oldSpan);
        var newPart = newText.ToString(newSpan);

        var prefix = 0;
        while (prefix < oldPart.Length &&
               prefix < newPart.Length &&
               oldPart[prefix] == newPart[prefix])
        {
            prefix++;
        }

        var suffix = 0;
        while (suffix < oldPart.Length - prefix &&
               suffix < newPart.Length - prefix &&
               oldPart[^(suffix + 1)] == newPart[^(suffix + 1)])
        {
            suffix++;
        }

        return (
            TextSpan.FromBounds(oldSpan.Start + prefix, oldSpan.End - suffix),
            TextSpan.FromBounds(newSpan.Start + prefix, newSpan.End - suffix));
    }

    private static List<FixPreviewLine> Diff(
        List<string> oldLines,
        List<string> newLines)
    {
        var prefix = 0;
        while (prefix < oldLines.Count &&
               prefix < newLines.Count &&
               string.Equals(oldLines[prefix], newLines[prefix], StringComparison.Ordinal))
        {
            prefix++;
        }

        var suffix = 0;
        while (suffix < oldLines.Count - prefix &&
               suffix < newLines.Count - prefix &&
               string.Equals(oldLines[^(suffix + 1)], newLines[^(suffix + 1)], StringComparison.Ordinal))
        {
            suffix++;
        }

        var result = new List<FixPreviewLine>(oldLines.Count + newLines.Count);
        result.AddRange(oldLines.Take(prefix).Select(line => new FixPreviewLine(FixPreviewLineKind.Context, line)));
        result.AddRange(DiffMiddle(
            oldLines.GetRange(prefix, oldLines.Count - prefix - suffix),
            newLines.GetRange(prefix, newLines.Count - prefix - suffix)));
        result.AddRange(oldLines.Skip(oldLines.Count - suffix).Select(line => new FixPreviewLine(FixPreviewLineKind.Context, line)));
        return result;
    }

    private static List<FixPreviewLine> DiffMiddle(
        List<string> oldLines,
        List<string> newLines)
    {
        var result = new List<FixPreviewLine>();
        if ((long)oldLines.Count * newLines.Count > MaxMatchCells)
        {
            result.AddRange(oldLines.Select(line => new FixPreviewLine(FixPreviewLineKind.Removed, line)));
            result.AddRange(newLines.Select(line => new FixPreviewLine(FixPreviewLineKind.Added, line)));
            return result;
        }

        // Length of the longest common subsequence of oldLines[i..] and newLines[j..]
        var width = newLines.Count + 1;
        var common = new int[(oldLines.Count + 1) * width];
        for (var i = oldLines.Count - 1; i >= 0; i--)
        {
            for (var j = newLines.Count - 1; j >= 0; j--)
            {
                common[(i * width) + j] = string.Equals(oldLines[i], newLines[j], StringComparison.Ordinal)
                    ? common[((i + 1) * width) + j + 1] + 1
                    : System.Math.Max(common[((i + 1) * width) + j], common[(i * width) + j + 1]);
            }
        }

        var removed = new List<FixPreviewLine>();
        var added = new List<FixPreviewLine>();
        int oldIndex = 0, newIndex = 0;
        while (oldIndex < oldLines.Count || newIndex < newLines.Count)
        {
            if (oldIndex < oldLines.Count &&
                newIndex < newLines.Count &&
                string.Equals(oldLines[oldIndex], newLines[newIndex], StringComparison.Ordinal))
            {
                // Each changed run is shown as its removed lines, then its added lines
                result.AddRange(removed);
                result.AddRange(added);
                removed.Clear();
                added.Clear();
                result.Add(new FixPreviewLine(FixPreviewLineKind.Context, oldLines[oldIndex]));
                oldIndex++;
                newIndex++;
            }
            else if (newIndex >= newLines.Count ||
                     (oldIndex < oldLines.Count &&
                      common[((oldIndex + 1) * width) + newIndex] >= common[(oldIndex * width) + newIndex + 1]))
            {
                removed.Add(new FixPreviewLine(FixPreviewLineKind.Removed, oldLines[oldIndex]));
                oldIndex++;
            }
            else
            {
                added.Add(new FixPreviewLine(FixPreviewLineKind.Added, newLines[newIndex]));
                newIndex++;
            }
        }

        result.AddRange(removed);
        result.AddRange(added);
        return result;
    }

    private static ImmutableArray<FixPreviewLine> WithContext(
        List<FixPreviewLine> lines,
        int contextLines)
    {
        var shown = new bool[lines.Count];
        for (var index = 0; index < lines.Count; index++)
        {
            if (lines[index].Kind == FixPreviewLineKind.Context)
            {
                continue;
            }

            var from = System.Math.Max(0, index - contextLines);
            var to = System.Math.Min(lines.Count - 1, index + contextLines);
            for (var near = from; near <= to; near++)
            {
                shown[near] = true;
            }
        }

        var result = ImmutableArray.CreateBuilder<FixPreviewLine>();
        var previous = -1;
        for (var index = 0; index < lines.Count; index++)
        {
            if (!shown[index])
            {
                continue;
            }

            if (previous >= 0 && index > previous + 1)
            {
                result.Add(new FixPreviewLine(FixPreviewLineKind.Separator, "..."));
            }

            result.Add(lines[index]);
            previous = index;
        }

        return result.ToImmutable();
    }
}