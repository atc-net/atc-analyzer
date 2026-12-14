namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// Groups the hits of a rule by shape, and picks the hits shown as examples and the hits whose fixes are checked.
/// </summary>
internal static class HitSelection
{
    /// <summary>
    /// Groups the hits of a rule by the shape of the reported code.
    /// </summary>
    /// <param name="hitsOfRule">The hits of one rule, in sorted order.</param>
    /// <param name="examples">The number of examples per shape.</param>
    /// <returns>The groups, the most common shape first, then by shape.</returns>
    public static ImmutableArray<ShapeGroup> GroupByShape(
        IReadOnlyList<RuleHit> hitsOfRule,
        int examples)
    {
        ArgumentNullException.ThrowIfNull(hitsOfRule);

        return hitsOfRule
            .GroupBy(hit => ShapeBuilder.GetShape(hit.ReportedText), StringComparer.Ordinal)
            .Select(group =>
            {
                var hits = group.ToImmutableArray();
                return new ShapeGroup(group.Key, hits, PickExamples(hits, examples));
            })
            .OrderByDescending(group => group.Hits.Length)
            .ThenBy(group => group.Shape, StringComparer.Ordinal)
            .ToImmutableArray();
    }

    /// <summary>
    /// Picks the hits of a rule whose fixes are checked.
    /// </summary>
    /// <param name="hitsOfRule">The hits of one rule, in sorted order.</param>
    /// <param name="shownExamples">The hits shown as examples; their fixes are always checked.</param>
    /// <param name="maxFixChecks">The number of fix checks per rule; <c>0</c> checks every hit.</param>
    /// <returns>The shown examples, then other hits spread evenly over the rest, up to the budget.</returns>
    public static ImmutableArray<RuleHit> PickFixChecks(
        IReadOnlyList<RuleHit> hitsOfRule,
        IReadOnlyCollection<RuleHit> shownExamples,
        int maxFixChecks)
    {
        ArgumentNullException.ThrowIfNull(hitsOfRule);
        ArgumentNullException.ThrowIfNull(shownExamples);

        var examples = new HashSet<RuleHit>(shownExamples);
        var picked = shownExamples.Distinct().ToList();
        var others = hitsOfRule
            .Where(hit => !examples.Contains(hit))
            .ToList();

        var budget = maxFixChecks <= 0
            ? others.Count
            : maxFixChecks - picked.Count;

        if (budget >= others.Count)
        {
            picked.AddRange(others);
        }
        else
        {
            for (var index = 0; index < budget; index++)
            {
                picked.Add(others[index * others.Count / budget]);
            }
        }

        return picked.ToImmutableArray();
    }

    // A hit from a file not used yet first, then the remaining hits, in sorted order
    private static ImmutableArray<RuleHit> PickExamples(
        ImmutableArray<RuleHit> hits,
        int examples)
    {
        var picked = new SortedSet<int>();
        var usedFiles = new HashSet<string>(StringComparer.Ordinal);

        for (var index = 0; index < hits.Length && picked.Count < examples; index++)
        {
            if (usedFiles.Add(hits[index].RelativePath))
            {
                picked.Add(index);
            }
        }

        for (var index = 0; index < hits.Length && picked.Count < examples; index++)
        {
            picked.Add(index);
        }

        return picked
            .Select(index => hits[index])
            .ToImmutableArray();
    }
}