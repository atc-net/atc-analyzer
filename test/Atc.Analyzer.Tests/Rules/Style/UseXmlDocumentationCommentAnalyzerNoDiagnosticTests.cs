namespace Atc.Analyzer.Tests.Rules.Style;

#pragma warning disable SA1135 // Using directives must be qualified
using AnalyzerVerifier = CSharpAnalyzerVerifier<UseXmlDocumentationCommentAnalyzer>;
#pragma warning restore SA1135 // Using directives must be qualified

[SuppressMessage("", "AsyncFixer01:The method does not need to use async/await", Justification = "OK - Test code")]
[SuppressMessage("Naming", "MA0048:File name must match type name", Justification = "OK - Partial class")]
public sealed partial class UseXmlDocumentationCommentAnalyzerTests
{
    [Fact]
    public async Task NoDiagnostic_BlankLineBetweenCommentAndMember()
    {
        const string code = """
                            public class Sample
                            {
                                // Helpers

                                public int GetTotal() => 0;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_DirectiveBetweenCommentAndMember()
    {
        const string code = """
                            public class Sample
                            {
                                // Pragma note.
                            #pragma warning disable CA1822
                                public void First()
                                {
                                }
                            #pragma warning restore CA1822

                                // Region note.
                                #region Members
                                public void Second()
                                {
                                }
                                #endregion

                                // Condition note.
                            #if true
                                public void Third()
                                {
                                }
                            #endif
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_CommentBetweenAttributesAndModifiers()
    {
        const string code = """
                            using System;

                            public class Sample
                            {
                                [Obsolete]
                                // Note.
                                public void Run()
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_EndOfLineComment()
    {
        const string code = """
                            public class Sample
                            {
                                public int A; // cached
                                public int B;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Theory]
    [InlineData(DocumentationMode.Diagnose)]
    [InlineData(DocumentationMode.None)]
    public async Task NoDiagnostic_MemberWithXmlDocAndNote(DocumentationMode mode)
    {
        const string code = """
                            public class Sample
                            {
                                /// <summary>Gets the total.</summary>
                                // Note.
                                public int GetTotal() => 0;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code, mode);
    }

    [Theory]
    [InlineData(DocumentationMode.Diagnose)]
    [InlineData(DocumentationMode.None)]
    public async Task NoDiagnostic_MemberWithMultiLineDocComment(DocumentationMode mode)
    {
        const string code = """
                            public class Sample
                            {
                                /** <summary>Gets the total.</summary> */
                                public int GetTotal() => 0;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code, mode);
    }

    [Fact]
    public async Task NoDiagnostic_TripleSlashInNoneMode()
    {
        const string code = """
                            public class Sample
                            {
                                /// Gets the name
                                public string Name { get; set; } = string.Empty;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code, DocumentationMode.None);
    }

    [Theory]
    [InlineData("TODO")]
    [InlineData("HACK")]
    [InlineData("FIXME")]
    [InlineData("UNDONE")]
    [InlineData("BUG")]
    [InlineData("ReSharper")]
    [InlineData("NOSONAR")]
    [InlineData("lang=")]
    [InlineData("language=")]
    [InlineData("<auto-generated")]
    [InlineData("cspell:")]
    [InlineData("Stryker")]
    [InlineData("NCrunch")]
    [InlineData("csharpier-ignore")]
    [InlineData("@formatter:off")]
    public async Task NoDiagnostic_EachMarkerPrefix(string marker)
    {
        var code = $$"""
                     public class Sample
                     {
                         // {{marker}} something
                         public int GetTotal() => 0;
                     }
                     """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_SlashBanner()
    {
        const string code = """
                            public class Sample
                            {
                                //////////////////////////////
                                // Public API
                                //////////////////////////////
                                public int GetTotal() => 0;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_ContinuedEndOfLineComment()
    {
        const string code = """
                            public class Sample
                            {
                                private int count;      // number of items
                                                        // (including deleted)
                                private int size;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_MarkerInsideBlock()
    {
        const string code = """
                            public class Sample
                            {
                                // Gets the total.
                                // TODO: cache it
                                public int GetTotal() => 0;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_MarkerWithoutSpaceOrLowercase()
    {
        const string code = """
                            public class Sample
                            {
                                //TODO fix
                                public int GetTotal() => 0;

                                // todo: fix
                                public int GetCount() => 0;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_DividerLine()
    {
        const string code = """
                            public class Sample
                            {
                                // -----
                                public int GetTotal() => 0;

                                // =====
                                public int GetCount() => 0;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_OnlyEmptyCommentLines()
    {
        const string code = """
                            public class Sample
                            {
                                //
                                //
                                public int GetTotal() => 0;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Theory]
    [InlineData("// Run();")]
    [InlineData("// {")]
    [InlineData("// }")]
    [InlineData("// [Fact(Skip = \"flaky\")]")]
    [InlineData("// [Obsolete]")]
    [InlineData("// public void Old(int x)")]
    public async Task NoDiagnostic_CommentedOutCode(string commentLine)
    {
        var code = $$"""
                     public class Sample
                     {
                         {{commentLine}}
                         public void Run()
                         {
                         }
                     }
                     """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Theory]
    [InlineData("// Value3,")]
    [InlineData("// Value3 = 3,")]
    public async Task NoDiagnostic_CommentedOutEnumMember(string commentLine)
    {
        var code = $$"""
                     public enum SampleKind
                     {
                         Value1,
                         {{commentLine}}
                         Value4,
                     }
                     """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_CommentInsideMethodBody()
    {
        const string code = """
                            public class Sample
                            {
                                public int GetTotal()
                                {
                                    // Arrange
                                    var total = 0;
                                    return total;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_AutoGeneratedFile()
    {
        const string code = """
                            // <auto-generated/>

                            public class Sample
                            {
                                // Gets the total.
                                public int GetTotal() => 0;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_FileHeaderAboveFirstType()
    {
        const string code = """
                            // Copyright (c) Sample.
                            public class Sample
                            {
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Theory]
    [InlineData("#nullable enable")]
    [InlineData("")]
    public async Task NoDiagnostic_FileHeaderBelowDirectiveOrBlankLine(string firstLine)
    {
        var code = firstLine + "\n" +
                   """
                   // Copyright (c) Sample.
                   public class Sample
                   {
                   }
                   """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Theory]
    [InlineData("===== Properties =====")]
    [InlineData("--- Helpers ---")]
    [InlineData("## Section ##")]
    public async Task NoDiagnostic_FramedHeading(string heading)
    {
        var code = $$"""
                     public class Sample
                     {
                         // {{heading}}
                         public int GetTotal() => 0;
                     }
                     """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_CommentAfterBlockCommentOnSameLine()
    {
        const string code = """
                            public class Sample
                            {
                                /* note */ // Gets the total.
                                public int GetTotal() => 0;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }
}