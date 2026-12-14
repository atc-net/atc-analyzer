namespace Atc.Analyzer.Tests.Rules.Style;

#pragma warning disable SA1135 // Using directives must be qualified
using AnalyzerVerifier = CSharpAnalyzerVerifier<DocumentationCommentWithoutTagsAnalyzer>;
#pragma warning restore SA1135 // Using directives must be qualified

[SuppressMessage("", "AsyncFixer01:The method does not need to use async/await", Justification = "OK - Test code")]
[SuppressMessage("Naming", "MA0048:File name must match type name", Justification = "OK - Partial class")]
public sealed partial class DocumentationCommentWithoutTagsAnalyzerTests
{
    [Theory]
    [InlineData(DocumentationMode.Diagnose)]
    [InlineData(DocumentationMode.None)]
    public async Task ReportsDiagnostic_SingleLineWithoutTags(DocumentationMode mode)
    {
        const string code = """
                            public class Sample
                            {
                                [|/// Gets the name|]
                                public string Name { get; set; } = string.Empty;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code, mode);
    }

    [Theory]
    [InlineData(DocumentationMode.Diagnose)]
    [InlineData(DocumentationMode.None)]
    public async Task ReportsDiagnostic_MultiLineWithoutTags(DocumentationMode mode)
    {
        const string code = """
                            public class Sample
                            {
                                [|/// Line one.
                                /// Line two.|]
                                public int GetTotal() => 0;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code, mode);
    }

    [Theory]
    [InlineData(DocumentationMode.Diagnose)]
    [InlineData(DocumentationMode.None)]
    public async Task ReportsDiagnostic_InlineTagsOnly(DocumentationMode mode)
    {
        const string code = """
                            public class Sample
                            {
                                [|/// Gets the <see cref="Sample"/>.|]
                                public Sample GetSample() => this;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code, mode);
    }

    [Theory]
    [InlineData(DocumentationMode.Diagnose)]
    [InlineData(DocumentationMode.None)]
    public async Task ReportsDiagnostic_GenericTypeInText(DocumentationMode mode)
    {
        const string code = """
                            public class Sample
                            {
                                [|/// Returns a List<int> of ids|]
                                public int[] GetIds() => [];
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code, mode);
    }

    [Theory]
    [InlineData(DocumentationMode.Diagnose)]
    [InlineData(DocumentationMode.None)]
    public async Task ReportsDiagnostic_BlocksSeparatedByBlankLine(DocumentationMode mode)
    {
        const string code = """
                            public class Sample
                            {
                                [|/// Gets the first part.

                                /// Gets the second part.|]
                                public string Name { get; set; } = string.Empty;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code, mode);
    }

    [Theory]
    [InlineData(DocumentationMode.Diagnose)]
    [InlineData(DocumentationMode.None)]
    public async Task ReportsDiagnostic_TaglessBlockBelowUnattachedDocumentation(DocumentationMode mode)
    {
        const string code = """
                            public class Sample
                            {
                                /// <summary>Old.</summary>
                                // public int Old;
                                [|/// Gets the name|]
                                public string Name { get; set; } = string.Empty;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code, mode);
    }

    [Fact]
    public async Task ReportsDiagnostic_MessageContainsMemberName()
    {
        const string code = """
                            public class Sample
                            {
                                {|#0:/// Gets the name|}
                                public string Name { get; set; } = string.Empty;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(
            code,
            new DiagnosticResult("ATC241", DiagnosticSeverity.Warning)
                .WithLocation(0)
                .WithArguments("Name"));
    }
}