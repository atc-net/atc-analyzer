namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// The hits of a rule that share a shape.
/// </summary>
/// <param name="Shape">The shape.</param>
/// <param name="Hits">The hits, in sorted order.</param>
/// <param name="Examples">The hits shown as examples, in sorted order.</param>
internal sealed record ShapeGroup(
    string Shape,
    ImmutableArray<RuleHit> Hits,
    ImmutableArray<RuleHit> Examples);