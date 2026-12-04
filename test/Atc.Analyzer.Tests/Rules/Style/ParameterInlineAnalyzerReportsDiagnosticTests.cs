namespace Atc.Analyzer.Tests.Rules.Style;

#pragma warning disable SA1135 // Using directives must be qualified
using AnalyzerVerifier = CSharpAnalyzerVerifier<ParameterInlineAnalyzer>;
#pragma warning restore SA1135 // Using directives must be qualified

[SuppressMessage("", "AsyncFixer01:The method does not need to use async/await", Justification = "OK - Test code")]
[SuppressMessage("", "SA1135::The method does not need to use async/await", Justification = "OK - Test code")]
[SuppressMessage("Naming", "MA0048:File name must match type name", Justification = "OK - Partial class")]
public sealed partial class ParameterInlineAnalyzerTests
{
    [Fact]
    public async Task ReportsDiagnostic_MethodWithSingleShortParameterOnNewLine()
    {
        const string code = """
                            public class Sample
                            {
                                public void ShortMethod[|(
                                    int parameter1)|]
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodWithSingleParameterOnSameLine_LongDeclaration()
    {
        // Line exceeds 80 characters, parameter should be broken
        const string code = """
                            public class Sample
                            {
                                public void MyLooooooooooooooooooooooooooooooooooooooooooonMethod[|(int parameter1)|]
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_ConstructorWithSingleShortParameterOnNewLine()
    {
        const string code = """
                            public class MyClass
                            {
                                public MyClass[|(
                                    string name)|]
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_StaticMethodWithSingleShortParameterOnNewLine()
    {
        const string code = """
                            public class Sample
                            {
                                public static void MyMethod[|(
                                    int parameter1)|]
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_AsyncMethodWithSingleShortParameterOnNewLine()
    {
        const string code = """
                            using System.Threading.Tasks;

                            public class Sample
                            {
                                public async Task MyMethodAsync[|(
                                    int parameter1)|]
                                {
                                    await Task.CompletedTask;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_PrivateMethodWithSingleShortParameterOnNewLine()
    {
        const string code = """
                            public class Sample
                            {
                                private void MyMethod[|(
                                    int parameter1)|]
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodWithGenericTypeAndSingleShortParameterOnNewLine()
    {
        const string code = """
                            public class Sample
                            {
                                public void MyMethod<T>[|(
                                    T parameter1)|]
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodWithSingleParameterWithDefaultValue_Short_OnNewLine()
    {
        const string code = """
                            public class Sample
                            {
                                public void MyMethod[|(
                                    int x = 0)|]
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodWithSingleRefParameter_Short_OnNewLine()
    {
        const string code = """
                            public class Sample
                            {
                                public void MyMethod[|(
                                    ref int x)|]
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodWithSingleNullableParameter_Short_OnNewLine()
    {
        const string code = """
                            public class Sample
                            {
                                public void MyMethod[|(
                                    int? x)|]
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_VirtualMethodWithSingleShortParameterOnNewLine()
    {
        const string code = """
                            public class Sample
                            {
                                public virtual void MyMethod[|(
                                    int parameter1)|]
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_OverrideMethodWithSingleShortParameterOnNewLine()
    {
        const string code = """
                            public class Base
                            {
                                public virtual void MyMethod(int parameter1)
                                {
                                }
                            }

                            public class Derived : Base
                            {
                                public override void MyMethod[|(
                                    int parameter1)|]
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_AbstractMethodWithSingleShortParameterOnNewLine()
    {
        const string code = """
                            public abstract class Sample
                            {
                                public abstract void MyMethod[|(
                                    int parameter1)|];
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_LocalFunctionWithSingleShortParameterOnNewLine()
    {
        const string code = """
                            public class Sample
                            {
                                public void OuterMethod()
                                {
                                    void LocalFunction[|(
                                        int param1)|]
                                    {
                                    }

                                    LocalFunction(1);
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_DelegateWithSingleShortParameterOnNewLine()
    {
        const string code = """
                            using System;

                            public class Sample
                            {
                                public delegate void MyHandler[|(
                                    int value)|];
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodWithSingleComplexTypeParameter_Short_OnNewLine()
    {
        const string code = """
                            using System.Collections.Generic;

                            public class Sample
                            {
                                public void MyMethod[|(
                                    List<int> param1)|]
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodWithSingleTupleParameter_Short_OnNewLine()
    {
        const string code = """
                            public class Sample
                            {
                                public void MyMethod[|(
                                    (int x, int y) tuple)|]
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodWithSingleArrayParameter_Short_OnNewLine()
    {
        const string code = """
                            public class Sample
                            {
                                public void MyMethod[|(
                                    string[] items)|]
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    [SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
    public async Task ReportsDiagnostic_MethodWithSingleParameterOnSameLine_WithLowerCustomMaxLineLength()
    {
        // This line is ~55 characters, within default 80 but exceeds configured 50
        const string code = """
                            public class Sample
                            {
                                public void MyMethodWithLongName[|(int parameter1)|]
                                {
                                }
                            }
                            """;

        var test = new CSharpAnalyzerTest<ParameterInlineAnalyzer, DefaultVerifier>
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
            dotnet_diagnostic.ATC201.max_line_length = 50
            """));

        await test.RunAsync();
    }

    [Fact]
    [SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
    public async Task ReportsDiagnostic_MethodWithSingleParameterOnNewLine_WithHigherCustomMaxLineLength()
    {
        // Parameter is on new line, but would be ~40 chars inline which is within configured 120
        const string code = """
                            public class Sample
                            {
                                public void ShortMethod[|(
                                    int x)|]
                                {
                                }
                            }
                            """;

        var test = new CSharpAnalyzerTest<ParameterInlineAnalyzer, DefaultVerifier>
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
            dotnet_diagnostic.ATC201.max_line_length = 120
            """));

        await test.RunAsync();
    }

    [Fact]
    public async Task ReportsDiagnostic_InterfaceMethodWithSingleParameterOnSameLine_DeclarationEndsWithSemicolonOverLimit()
    {
        // Up to ")" the line is exactly 80 characters; the trailing ";" makes it 81
        const string code = """
                            public interface IExample
                            {
                                Task<XBusVersion?> GetVersion[|(CancellationToken cancellationToken = default)|];
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_AbstractMethodWithSingleParameterOnSameLine_DeclarationEndsWithSemicolonOverLimit()
    {
        const string code = """
                            public abstract class Sample
                            {
                                public abstract Task HandleVersionAsync[|(CancellationToken cancellationToken)|];
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_DelegateWithSingleParameterOnSameLine_DeclarationEndsWithSemicolonOverLimit()
    {
        const string code = """
                            public delegate void VersionChangedHandler[|(FirmwareVersionEventArgs versionArgs)|];
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodWithSingleParameterOnNewLine_ExpressionBodyFitsWhenInline()
    {
        const string code = """
                            public class Sample
                            {
                                public int Double[|(
                                    int value)|] => value * 2;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodWithSingleParameterOnSameLine_OneOverMaxLineLength()
    {
        // The declaration line is 81 characters
        const string code = """
                            public class Sample
                            {
                                public void MyLooooooooooooooooooooooooooooooooooooooonMethod[|(int parameter1)|]
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodWithSingleParameterOnNewLine_ExactlyAtMaxLineLengthWhenJoined()
    {
        // Joined onto one line the declaration would be exactly 80 characters
        const string code = """
                            public class Sample
                            {
                                public void MyLoooooooooooooooooooooooooooooooooooooonMethod[|(
                                    int parameter1)|]
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_ExtensionMethodWithSingleShortParameterOnNewLine()
    {
        const string code = """
                            public static class StringExtensions
                            {
                                public static bool IsBlank[|(
                                    this string value)|] => value.Length == 0;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_InterfaceMethodWithSingleShortParameterOnNewLine()
    {
        const string code = """
                            public interface IProcessor
                            {
                                void Process[|(
                                    int value)|];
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
                                partial void OnChanged[|(
                                    int value)|];

                                partial void OnChanged[|(
                                    int value)|]
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_GenericMethodWithConstraintOnNextLine_ShortParameterOnNewLine()
    {
        // The constraint is on its own line, so it does not count towards the joined line
        const string code = """
                            public class Sample
                            {
                                public void Process<T>[|(
                                    T value)|]
                                    where T : class
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_GenericMethodWithConstraintOnSameLine_LongDeclaration()
    {
        // The constraint after the closing paren makes the line 82 characters
        const string code = """
                            public class Sample
                            {
                                public void MyLooooooooooooooooooooonMethod<T>[|(T value)|] where T : class, new()
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_ParameterModifiers_Short_OnNewLine()
    {
        const string code = """
                            using System;

                            public ref struct Sample
                            {
                                public void WithParams[|(
                                    params int[] values)|]
                                {
                                }

                                public void WithIn[|(
                                    in int value)|]
                                {
                                }

                                public void WithOut[|(
                                    out int value)|]
                                {
                                    value = 0;
                                }

                                public void WithScoped[|(
                                    scoped ReadOnlySpan<int> values)|]
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_ParameterWithAttribute_Short_OnNewLine()
    {
        const string code = """
                            using System.Diagnostics.CodeAnalysis;

                            public class Sample
                            {
                                public void Process[|(
                                    [NotNull] object? value)|]
                                {
                                    value = new object();
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodWithSingleParameterOnNewLine_BlockCommentFitsWhenJoined()
    {
        // Joined onto one line, including the block comment, the declaration is 61 characters
        const string code = """
                            public class Sample
                            {
                                public void Process[|(
                                    /* the value to process */ int value)|]
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_TopLevelLocalFunction_LongDeclaration()
    {
        const string code = """
                            int MyLoooooooooooooooooooooooooooooooooooooooooooooooooooooooooonFunction[|(int parameter1)|] => parameter1;

                            System.Console.WriteLine(MyLoooooooooooooooooooooooooooooooooooooooooooooooooooooooooonFunction(1));
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_DelegateInFileScopedNamespace_Short_OnNewLine()
    {
        const string code = """
                            namespace MyCompany.Events;

                            public delegate void Handler[|(
                                object sender)|];
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_OperatorWithSingleShortParameterOnNewLine()
    {
        const string code = """
                            public readonly struct Money
                            {
                                public static Money operator -[|(
                                    Money value)|] => value;

                                public static Money operator ++[|(
                                    Money value)|]
                                {
                                    return value;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_ConversionOperatorWithSingleShortParameterOnNewLine()
    {
        const string code = """
                            public readonly struct Money
                            {
                                public static implicit operator decimal[|(
                                    Money value)|] => 0m;

                                public static explicit operator Money[|(
                                    decimal amount)|] => default;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_OperatorWithSingleParameterOnSameLine_LongDeclaration()
    {
        const string code = """
                            public readonly struct MonetaryAmountWithCurrency
                            {
                                public static MonetaryAmountWithCurrency operator -[|(MonetaryAmountWithCurrency value)|] => value;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_ConversionOperatorWithSingleParameterOnSameLine_LongDeclaration()
    {
        const string code = """
                            public readonly struct MonetaryAmountWithCurrency
                            {
                                public static implicit operator decimal[|(MonetaryAmountWithCurrency monetaryAmountWithCurrency)|] => 0m;

                                public static explicit operator MonetaryAmountWithCurrency[|(decimal amountInDefaultCurrency)|] => default;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    [SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
    public async Task ReportsDiagnostic_InvalidMaxLineLength_FallsBackToDefault()
    {
        // A non-numeric value falls back to 80, and the declaration line is 81 characters
        const string code = """
                            public class Sample
                            {
                                public void MyLooooooooooooooooooooooooooooooooooooooonMethod[|(int parameter1)|]
                                {
                                }
                            }
                            """;

        var test = new CSharpAnalyzerTest<ParameterInlineAnalyzer, DefaultVerifier>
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
            dotnet_diagnostic.ATC201.max_line_length = abc
            """));

        await test.RunAsync();
    }

    [Fact]
    [SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
    public async Task ReportsDiagnostic_MaxLineLengthBelowRange_IsClampedTo40()
    {
        // The configured 10 is clamped to 40, and the declaration line is 47 characters
        const string code = """
                            public class Sample
                            {
                                public void ProcessTheValues(int parameter)
                                {
                                }
                            }
                            """;

        var test = new CSharpAnalyzerTest<ParameterInlineAnalyzer, DefaultVerifier>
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
            dotnet_diagnostic.ATC201.max_line_length = 10
            """));

        test.ExpectedDiagnostics.Add(
            new DiagnosticResult("ATC201", DiagnosticSeverity.Warning)
                .WithSpan(3, 33, 3, 48)
                .WithMessage("Single parameter should be on a new line when the method declaration exceeds 40 characters"));

        await test.RunAsync();
    }

    [Fact]
    [SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
    public async Task ReportsDiagnostic_MaxLineLengthAboveRange_IsClampedTo500()
    {
        // The configured 100000 is clamped to 500, and the declaration line is 523 characters
        var code =
            "public class Sample\n" +
            "{\n" +
            "    public void M" + new string('o', 490) + "(int parameter1)\n" +
            "    {\n" +
            "    }\n" +
            "}\n";

        var test = new CSharpAnalyzerTest<ParameterInlineAnalyzer, DefaultVerifier>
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
            dotnet_diagnostic.ATC201.max_line_length = 100000
            """));

        test.ExpectedDiagnostics.Add(
            new DiagnosticResult("ATC201", DiagnosticSeverity.Warning)
                .WithSpan(3, 508, 3, 524)
                .WithMessage("Single parameter should be on a new line when the method declaration exceeds 500 characters"));

        await test.RunAsync();
    }

    [Fact]
    public async Task ReportsDiagnostic_ParameterOnNewLineFitsWithoutLongExpressionBody()
    {
        // Joined, the declaration fits in 80 characters; the expression body after it is not measured
        const string code = """
                            public readonly struct ByteSize
                            {
                                public ByteSize(long bytes) => Bytes = bytes;

                                public long Bytes { get; }

                                public static implicit operator ByteSize[|(
                                    double value)|] => new(checked((long)value));
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_LongDeclarationBeforeExpressionBody()
    {
        // The declaration itself is longer than 80 characters, with or without the expression body
        const string code = """
                            public static class Converter
                            {
                                public static string ConvertTheIncomingValueToSomethingElse[|(string incomingValue)|] => incomingValue;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }
}