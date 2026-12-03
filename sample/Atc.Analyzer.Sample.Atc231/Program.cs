namespace Atc.Analyzer.Sample.Atc231;

#pragma warning disable CA1303

/// <summary>
/// This sample demonstrates ATC231 analyzer.
/// ATC231 (BlankLineAroundCodeBlockAnalyzer): Require a blank line before and after a code block.
/// - A statement directly above a code block (if, for, foreach, while, do, switch, try, using, lock, fixed, checked) is flagged
/// - A statement directly after the closing brace of a code block is flagged
/// - Two consecutive code blocks are handled by ATC230
/// </summary>
internal static class Program
{
    private static async Task Main()
    {
        Console.WriteLine("ATC231: Blank Line Around Code Block Analyzer Demo");

        // Demonstrate valid scenarios
        var validDemo = new ValidExamples();
        await validDemo.DemonstrateAllValidScenarios();

        // Demonstrate invalid scenarios (these will trigger ATC231 warnings)
        var invalidDemo = new InvalidExamples();
        await invalidDemo.DemonstrateInvalidScenarios();
    }
}