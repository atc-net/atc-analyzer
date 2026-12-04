namespace Atc.Analyzer.Tests.Rules.Style;

#pragma warning disable SA1135 // Using directives must be qualified
using AnalyzerVerifier = CSharpAnalyzerVerifier<ExpressionBodyAnalyzer>;
#pragma warning restore SA1135 // Using directives must be qualified

[SuppressMessage("", "AsyncFixer01:The method does not need to use async/await", Justification = "OK - Test code")]
[SuppressMessage("", "SA1135::The method does not need to use async/await", Justification = "OK - Test code")]
[SuppressMessage("Naming", "MA0048:File name must match type name", Justification = "OK - Partial class")]
public sealed partial class ExpressionBodyAnalyzerTests
{
    [Fact]
    public async Task ReportsDiagnostic_MethodWithSimpleReturnStatement()
    {
        const string code = """
                            public class Sample
                            {
                                public static string [|GetData|]()
                                {
                                    return "Sample Data";
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodWithSimpleReturnStatement_IntValue()
    {
        const string code = """
                            public class Sample
                            {
                                public static int [|GetNumber|]()
                                {
                                    return 42;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodWithSimpleReturnStatement_Expression()
    {
        const string code = """
                            public class Sample
                            {
                                public static int [|Calculate|](int x, int y)
                                {
                                    return x + y;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_PrivateMethod()
    {
        const string code = """
                            public class Sample
                            {
                                private static string [|GetData|]()
                                {
                                    return "Sample Data";
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_InstanceMethod()
    {
        const string code = """
                            public class Sample
                            {
                                public string [|GetData|]()
                                {
                                    return "Sample Data";
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_ExpressionBodyExceeds80Characters()
    {
        const string code = """
                            public class Sample
                            {
                                public static string GetData() [|=>|] "Sample Dataaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_TernaryExpressionWithArrowOnSameLine()
    {
        const string code = """
                            public class Sample
                            {
                                private static string[] SetHelpArgumentIfNeeded(string[] args) [|=>|]
                                    args.Length == 0
                                        ? new[] { "help" }
                                        : args;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_GetAccessorWithBlockBody()
    {
        const string code = """
                            public class Sample
                            {
                                private string name = string.Empty;

                                public string Name
                                {
                                    [|get|]
                                    {
                                        return name;
                                    }
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodWithMethodCallReturn()
    {
        const string code = """
                            public class Sample
                            {
                                public static string [|GetUpperCase|](string input)
                                {
                                    return input.ToUpper();
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodWithTernaryInReturn()
    {
        const string code = """
                            public class Sample
                            {
                                public static int [|GetValue|](bool condition)
                                {
                                    return condition ? 1 : 0;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodWithNullCoalescing()
    {
        const string code = """
                            public class Sample
                            {
                                public static string [|GetName|](string? input)
                                {
                                    return input ?? "default";
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_AsyncMethodWithReturn()
    {
        const string code = """
                            using System.Threading.Tasks;

                            public class Sample
                            {
                                public static async Task<string> [|GetDataAsync|]()
                                {
                                    return await Task.FromResult("data");
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodWithLambdaReturn()
    {
        const string code = """
                            using System;

                            public class Sample
                            {
                                public static Func<int, int> [|GetMultiplier|](int factor)
                                {
                                    return x => x * factor;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodWithNewObjectReturn()
    {
        const string code = """
                            public class Sample
                            {
                                public static object [|CreateObject|]()
                                {
                                    return new object();
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodWithArrayReturn()
    {
        const string code = """
                            public class Sample
                            {
                                public static int[] [|GetArray|]()
                                {
                                    return new[] { 1, 2, 3 };
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_GenericMethod()
    {
        const string code = """
                            public class Sample
                            {
                                public static T [|GetDefault|]<T>()
                                {
                                    return default(T)!;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    [SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
    public async Task ReportsDiagnostic_ExpressionBodyExceedsCustomLimit()
    {
        // This line is ~60 characters, within default 80 but exceeds configured 50
        const string code = """
                            public class Sample
                            {
                                public static string GetData() [|=>|] "Sample Data Here";
                            }
                            """;

        var test = new CSharpAnalyzerTest<ExpressionBodyAnalyzer, DefaultVerifier>
        {
            ReferenceAssemblies = ReferenceAssemblies.Net.Net90,
            TestCode = code,
            CompilerDiagnostics = CompilerDiagnostics.None,
        };

        test.TestState.AnalyzerConfigFiles.Add((
            "/.editorconfig",
            """
            root = true

            [*]
            dotnet_diagnostic.ATC210.max_line_length = 50
            """));

        await test.RunAsync();
    }

    [Fact]
    public async Task ReportsDiagnostic_ExpressionBodyOneOverMaxLineLength()
    {
        // The line with the arrow is 81 characters
        const string code = """
                            public class Sample
                            {
                                public static string GetData() [|=>|] "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_WrappedParameters_LongArrowLine()
    {
        const string code = """
                            public class Sample
                            {
                                public static string GetData(
                                    int x,
                                    int y) [|=>|] "Sample Dataaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_ConstraintClause_LongArrowLine()
    {
        const string code = """
                            public class Sample
                            {
                                public static string Describe<T>()
                                    where T : class [|=>|] "Description of the type parameter that is quite long";
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MultiLineTernaryStartingOnArrowLine()
    {
        const string code = """
                            public class Sample
                            {
                                private static string[] SetArgs(string[] args) [|=>|] args.Length == 0
                                    ? new[] { "help" }
                                    : args;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_WrappedParameters_MultiLineTernaryWithArrowOnSameLine()
    {
        const string code = """
                            public class Sample
                            {
                                public static int GetValue(
                                    bool condition,
                                    int value) [|=>|]
                                    condition
                                        ? value
                                        : 0;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_PropertyExpressionBodyExceedsMaxLineLength()
    {
        const string code = """
                            public class Sample
                            {
                                public string Description [|=>|] "Sample description that is way too long to fit on one line";
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_PropertyMultiLineTernaryWithArrowOnSameLine()
    {
        const string code = """
                            public class Sample
                            {
                                private bool flag;

                                public string Description [|=>|] flag
                                    ? "On"
                                    : "Off";
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_AccessorMultiLineTernaryWithArrowOnSameLine()
    {
        const string code = """
                            public class Sample
                            {
                                private bool flag;

                                public int First
                                {
                                    get [|=>|]
                                        flag
                                            ? 1
                                            : 0;
                                }

                                public int Second
                                {
                                    get [|=>|] flag
                                        ? 1
                                        : 0;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_GetAccessorInSingleLineProperty()
    {
        const string code = """
                            public class Sample
                            {
                                private string name = string.Empty;

                                public string Name { [|get|] { return name; } }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_IndexerGetAccessorWithBlockBody()
    {
        const string code = """
                            public class Sample
                            {
                                private readonly int[] values = new int[10];

                                public int this[int index]
                                {
                                    [|get|]
                                    {
                                        return values[index];
                                    }

                                    set
                                    {
                                        values[index] = value;
                                    }
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_InterfaceDefaultMethodWithBlockBody()
    {
        const string code = """
                            public interface ISample
                            {
                                string [|GetData|]()
                                {
                                    return "Sample Data";
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_PartialMethodImplementationWithBlockBody()
    {
        const string code = """
                            public partial class Sample
                            {
                                public partial string GetData();
                            }

                            public partial class Sample
                            {
                                public partial string [|GetData|]()
                                {
                                    return "Sample Data";
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_ExplicitInterfaceImplementation()
    {
        const string code = """
                            public interface ISample
                            {
                                string GetData();
                            }

                            public class Sample : ISample
                            {
                                string ISample.[|GetData|]()
                                {
                                    return "Sample Data";
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_RefReturn()
    {
        const string code = """
                            public class Sample
                            {
                                private int value;

                                public ref int [|GetValueRef|]()
                                {
                                    return ref value;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_BlockBodyWithComments()
    {
        const string code = """
                            public class Sample
                            {
                                public static string [|GetData|]()
                                {
                                    // The value is fixed
                                    return "Sample Data"; // for now
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    [SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
    public async Task ReportsDiagnostic_InvalidMaxLineLength_UsesDefault()
    {
        // A non-numeric value falls back to the default of 80; this line is 81 characters
        const string code = """
                            public class Sample
                            {
                                public static string GetData() {|#0:=>|} "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
                            }
                            """;

        await VerifyWithMaxLineLengthAsync(
            code,
            "abc",
            new DiagnosticResult("ATC210", DiagnosticSeverity.Warning)
                .WithLocation(0)
                .WithArguments("Expression body exceeds 80 characters, move '=>' to a new line"));
    }

    [Fact]
    [SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
    public async Task ReportsDiagnostic_MaxLineLengthBelowRange_ClampedTo40()
    {
        // A value below 40 is clamped to 40; this line is 41 characters
        const string code = """
                            public class Sample
                            {
                                public static int A() {|#0:=>|} 11111111111;
                            }
                            """;

        await VerifyWithMaxLineLengthAsync(
            code,
            "10",
            new DiagnosticResult("ATC210", DiagnosticSeverity.Warning)
                .WithLocation(0)
                .WithArguments("Expression body exceeds 40 characters, move '=>' to a new line"));
    }

    [Fact]
    [SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
    public async Task ReportsDiagnostic_MaxLineLengthAboveRange_ClampedTo500()
    {
        // A value above 500 is clamped to 500; this line is 501 characters
        var code = "public class Sample\n{\n    public static string GetData() {|#0:=>|} \"" + new string('a', 460) + "\";\n}";

        await VerifyWithMaxLineLengthAsync(
            code,
            "1000",
            new DiagnosticResult("ATC210", DiagnosticSeverity.Warning)
                .WithLocation(0)
                .WithArguments("Expression body exceeds 500 characters, move '=>' to a new line"));
    }
}