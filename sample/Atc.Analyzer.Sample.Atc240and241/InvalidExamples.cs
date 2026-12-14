namespace Atc.Analyzer.Sample.Atc240and241;

#pragma warning disable CA1303, CA1822, S2325

// StyleCop SA1626 also reports a '///' comment without any XML
#pragma warning disable SA1626

// These examples trigger ATC240 and ATC241 on purpose
#pragma warning disable ATC240, ATC241

/// <summary>
/// Demonstrates INVALID documentation comments for ATC240 and ATC241.
/// These examples trigger warnings when the pragma above is removed.
/// Run with: dotnet build sample/Atc.Analyzer.Sample.Atc240and241
/// </summary>
internal sealed class InvalidExamples
{
    // ATC240: Gets the name of the sample.
    public string Name { get; } = "Invalid";

    // ATC240: Calculates the total price including tax.
    // The tax rate is a fraction, such as 0.25.
    public decimal Calculate(
        decimal price,
        decimal taxRate)
        => price * (1 + taxRate);

    /// ATC241: Gets the number of items.
    public int Count { get; } = 3;

    /// ATC241: Gets the <see cref="InvalidExamples"/> itself.
    public InvalidExamples Self => this;

    /// <summary>
    /// Runs the invalid examples.
    /// </summary>
    public void DemonstrateInvalidScenarios()
    {
        Console.WriteLine("\n=== INVALID Documentation Comment Examples ===");
        Console.WriteLine("(These trigger ATC240 and ATC241 warnings when the pragma is removed)\n");
        Console.WriteLine($"1. Plain '//' comment above a property - ATC240: {Name}");
        Console.WriteLine($"2. Plain '//' comment block above a method - ATC240: {Calculate(100m, 0.25m)}");
        Console.WriteLine($"3. '///' comment without tags - ATC241: {Count}");
        Console.WriteLine($"4. '///' comment with only an inline tag - ATC241: {Self.Name}");
    }
}