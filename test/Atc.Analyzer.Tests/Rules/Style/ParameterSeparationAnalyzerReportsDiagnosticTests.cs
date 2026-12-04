namespace Atc.Analyzer.Tests.Rules.Style;

#pragma warning disable SA1135 // Using directives must be qualified
using AnalyzerVerifier = CSharpAnalyzerVerifier<ParameterSeparationAnalyzer>;
#pragma warning restore SA1135 // Using directives must be qualified

[SuppressMessage("", "AsyncFixer01:The method does not need to use async/await", Justification = "OK - Test code")]
[SuppressMessage("", "SA1135::The method does not need to use async/await", Justification = "OK - Test code")]
[SuppressMessage("Naming", "MA0048:File name must match type name", Justification = "OK - Partial class")]
public sealed partial class ParameterSeparationAnalyzerTests
{
    [Fact]
    public async Task ReportsDiagnostic_MethodWithTwoParametersOnOneLine()
    {
        const string code = """
                            public class Sample
                            {
                                public void MyMethod[|(int parameter1, int parameter2)|]
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodWithThreeParametersOnOneLine()
    {
        const string code = """
                            public class Sample
                            {
                                public void MyMethod[|(int parameter1, int parameter2, int parameter3)|]
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_ConstructorWithMultipleParametersOnOneLine()
    {
        const string code = """
                            public class MyClass
                            {
                                public MyClass[|(string name, int age, bool isActive)|]
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_PrivateMethodWithMultipleParametersOnOneLine()
    {
        const string code = """
                            public class Sample
                            {
                                private void MyMethod[|(int parameter1, string parameter2)|]
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    [SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
    public async Task ReportsDiagnostic_MethodWithThreeParametersOnOneLine_WithCustomMinParamCount()
    {
        // This method has 3 parameters on one line, and we set min_parameter_count = 3
        // so it SHOULD trigger a diagnostic
        const string code = """
                            public class Sample
                            {
                                public void MyMethod[|(int parameter1, int parameter2, int parameter3)|]
                                {
                                }
                            }
                            """;

        var test = new CSharpAnalyzerTest<ParameterSeparationAnalyzer, DefaultVerifier>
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
            dotnet_diagnostic.ATC202.min_parameter_count = 3
            """));

        await test.RunAsync();
    }

    [Fact]
    public async Task ReportsDiagnostic_ParameterStartsOnLineWherePreviousMultiLineParameterEnds()
    {
        // The first parameter starts on its own line but ends on the line where the second one starts
        const string code = """
                            using System.Diagnostics.CodeAnalysis;

                            public class Sample
                            {
                                public void Process[|(
                                    [NotNull]
                                    object? value, int count)|]
                                {
                                    value = new object();
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_LastTwoParametersOnSameLine()
    {
        const string code = """
                            public class Sample
                            {
                                public void Process[|(
                                    int id,
                                    string name, bool flag)|]
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_DelegateWithMultipleParametersOnOneLine()
    {
        const string code = """
                            public delegate void Handler[|(object sender, int value)|];
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_LocalFunctionWithMultipleParametersOnOneLine()
    {
        const string code = """
                            public class Sample
                            {
                                public int Process()
                                {
                                    return Add(1, 2);

                                    static int Add[|(int a, int b)|] => a + b;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_TopLevelLocalFunctionWithMultipleParametersOnOneLine()
    {
        const string code = """
                            System.Console.WriteLine(Add(1, 2));

                            int Add[|(int a, int b)|] => a + b;
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_ExtensionMethodWithMultipleParametersOnOneLine()
    {
        const string code = """
                            public static class StringExtensions
                            {
                                public static string Repeat[|(this string value, int count)|] => value;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_InterfaceMethodAndExplicitImplementation()
    {
        const string code = """
                            public interface IProcessor
                            {
                                void Process[|(int id, string name)|];
                            }

                            public class Processor : IProcessor
                            {
                                void IProcessor.Process[|(int id, string name)|]
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_PartialMethodDefinitionAndImplementation()
    {
        const string code = """
                            public partial class Sample
                            {
                                partial void OnChanged[|(int oldValue, int newValue)|];

                                partial void OnChanged[|(int oldValue, int newValue)|]
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_ExternMethodWithMultipleParametersOnOneLine()
    {
        const string code = """
                            using System.Runtime.InteropServices;

                            public static class NativeMethods
                            {
                                [DllImport("user32.dll")]
                                public static extern int MessageBeep[|(uint type, int flags)|];
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_GenericMethodWithConstraints()
    {
        const string code = """
                            public class Sample
                            {
                                public void Process<TKey, TValue>[|(TKey key, TValue value)|]
                                    where TKey : notnull
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_FirstParameterOnOpenParenLine()
    {
        const string code = """
                            public class Sample
                            {
                                public void M[|(int a,
                                    int b)|]
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_FirstParameterOnOpenParenLine_AlignedUnderParen()
    {
        const string code = """
                            public class Sample
                            {
                                public void Process[|(int id,
                                                    string name,
                                                    bool flag)|]
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_FirstParameterOnOpenParenLine_ConstructorLocalFunctionAndDelegate()
    {
        const string code = """
                            public delegate void Handler[|(object sender,
                                int value)|];

                            public class Sample
                            {
                                public Sample[|(string name,
                                    int age)|]
                                {
                                }

                                public int Process()
                                {
                                    return Add(1, 2);

                                    static int Add[|(int a,
                                        int b)|] => a + b;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_FirstParameterWithAttributeOnOpenParenLine()
    {
        // The first parameter starts on the line of the opening parenthesis with its attribute
        const string code = """
                            using System.Diagnostics.CodeAnalysis;

                            public class Sample
                            {
                                public void Process[|([NotNull]
                                    object? value,
                                    int count)|]
                                {
                                    value = new object();
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_FirstParameterOnOpenParenLine_WithPreprocessorDirectives()
    {
        // The first parameter is on the line of the opening parenthesis whatever symbols are defined
        const string code = """
                            public class Sample
                            {
                                public void Process[|(int id,
                            #if DEBUG
                                    string trace,
                            #endif
                                    bool flag)|]
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_OperatorWithParametersOnOneLine()
    {
        const string code = """
                            public readonly struct Money
                            {
                                public static Money operator +[|(Money left, Money right)|] => left;

                                public static bool operator ==[|(Money left, Money right)|] => true;

                                public static bool operator !=[|(Money left, Money right)|] => false;

                                public static Money operator checked -[|(Money left, Money right)|] => left;

                                public static Money operator -[|(Money left, Money right)|] => left;
                            }

                            public interface IAddable<TSelf>
                                where TSelf : IAddable<TSelf>
                            {
                                static abstract TSelf operator +[|(TSelf left, TSelf right)|];
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_OperatorWithFirstParameterOnOpenParenLine()
    {
        const string code = """
                            public readonly struct Money
                            {
                                public static Money operator +[|(Money left,
                                    Money right)|]
                                {
                                    return left;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_ConversionOperatorWithParametersOnOneLine()
    {
        // Deliberately invalid C#: a conversion operator takes exactly one parameter.
        // The parameter list is still analyzed like any other declaration.
        const string code = """
                            public readonly struct Money
                            {
                                public static implicit operator decimal[|(Money value, int scale)|] => 0m;

                                public static explicit operator Money[|(decimal amount,
                                    string currency)|] => default;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    [SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
    public async Task ReportsDiagnostic_InvalidMinParameterCount_FallsBackToDefault()
    {
        // A non-numeric value falls back to 2
        const string code = """
                            public class Sample
                            {
                                public void MyMethod[|(int parameter1, int parameter2)|]
                                {
                                }
                            }
                            """;

        var test = new CSharpAnalyzerTest<ParameterSeparationAnalyzer, DefaultVerifier>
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
            dotnet_diagnostic.ATC202.min_parameter_count = abc
            """));

        await test.RunAsync();
    }

    [Fact]
    [SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
    public async Task ReportsDiagnostic_MinParameterCountBelowRange_IsClampedTo2()
    {
        // The configured 1 is clamped to 2, so the single-parameter method is not reported
        const string code = """
                            public class Sample
                            {
                                public void Single(int parameter1)
                                {
                                }

                                public void Double[|(int parameter1, int parameter2)|]
                                {
                                }
                            }
                            """;

        var test = new CSharpAnalyzerTest<ParameterSeparationAnalyzer, DefaultVerifier>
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
            dotnet_diagnostic.ATC202.min_parameter_count = 1
            """));

        await test.RunAsync();
    }

    [Fact]
    [SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
    public async Task ReportsDiagnostic_MinParameterCountAboveRange_IsClampedTo10()
    {
        // The configured 50 is clamped to 10, so 10 parameters on one line are reported
        const string code = """
                            public class Sample
                            {
                                public void MyMethod[|(int a, int b, int c, int d, int e, int f, int g, int h, int i, int j)|]
                                {
                                }
                            }
                            """;

        var test = new CSharpAnalyzerTest<ParameterSeparationAnalyzer, DefaultVerifier>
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
            dotnet_diagnostic.ATC202.min_parameter_count = 50
            """));

        await test.RunAsync();
    }
}