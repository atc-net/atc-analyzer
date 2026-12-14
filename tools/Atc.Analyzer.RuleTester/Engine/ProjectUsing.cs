namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// A <c>&lt;Using Include="..."/&gt;</c> item of a project file.
/// </summary>
/// <param name="Name">The namespace or type.</param>
/// <param name="Alias">The alias, or <c>null</c>.</param>
/// <param name="IsStatic">Whether it is a <c>using static</c>.</param>
internal sealed record ProjectUsing(
    string Name,
    string? Alias,
    bool IsStatic);