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
    public async Task NoDiagnostic_MethodWithNoParameters()
    {
        const string code = """
                            public class Sample
                            {
                                public void MyMethod()
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_MethodWithSingleShortParameterOnSameLine()
    {
        const string code = """
                            public class Sample
                            {
                                public void MyMethod(int parameter1)
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_MethodWithSingleParameterOnNewLine_LongDeclaration()
    {
        const string code = """
                            public class Sample
                            {
                                public void MyLoooooooooooooooooooooooooooooooooooooooooooooooonMethod(
                                    int parameter1)
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_MethodWithMultipleParameters()
    {
        // ATC201 handles multiple parameters, not ATC202
        const string code = """
                            public class Sample
                            {
                                public void MyMethod(
                                    int parameter1,
                                    int parameter2)
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_ConstructorWithSingleShortParameterOnSameLine()
    {
        const string code = """
                            public class MyClass
                            {
                                public MyClass(string name)
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_ConstructorWithSingleParameterOnNewLine_LongDeclaration()
    {
        const string code = """
                            public class MyLooooooooooooooooooooooooooooooooooooooooooooooooooongClassName
                            {
                                public MyLooooooooooooooooooooooooooooooooooooooooooooooooooongClassName(
                                    string name)
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_MethodWithSingleLongTypeParameter_OnNewLine()
    {
        const string code = """
                            using System.Collections.Generic;

                            public class Sample
                            {
                                public void MyMethodWithLongName(
                                    Dictionary<string, List<int>> parameterWithLongNameThatExceeds80Chars)
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_GeneratedCodeClass_WithViolations()
    {
        const string code = """
                            using System.CodeDom.Compiler;

                            [GeneratedCode("MyGen", "1.0.1")]
                            public class GeneratedSample
                            {
                                public void ShortMethod(
                                    int x)
                                {
                                }

                                public void MethodWithSingleParameter(
                                    string name)
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_GeneratedCodeClass_SingleParameterOnNewLine()
    {
        const string code = """
                            using System.CodeDom.Compiler;

                            [GeneratedCode("ApiGenerator", "2.0")]
                            public class GeneratedApiClient
                            {
                                public void Execute(
                                    int id)
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_GeneratedCodeClass_WithNullableParameter()
    {
        const string code = """
                            using System.CodeDom.Compiler;

                            [GeneratedCode("T4", "1.0")]
                            public class GeneratedModel
                            {
                                public void SetValue(
                                    int? value)
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_AutoGeneratedHeader_WithViolations()
    {
        const string code = """
                            //------------------------------------------------------------------------------
                            // This code was auto-generated by ApiGenerator 2.0.
                            //
                            // Changes to this file may cause incorrect behavior and will be lost if
                            // the code is regenerated.
                            //------------------------------------------------------------------------------
                            namespace MyNamespace;

                            public class GeneratedClass
                            {
                                public void ShortMethod(
                                    int x)
                                {
                                }

                                public void MethodWithSingleParameter(
                                    string name)
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_AutoGeneratedHeader_CaseInsensitive()
    {
        const string code = """
                            // This file is AUTO-GENERATED by code generator
                            namespace MyNamespace;

                            public class GeneratedClass
                            {
                                public void Method(
                                    int parameter)
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_AutoGeneratedHeader_WithMultiLineComment()
    {
        const string code = """
                            /*
                             * This code was auto-generated
                             * Do not modify manually
                             */
                            namespace MyNamespace;

                            public class GeneratedClass
                            {
                                public void Execute(
                                    int id)
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_AttributeConstructorWithSingleShortParameterOnSameLine()
    {
        const string code = """
                            using System;
                            using System.Diagnostics.CodeAnalysis;

                            public sealed class EnumGuidAttribute : Attribute
                            {
                                [SuppressMessage("Design", "CA1019:Define accessors for attribute arguments", Justification = "OK.")]
                                public EnumGuidAttribute(string value)
                                {
                                    GlobalIdentifier = new Guid(value);
                                }

                                public Guid GlobalIdentifier { get; }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    [SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
    public async Task NoDiagnostic_MethodWithSingleParameterOnSameLine_WithCustomMaxLineLength()
    {
        // This line is ~85 characters, which exceeds default 80 but is within configured 120
        const string code = """
                            public class Sample
                            {
                                public void MyLooooooooooooooooooooooooooooooooooooooooooonMethod(int parameter1)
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
    [SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
    public async Task NoDiagnostic_MethodWithSingleParameterOnNewLine_WithCustomMaxLineLength()
    {
        // Parameter is on new line, but would be ~55 chars inline which exceeds the configured 50
        const string code = """
                            public class Sample
                            {
                                public void MyMethodWithSomewhatLongName(
                                    int parameter1)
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
    public async Task NoDiagnostic_InterfaceMethodWithSingleParameterOnNewLine_DeclarationEndsWithSemicolonAtLimit()
    {
        // Up to ")" the line is exactly 80 characters; the trailing ";" makes it 81
        const string code = """
                            public interface IExample
                            {
                                Task<XBusVersion?> GetVersion(
                                    CancellationToken cancellationToken = default);
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_AbstractMethodWithSingleParameterOnNewLine_DeclarationEndsWithSemicolonAtLimit()
    {
        const string code = """
                            public abstract class Sample
                            {
                                public abstract Task HandleVersionAsync(
                                    CancellationToken cancellationToken);
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_DelegateWithSingleParameterOnNewLine_DeclarationEndsWithSemicolonAtLimit()
    {
        const string code = """
                            public delegate void VersionChangedHandler(
                                FirmwareVersionEventArgs versionArgs);
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_MethodWithSingleParameterOnSameLine_ExactlyAtMaxLineLength()
    {
        // The declaration line is exactly 80 characters
        const string code = """
                            public class Sample
                            {
                                public void MyLoooooooooooooooooooooooooooooooooooooonMethod(int parameter1)
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_MethodWithSingleParameterOnNewLine_OneOverMaxLineLengthWhenJoined()
    {
        // Joined onto one line the declaration would be 81 characters
        const string code = """
                            public class Sample
                            {
                                public void MyLooooooooooooooooooooooooooooooooooooooonMethod(
                                    int parameter1)
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_MethodWithSingleParameterOnSameLine_TrailingWhitespaceIsNotCounted()
    {
        // The declaration is exactly 80 characters followed by trailing spaces.
        // Built with concatenation so editors cannot strip the trailing whitespace.
        const string code =
            "public class Sample\n" +
            "{\n" +
            "    public void MyLoooooooooooooooooooooooooooooooooooooonMethod(int parameter1)   \n" +
            "    {\n" +
            "    }\n" +
            "}\n";

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_SingleParameterWithPreprocessorDirectives()
    {
        // Directives must stay on their own lines, so the parameter cannot be placed inline
        const string code = """
                            using System;

                            public class Sample
                            {
                                public void Parse(
                            #if NET8_0_OR_GREATER
                                    ReadOnlySpan<char> value)
                            #else
                                    string value)
                            #endif
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_MethodWithSingleParameterOnNewLine_BlockCommentMakesJoinedLineTooLong()
    {
        // The block comment is kept when the parameter is moved inline, so it is part of the
        // measured length: joined onto one line the declaration would be 91 characters
        const string code = """
                            public class Sample
                            {
                                public void ProcessTheValue(
                                    /* the parameter used for the computation */ int parameter)
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_LambdaWithSingleParameterOnNewLine()
    {
        const string code = """
                            using System;

                            public class Sample
                            {
                                public void MyMethod()
                                {
                                    Func<int, int> square = (
                                        int value) => value * value;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_MethodInvocationWithSingleArgumentOnNewLine()
    {
        const string code = """
                            public class Sample
                            {
                                public void MyMethod()
                                {
                                    Process(
                                        42);
                                }

                                private static void Process(int value)
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_OperatorsWithSingleShortParameterOnSameLine()
    {
        const string code = """
                            public readonly struct Money
                            {
                                public static Money operator -(Money value) => value;

                                public static Money operator +(
                                    Money left,
                                    Money right) => left;

                                public static implicit operator decimal(Money value) => 0m;

                                public static explicit operator Money(decimal amount) => default;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_OperatorsWithSingleParameterOnNewLine_LongDeclaration()
    {
        const string code = """
                            public readonly struct MonetaryAmountWithCurrency
                            {
                                public static MonetaryAmountWithCurrency operator -(
                                    MonetaryAmountWithCurrency value) => value;

                                public static implicit operator decimal(
                                    MonetaryAmountWithCurrency monetaryAmountWithCurrency) => 0m;

                                public static explicit operator MonetaryAmountWithCurrency(
                                    decimal amountInDefaultCurrency) => default;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_PrimaryConstructorsWithSingleParameterOnNewLine()
    {
        // Primary constructors are not supported by ATC201
        const string code = """
                            public class Customer(
                                string name);

                            public record Person(
                                string Name);

                            public struct Point(
                                int x);

                            public record struct Money(
                                decimal Amount);
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    [SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
    public async Task NoDiagnostic_InvalidMaxLineLength_FallsBackToDefault()
    {
        // A non-numeric value falls back to 80, and the declaration line is exactly 80 characters
        const string code = """
                            public class Sample
                            {
                                public void MyLoooooooooooooooooooooooooooooooooooooonMethod(int parameter1)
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
    public async Task NoDiagnostic_MaxLineLengthBelowRange_IsClampedTo40()
    {
        // The configured 10 is clamped to 40: the 34-character line is allowed,
        // and joined onto one line the second declaration would be 46 characters
        const string code = """
                            public class Sample
                            {
                                public void Process(int value)
                                {
                                }

                                public void ProcessTheValue(
                                    int parameter)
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

        await test.RunAsync();
    }

    [Fact]
    public async Task NoDiagnostic_LineCommentBeforeParameterPreventsInline()
    {
        // The single-line comment cannot be placed inline, so the parameter is allowed on its own line
        const string code = """
                            public class Sample
                            {
                                public void Process(
                                    // the identifier
                                    int id)
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_LineCommentAfterOpenParenPreventsInline()
    {
        // The single-line comment cannot be placed inline, so the parameter is allowed on its own line
        const string code = """
                            public class Sample
                            {
                                public void Process( // the identifier
                                    int id)
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_LineCommentAfterParameterPreventsInline()
    {
        // The single-line comment cannot be placed inline, so the parameter is allowed on its own line
        const string code = """
                            public class Sample
                            {
                                public void M(
                                    int a // the id
                                )
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_LongExpressionBodyIsNotMeasured()
    {
        // The declaration fits in 80 characters; only the expression body makes the line long (ATC210 handles that)
        const string code = """
                            public readonly struct ByteSize
                            {
                                public ByteSize(long bytes) => Bytes = bytes;

                                public long Bytes { get; }

                                public static implicit operator ByteSize(double value) => new(checked((long)value));

                                public static ByteSize FromKilobytes(double kilobytes) => new(checked((long)(kilobytes * 1024)));
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }
}