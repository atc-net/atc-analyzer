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
    public async Task NoDiagnostic_OneLineSummary(DocumentationMode mode)
    {
        const string code = """
                            public class Sample
                            {
                                /// <summary>Gets the name.</summary>
                                public string Name { get; set; } = string.Empty;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code, mode);
    }

    [Theory]
    [InlineData(DocumentationMode.Diagnose)]
    [InlineData(DocumentationMode.None)]
    public async Task NoDiagnostic_MultiLineSummary(DocumentationMode mode)
    {
        const string code = """
                            public class Sample
                            {
                                /// <summary>
                                /// Gets.
                                /// </summary>
                                public string Name { get; set; } = string.Empty;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code, mode);
    }

    [Theory]
    [InlineData(DocumentationMode.Diagnose)]
    [InlineData(DocumentationMode.None)]
    public async Task NoDiagnostic_InheritDoc(DocumentationMode mode)
    {
        const string code = """
                            public class Sample
                            {
                                /// <inheritdoc/>
                                public override string ToString() => "Sample";

                                /// <inheritdoc cref="object.GetHashCode"/>
                                public override int GetHashCode() => 0;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code, mode);
    }

    [Theory]
    [InlineData(DocumentationMode.Diagnose)]
    [InlineData(DocumentationMode.None)]
    public async Task NoDiagnostic_Include(DocumentationMode mode)
    {
        const string code = """
                            public class Sample
                            {
                                /// <include file="docs.xml" path="doc/member"/>
                                public int GetTotal() => 0;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code, mode);
    }

    [Theory]
    [InlineData(DocumentationMode.Diagnose)]
    [InlineData(DocumentationMode.None)]
    public async Task NoDiagnostic_PartialTypeContent(DocumentationMode mode)
    {
        const string code = """
                            /// <content>
                            /// Sample - Orders operations.
                            /// </content>
                            public partial class Sample
                            {
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code, mode);
    }

    [Theory]
    [InlineData(DocumentationMode.Diagnose)]
    [InlineData(DocumentationMode.None)]
    public async Task NoDiagnostic_ParamOnly(DocumentationMode mode)
    {
        const string code = """
                            public class Sample
                            {
                                /// <param name="x">The x.</param>
                                public void Run(int x)
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code, mode);
    }

    [Theory]
    [InlineData(DocumentationMode.Diagnose)]
    [InlineData(DocumentationMode.None)]
    public async Task NoDiagnostic_TagPlusLooseText(DocumentationMode mode)
    {
        const string code = """
                            public class Sample
                            {
                                /// Gets the name.
                                /// <param name="x">X.</param>
                                public void Run(int x)
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code, mode);
    }

    [Theory]
    [InlineData(DocumentationMode.Diagnose)]
    [InlineData(DocumentationMode.None)]
    public async Task NoDiagnostic_EmptyTripleSlash(DocumentationMode mode)
    {
        const string code = """
                            public class Sample
                            {
                                ///
                                public int GetTotal() => 0;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code, mode);
    }

    [Theory]
    [InlineData(DocumentationMode.Diagnose)]
    [InlineData(DocumentationMode.None)]
    public async Task NoDiagnostic_MultiLineDocComment(DocumentationMode mode)
    {
        const string code = """
                            public class Sample
                            {
                                /** Gets the name */
                                public string Name { get; set; } = string.Empty;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code, mode);
    }

    [Theory]
    [InlineData("<exclude/>")]
    [InlineData("<overloads>Calculates things.</overloads>")]
    [InlineData("<threadsafety static=\"true\" instance=\"false\"/>")]
    [InlineData("<preliminary/>")]
    [InlineData("<event>Raised when ready.</event>")]
    public async Task NoDiagnostic_DocumentationToolTag(string tag)
    {
        var code = $$"""
                     public class Sample
                     {
                         /// {{tag}}
                         public int GetTotal() => 0;
                     }
                     """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Theory]
    [InlineData(DocumentationMode.Diagnose)]
    [InlineData(DocumentationMode.None)]
    public async Task NoDiagnostic_CommentAfterBlockCommentOnSameLine(DocumentationMode mode)
    {
        const string code = """
                            public class Sample
                            {
                                /* note */ /// Gets the total.
                                public int GetTotal() => 0;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code, mode);
    }

    [Fact]
    public async Task NoDiagnostic_AutoGeneratedFile()
    {
        const string code = """
                            // <auto-generated/>

                            public class Sample
                            {
                                /// Gets the name
                                public string Name { get; set; } = string.Empty;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }
}