namespace Atc.Analyzer.Sample.Atc240and241;

#pragma warning disable CA1303

/// <summary>
/// This sample demonstrates the ATC240 and ATC241 analyzers.
/// ATC240 (UseXmlDocumentationCommentAnalyzer): Use an XML documentation comment instead of a plain comment.
/// ATC241 (DocumentationCommentWithoutTagsAnalyzer): Documentation comment should use XML tags.
/// - A plain '//' comment directly above a member is flagged by ATC240
/// - A '///' comment without XML tags is flagged by ATC241
/// </summary>
internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("ATC240 and ATC241: XML Documentation Comment Analyzers Demo");

        // Demonstrate valid scenarios
        var validDemo = new ValidExamples();
        validDemo.DemonstrateAllValidScenarios();

        // Demonstrate invalid scenarios (these trigger ATC240 and ATC241 when the pragma is removed)
        var invalidDemo = new InvalidExamples();
        invalidDemo.DemonstrateInvalidScenarios();
    }
}