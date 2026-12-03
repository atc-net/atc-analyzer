namespace Atc.Analyzer.Sample.Atc231;

#pragma warning disable CA1031, CA1303, CA1822, S1186, S2325, S108, S2486

/// <summary>
/// Demonstrates valid formatting for ATC231.
/// All examples show a blank line between a code block and the statements around it.
/// </summary>
internal sealed class ValidExamples
{
    public bool IsBusy { get; private set; }

    public async Task DemonstrateAllValidScenarios()
    {
        Console.WriteLine("\n=== Valid Blank Line Around Code Block Examples ===\n");

        Console.WriteLine("1. Blank lines around try-catch - VALID");
        await ExampleTryCatch();

        Console.WriteLine("\n2. Blank lines around if - VALID");
        await ExampleIf();

        Console.WriteLine("\n3. Blank line after while, before return - VALID");
        Console.WriteLine($"   Result: {ExampleWhile(15)}");

        Console.WriteLine("\n4. Code block first and last in the method - VALID");
        ExampleBlockOnly(true);

        Console.WriteLine("\n=== All examples demonstrate VALID formatting ===");
    }

    // Valid: Blank line before try and after the catch closing brace
    private async Task ExampleTryCatch()
    {
        IsBusy = true;

        try
        {
            await Task.Delay(100);
        }
        catch
        {
        }

        IsBusy = false;
    }

    // Valid: Blank line before if and after its closing brace
    private async Task ExampleIf()
    {
        IsBusy = true;

        if (DateTime.Now.Year > 2000)
        {
            await Task.Delay(100);
        }

        IsBusy = false;
    }

    // Valid: Blank line after the while block, comment belongs to the return
    private static int ExampleWhile(int value)
    {
        while (value > 10)
        {
            value--;
        }

        // Return the result
        return value;
    }

    // Valid: No statement before or after the block
    private static void ExampleBlockOnly(bool flag)
    {
        if (flag)
        {
            Console.WriteLine("   Flag is set");
        }
    }
}