namespace Atc.Analyzer.Sample.Atc240and241;

#pragma warning disable CA1303, MA0026, SA1512

/// <summary>
/// Demonstrates VALID documentation comments for ATC240 and ATC241.
/// None of these members are reported.
/// </summary>
internal sealed class ValidExamples
{
    /// <summary>
    /// Gets the name of the sample.
    /// </summary>
    public string Name { get; } = "Valid";

    // TODO: Replace the fixed total with a calculation
    public int Total { get; } = 42;

    // Helpers

    public int Count { get; } = 3;

    // public int OldTotal { get; } = 0;
    public int NewTotal { get; } = 1;

    /// <inheritdoc/>
    public override string ToString() => Name;

    /// <summary>
    /// Runs the valid examples.
    /// </summary>
    public void DemonstrateAllValidScenarios()
    {
        Console.WriteLine("\n=== Valid Documentation Comment Examples ===\n");
        Console.WriteLine($"1. Member with <summary> - VALID: {Name}");
        Console.WriteLine($"2. Marker comment (TODO) - VALID: {Total}");
        Console.WriteLine($"3. Section comment followed by a blank line - VALID: {Count}");
        Console.WriteLine($"4. Commented-out code - VALID: {NewTotal}");
        Console.WriteLine($"5. <inheritdoc/> - VALID: {ToString()}");
    }
}