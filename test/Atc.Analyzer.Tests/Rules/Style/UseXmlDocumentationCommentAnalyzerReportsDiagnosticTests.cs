namespace Atc.Analyzer.Tests.Rules.Style;

#pragma warning disable SA1135 // Using directives must be qualified
using AnalyzerVerifier = CSharpAnalyzerVerifier<UseXmlDocumentationCommentAnalyzer>;
#pragma warning restore SA1135 // Using directives must be qualified

[SuppressMessage("", "AsyncFixer01:The method does not need to use async/await", Justification = "OK - Test code")]
[SuppressMessage("Naming", "MA0048:File name must match type name", Justification = "OK - Partial class")]
public sealed partial class UseXmlDocumentationCommentAnalyzerTests
{
    [Theory]
    [InlineData(DocumentationMode.Diagnose)]
    [InlineData(DocumentationMode.None)]
    public async Task ReportsDiagnostic_SingleLineCommentAboveMethod(DocumentationMode mode)
    {
        const string code = """
                            public class Sample
                            {
                                [|// Gets the total.|]
                                public int GetTotal() => 0;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code, mode);
    }

    [Fact]
    public async Task ReportsDiagnostic_MultiLineBlock()
    {
        const string code = """
                            public class Sample
                            {
                                [|// Line one.
                                // Line two.|]
                                public int GetTotal() => 0;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_CommentAboveAttributes()
    {
        const string code = """
                            using System;

                            public class Sample
                            {
                                [|// Runs.|]
                                [Obsolete]
                                public void Run()
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_EachMemberKind()
    {
        const string code = """
                            using System;

                            [|// A sample class.|]
                            public class Sample
                            {
                                [|// A field.|]
                                private int count;

                                [|// A constant.|]
                                public const int Max = 10;

                                [|// Creates the sample.|]
                                public Sample()
                                {
                                }

                                [|// Finalizes the sample.|]
                                ~Sample()
                                {
                                }

                                [|// Gets the name.|]
                                public string Name { get; set; } = string.Empty;

                                [|// Gets an item.|]
                                public int this[int index] => index;

                                [|// Raised on change.|]
                                public event EventHandler? Changed;

                                [|// Raised on save.|]
                                public event EventHandler Saved
                                {
                                    add { }
                                    remove { }
                                }

                                [|// Gets the total.|]
                                public int GetTotal() => count;

                                [|// Adds two samples.|]
                                public static Sample operator +(Sample left, Sample right) => left;

                                [|// Converts to int.|]
                                public static implicit operator int(Sample sample) => sample.count;
                            }

                            [|// A sample struct.|]
                            public struct SampleStruct
                            {
                            }

                            [|// A sample record.|]
                            public record SampleRecord(string Name);

                            [|// A sample record struct.|]
                            public record struct SampleRecordStruct(int Value);

                            [|// A sample interface.|]
                            public interface ISample
                            {
                            }

                            [|// A sample enum.|]
                            public enum SampleKind
                            {
                                [|// The first value.|]
                                First,
                            }

                            [|// A sample delegate.|]
                            public delegate void SampleHandler();
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_PrivateAndPublicMembers()
    {
        const string code = """
                            public class Sample
                            {
                                [|// The cached total.|]
                                private int total;

                                [|// Gets the total.|]
                                public int GetTotal() => total;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_NestedType()
    {
        const string code = """
                            public class Outer
                            {
                                [|// A nested class.|]
                                public class Inner
                                {
                                    [|// Runs.|]
                                    public void Run()
                                    {
                                    }
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_FourSlashLine()
    {
        const string code = """
                            public class Sample
                            {
                                [|//// Gets the name.|]
                                public string Name { get; set; } = string.Empty;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_ProseEndingWithParenthesis()
    {
        const string code = """
                            public class Sample
                            {
                                [|// Gets the name (cached)|]
                                public string Name { get; set; } = string.Empty;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_OnlyBlockBelowBlankLine()
    {
        const string code = """
                            public class Sample
                            {
                                // First.

                                [|// Second.|]
                                public void Run()
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_CommentBelowFileHeader()
    {
        const string code = """
                            // Copyright (c) Sample.

                            [|// Represents a sample.|]
                            public class Sample
                            {
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MessageContainsMemberName()
    {
        const string code = """
                            public class Sample
                            {
                                {|#0:// Gets the total.|}
                                public int GetTotal() => 0;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(
            code,
            new DiagnosticResult("ATC240", DiagnosticSeverity.Warning)
                .WithLocation(0)
                .WithArguments("GetTotal"));
    }

    [Fact]
    public async Task ReportsDiagnostic_MessageNamesSpecialMembers()
    {
        const string code = """
                            public class Sample
                            {
                                {|#0:// Finalizes.|}
                                ~Sample()
                                {
                                }

                                {|#1:// Adds.|}
                                public static Sample operator +(Sample left, Sample right) => left;

                                {|#2:// Converts.|}
                                public static implicit operator int(Sample sample) => 0;

                                {|#3:// Gets an item.|}
                                public int this[int index] => index;

                                {|#4:// Counts.|}
                                private int first, second;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(
            code,
            new DiagnosticResult("ATC240", DiagnosticSeverity.Warning).WithLocation(0).WithArguments("~Sample"),
            new DiagnosticResult("ATC240", DiagnosticSeverity.Warning).WithLocation(1).WithArguments("operator +"),
            new DiagnosticResult("ATC240", DiagnosticSeverity.Warning).WithLocation(2).WithArguments("operator int"),
            new DiagnosticResult("ATC240", DiagnosticSeverity.Warning).WithLocation(3).WithArguments("this[]"),
            new DiagnosticResult("ATC240", DiagnosticSeverity.Warning).WithLocation(4).WithArguments("first"));
    }
}