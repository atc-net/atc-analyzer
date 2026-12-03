namespace Atc.Analyzer.Sample.Atc231;

#pragma warning disable CA1031, CA1303, CA1822, S1186, S108, S2486, SA1513

// These examples trigger ATC231 on purpose
#pragma warning disable ATC231

/// <summary>
/// Demonstrates INVALID formatting for ATC231.
/// These examples will trigger ATC231 warnings when the pragma above is removed.
/// Run with: dotnet build sample/Atc.Analyzer.Sample.Atc231
/// </summary>
internal sealed class InvalidExamples
{
    public bool IsBusy { get; private set; }

    public async Task DemonstrateInvalidScenarios()
    {
        Console.WriteLine("\n=== INVALID Blank Line Around Code Block Examples ===");
        Console.WriteLine("(These trigger ATC231 warnings when the pragma is removed)\n");

        Console.WriteLine("1. No blank lines around try-catch - INVALID");
        await ExampleTryCatch();

        Console.WriteLine("\n2. No blank lines around if - INVALID");
        await ExampleIf();

        Console.WriteLine("\n=== Check build output for ATC231 warnings ===");
    }

    // INVALID: Statement directly before try and directly after the catch closing brace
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

    // INVALID: Statement directly before if and directly after its closing brace
    private async Task ExampleIf()
    {
        IsBusy = true;
        if (DateTime.Now.Year > 2000)
        {
            await Task.Delay(100);
        }
        IsBusy = false;
    }
}