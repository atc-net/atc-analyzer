namespace Atc.Analyzer.RuleTester.Tests.Engine;

public sealed class HitSelectionTests
{
    [Fact]
    public void GroupByShape_SortsByCountThenShape()
    {
        RuleHit[] hits =
        [
            TestHits.Create("a.cs", 1, "// Copyright (c) X"),
            TestHits.Create("a.cs", 2, "// Gets the total."),
            TestHits.Create("a.cs", 3, "// === A ==="),
            TestHits.Create("a.cs", 4, "// Returns the name."),
        ];

        var groups = HitSelection.GroupByShape(hits, examples: 2);

        groups.Select(group => (group.Shape, group.Hits.Length)).Should().Equal(
            ("// w.", 2),
            ("// === w ===", 1),
            ("// w (w) w", 1));

        groups[0].Hits.Should().Equal(hits[1], hits[3]);
    }

    [Fact]
    public void GroupByShape_ExamplesPreferDifferentFiles()
    {
        List<RuleHit> hits = [.. TestHits.CreateMany("a.cs", 3), .. TestHits.CreateMany("b.cs", 1)];

        var twoExamples = HitSelection.GroupByShape(hits, examples: 2).Single().Examples;
        var threeExamples = HitSelection.GroupByShape(hits, examples: 3).Single().Examples;

        twoExamples.Should().Equal(hits[0], hits[3]);
        threeExamples.Should().Equal(hits[0], hits[1], hits[3]);
    }

    [Fact]
    public void GroupByShape_FewerHitsThanExamples_ShowsAll()
    {
        var hits = TestHits.CreateMany("a.cs", 1);

        HitSelection.GroupByShape(hits, examples: 2).Single().Examples.Should().Equal(hits);
    }

    [Fact]
    public void PickFixChecks_IncludesExamplesFirst()
    {
        var hits = TestHits.CreateMany("a.cs", 10);
        RuleHit[] examples = [hits[7], hits[3]];

        var picked = HitSelection.PickFixChecks(hits, examples, maxFixChecks: 4);

        picked.Should().HaveCount(4);
        picked.Take(2).Should().Equal(hits[7], hits[3]);
        picked.Skip(2).Should().NotContain(examples);
        picked.Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public void PickFixChecks_ExamplesBeyondBudget_AreStillChecked()
    {
        var hits = TestHits.CreateMany("a.cs", 10);
        RuleHit[] examples = [hits[0], hits[4], hits[8]];

        var picked = HitSelection.PickFixChecks(hits, examples, maxFixChecks: 2);

        picked.Should().Equal(examples);
    }

    [Fact]
    public void PickFixChecks_SpreadsRemainingBudget()
    {
        var hits = TestHits.CreateMany("a.cs", 100);

        var picked = HitSelection.PickFixChecks(hits, [], maxFixChecks: 10);

        picked.Should().Equal(Enumerable.Range(0, 10).Select(index => hits[index * 10]));
    }

    [Fact]
    public void PickFixChecks_BudgetAboveHitCount_ChecksAll()
    {
        var hits = TestHits.CreateMany("a.cs", 5);

        HitSelection.PickFixChecks(hits, [hits[2]], maxFixChecks: 200).Should().BeEquivalentTo(hits);
    }

    [Fact]
    public void PickFixChecks_ZeroMeansAll()
    {
        var hits = TestHits.CreateMany("a.cs", 300);

        HitSelection.PickFixChecks(hits, [hits[5]], maxFixChecks: 0).Should().HaveCount(300).And.OnlyHaveUniqueItems();
    }
}