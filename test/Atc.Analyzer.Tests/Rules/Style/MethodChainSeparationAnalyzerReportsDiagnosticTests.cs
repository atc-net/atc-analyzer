namespace Atc.Analyzer.Tests.Rules.Style;

#pragma warning disable SA1135 // Using directives must be qualified
using AnalyzerVerifier = CSharpAnalyzerVerifier<MethodChainSeparationAnalyzer>;
#pragma warning restore SA1135 // Using directives must be qualified

[SuppressMessage("", "AsyncFixer01:The method does not need to use async/await", Justification = "OK - Test code")]
[SuppressMessage("", "SA1135::The method does not need to use async/await", Justification = "OK - Test code")]
[SuppressMessage("Naming", "MA0048:File name must match type name", Justification = "OK - Partial class")]
public sealed partial class MethodChainSeparationAnalyzerTests
{
    [Fact]
    public async Task ReportsDiagnostic_TwoMethodChainsOnOneLine()
    {
        const string code = """
                            public class Sample
                            {
                                public void TestMethod(string str)
                                {
                                    var result = [|str.Trim().ToLower()|];
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_ThreeMethodChainsOnOneLine()
    {
        const string code = """
                            public class Sample
                            {
                                public void TestMethod(string str)
                                {
                                    var result = [|str.Trim().Replace("xxx", "x").ToLower()|];
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MultipleMethodChainsOnOneLine()
    {
        const string code = """
                            public class Sample
                            {
                                public void TestMethod(string str)
                                {
                                    var result = [|str.Trim().Replace("xxx", "x").Replace("yyy", "y").Trim()|];
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_LinqMethodChainsOnOneLine()
    {
        const string code = """
                            using System.Linq;
                            using System.Collections.Generic;

                            public class Sample
                            {
                                public void TestMethod(List<int> numbers)
                                {
                                    var result = [|numbers.Where(x => x > 0).Select(x => x * 2).ToList()|];
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_StringBuilderChainsOnOneLine()
    {
        const string code = """
                            using System.Text;

                            public class Sample
                            {
                                public void TestMethod()
                                {
                                    var result = [|new StringBuilder().Append("hello").Append(" world").ToString()|];
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodChainInReturnStatement()
    {
        const string code = """
                            public class Sample
                            {
                                public string TestMethod(string str)
                                {
                                    return [|str.Trim().ToLower()|];
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodChainInMethodArgument()
    {
        const string code = """
                            using System;

                            public class Sample
                            {
                                public void TestMethod(string str)
                                {
                                    Console.WriteLine([|str.Trim().ToLower()|]);
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_NestedMethodChainOnOneLine()
    {
        const string code = """
                            using System;

                            public class Sample
                            {
                                public void TestMethod(string str)
                                {
                                    var result = [|str.Replace("a", "b").Replace("c", "d")|];
                                    Console.WriteLine([|result.Trim().ToUpper()|]);
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_FirstMethodOnSameLineWithBaseExpression_RestOnSeparateLines()
    {
        const string code = """
                            using System;

                            public class Sample
                            {
                                public void TestMethod(string text)
                                {
                                    var result = [|text.Trim()
                                        .Replace("World", "Universe", StringComparison.OrdinalIgnoreCase)
                                        .ToUpper()|];
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_FirstMethodOnSameLineWithBaseExpression_ThreeMethods()
    {
        const string code = """
                            public class Sample
                            {
                                public void TestMethod(string text)
                                {
                                    var result = [|text.Trim()
                                        .ToLower()
                                        .Replace("x", "y")|];
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_FluentAssertions_ShouldWithMultipleAssertions()
    {
        const string code = """
                            public class Sample
                            {
                                public void TestMethod()
                                {
                                    var actual = "test";
                                    [|actual.Should().Be("test").And.NotBeNull()|];
                                }
                            }

                            public static class Extensions
                            {
                                public static Assertions Should(this string value) => new Assertions();
                            }

                            public class Assertions
                            {
                                public Assertions Be(string expected) => this;
                                public Assertions And => this;
                                public Assertions NotBeNull() => this;
                                public Assertions NotBeNullOrWhiteSpace() => this;
                                public Assertions StartWith(string expected) => this;
                                public Assertions EndWith(string expected) => this;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_FluentAssertions_ShouldNotBeNullWithMultipleAssertionsOnOneLine()
    {
        const string code = """
                            using System.Collections.Generic;

                            public class Sample
                            {
                                public void TestMethod()
                                {
                                    var actual = new Dictionary<int, string>();
                                    [|actual.Should().NotBeNull().And.BeOfType<Dictionary<int, string>>()|];
                                }
                            }

                            public static class Extensions
                            {
                                public static Assertions<T> Should<T>(this T value) => new Assertions<T>();
                            }

                            public class Assertions<T>
                            {
                                public Assertions<T> NotBeNull() => this;
                                public Assertions<T> And => this;
                                public Assertions<T> BeOfType<TType>() => this;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_FluentAssertions_ShouldWithMultipleAndsOnOneLine()
    {
        const string code = """
                            public class Sample
                            {
                                public void TestMethod()
                                {
                                    var actual = "test";
                                    [|actual.Should().Be("test").And.StartWith("te")|];
                                }
                            }

                            public static class Extensions
                            {
                                public static Assertions Should(this string value) => new Assertions();
                            }

                            public class Assertions
                            {
                                public Assertions Be(string expected) => this;
                                public Assertions And => this;
                                public Assertions StartWith(string expected) => this;
                                public Assertions EndWith(string expected) => this;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_ThreeMethodChainsInIfStatementCondition()
    {
        const string code = """
                            using System.Linq;

                            public class Sample
                            {
                                public void TestMethod(string text)
                                {
                                    if ([|text.Trim().ToLower().Replace("a", "b")|] == "test")
                                    {
                                    }
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_TwoMethodChainsInVariableAssignment()
    {
        const string code = """
                            using System.Linq;

                            public class Sample
                            {
                                public void TestMethod(string text)
                                {
                                    var result = [|text.Trim().ToLower()|];
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    [SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
    public async Task ReportsDiagnostic_ThreeMethodChainsOnOneLine_WithCustomMinChainLength()
    {
        // This chain has 3 methods on one line, and we set min_chain_length = 3
        // so it SHOULD trigger a diagnostic
        const string code = """
                            public class Sample
                            {
                                public void TestMethod(string str)
                                {
                                    var result = [|str.Trim().Replace("x", "y").ToLower()|];
                                }
                            }
                            """;

        var test = new CSharpAnalyzerTest<MethodChainSeparationAnalyzer, DefaultVerifier>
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
            dotnet_diagnostic.ATC203.min_chain_length = 3
            """));

        await test.RunAsync();
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodCallWithArgumentFollowedByTwoChainedMethods()
    {
        // The method call with arguments is the base expression, so two methods are chained after it
        const string code = """
                            public class Sample
                            {
                                public string TestMethod(string value)
                                {
                                    return [|Format(value).Trim().ToLower()|];
                                }

                                private static string Format(string value) => value;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_BuilderCreatedWithArgumentFollowedByTwoChainedMethods()
    {
        const string code = """
                            public class Sample
                            {
                                public void TestMethod(string[] args)
                                {
                                    [|CreateBuilder(args).Build().Run()|];
                                }

                                private static Builder CreateBuilder(string[] args) => new Builder();
                            }

                            public class Builder
                            {
                                public Builder Build() => this;
                                public void Run() { }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_TwoMethodsOnSameLineInSplitChain()
    {
        const string code = """
                            public class Sample
                            {
                                public void TestMethod(string str)
                                {
                                    var result = [|str
                                        .Trim().ToLower()
                                        .Replace("a", "b")|];
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_LastMethodsOnSameLineInSplitChain()
    {
        const string code = """
                            using System.Text;

                            public class Sample
                            {
                                public string TestMethod()
                                {
                                    return [|new StringBuilder()
                                        .Append("a")
                                        .Append("b").Append("c")
                                        .ToString()|];
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_ParameterlessMethodOnSameLineAsFirstChainedMethod()
    {
        const string code = """
                            public class Sample
                            {
                                public string TestMethod()
                                {
                                    return [|GetValue().Trim()
                                        .ToLower()|];
                                }

                                private static string GetValue() => "  Test  ";
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_StaticPropertyFollowedByTwoMethods()
    {
        // DateTime.Now is a property (not a type), so the chain starts from a property
        const string code = """
                            using System;

                            public class Sample
                            {
                                public string TestMethod()
                                {
                                    return [|DateTime.Now.ToString().Trim()|];
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_StaticMethodOnPredefinedTypeFollowedByTwoMethods()
    {
        const string code = """
                            using System.Collections.Generic;

                            public class Sample
                            {
                                public string TestMethod(List<string> items)
                                {
                                    return [|string.Join(",", items).Trim().ToLower()|];
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodChainInExpressionBodiedMethod()
    {
        const string code = """
                            public class Sample
                            {
                                public string TestMethod(string str) => [|str.Trim().ToLower()|];
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodChainInFieldInitializer()
    {
        const string code = """
                            public class Sample
                            {
                                private readonly string value = [|"  Test  ".Trim().ToLower()|];
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodChainInLambdaInsideMethodChain()
    {
        // Both the outer chain and the chain inside the lambda are reported
        const string code = """
                            using System.Collections.Generic;
                            using System.Linq;

                            public class Sample
                            {
                                public List<string> TestMethod(List<string> items)
                                {
                                    return [|items.Where(x => [|x.Trim().ToLower()|] == "a").ToList()|];
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodChainInLambdaExpressionBody()
    {
        const string code = """
                            using System;

                            public class Sample
                            {
                                public Func<string> TestMethod(string str)
                                {
                                    return () => [|str.Trim().ToLower()|];
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_AwaitedMethodChainAsArgument()
    {
        // The diagnostic includes the await keyword
        const string code = """
                            using System;
                            using System.Threading.Tasks;

                            public class Sample
                            {
                                public async Task TestMethod(Task<string> task)
                                {
                                    Console.WriteLine([|await task.ContinueWith(t => t.Result).ConfigureAwait(false)|]);
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodChainWithNullForgivingBase()
    {
        const string code = """
                            public class Sample
                            {
                                public string TestMethod(string? str)
                                {
                                    return [|str!.Trim().ToLower()|];
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodChainStartingFromElementAccess()
    {
        const string code = """
                            public class Sample
                            {
                                public string TestMethod(string[] items)
                                {
                                    return [|items[0].Trim().ToLower()|];
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodChainStartingFromThisQualifiedProperty()
    {
        const string code = """
                            public class Sample
                            {
                                public string Name { get; set; } = string.Empty;

                                public string TestMethod()
                                {
                                    return [|this.Name.Trim().ToLower()|];
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_GenericMethodChain()
    {
        const string code = """
                            using System.Collections.Generic;
                            using System.Linq;

                            public class Sample
                            {
                                public List<string> TestMethod(List<object> items)
                                {
                                    return [|items.OfType<string>().Distinct().ToList()|];
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_TwoMethodChainsInWhileCondition()
    {
        // The exception for 2 chained methods only applies to if-statement conditions
        const string code = """
                            public class Sample
                            {
                                public void TestMethod(string text)
                                {
                                    while ([|text.Trim().ToLower()|] == "test")
                                    {
                                        text = string.Empty;
                                    }
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MethodChainWithCommentBetweenMethods()
    {
        const string code = """
                            public class Sample
                            {
                                public string TestMethod(string str)
                                {
                                    return [|str.Trim() /* trimmed */ .ToLower()|];
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_FluentAssertions_ShouldOnSameLineAsBaseWithAndOnNextLine()
    {
        const string code = """
                            public class Sample
                            {
                                public void TestMethod()
                                {
                                    var actual = "test";
                                    [|actual.Should().Be("test")
                                        .And.NotBeNull()|];
                                }
                            }

                            public static class Extensions
                            {
                                public static Assertions Should(this string value) => new Assertions();
                            }

                            public class Assertions
                            {
                                public Assertions Be(string expected) => this;
                                public Assertions And => this;
                                public Assertions NotBeNull() => this;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    [SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
    public async Task ReportsDiagnostic_ThreeMethodsWithTwoOnSameLine_WithCustomMinChainLength()
    {
        const string code = """
                            public class Sample
                            {
                                public void TestMethod(string str)
                                {
                                    var result = [|str
                                        .Trim().ToLower()
                                        .Replace("a", "b")|];
                                }
                            }
                            """;

        var test = new CSharpAnalyzerTest<MethodChainSeparationAnalyzer, DefaultVerifier>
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
            dotnet_diagnostic.ATC203.min_chain_length = 3
            """));

        await test.RunAsync();
    }

    [Fact]
    public async Task ReportsDiagnostic_ThisQualifiedMethodFollowedByTwoMethods()
    {
        const string code = """
                            public class Sample
                            {
                                public string TestMethod()
                                {
                                    return [|this.GetName().Trim().ToLower()|];
                                }

                                private string GetName() => "  Test  ";
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_ThisQualifiedMethodWithArgumentOnSameLineAsFirstChainedMethod()
    {
        const string code = """
                            public class Sample
                            {
                                public string TestMethod(string value)
                                {
                                    return [|this.Format(value).Trim()
                                        .ToLower()|];
                                }

                                private string Format(string value) => value;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_StaticMethodFollowedByTwoMethodsOnOneLine()
    {
        const string code = """
                            using System;
                            using System.Threading.Tasks;

                            public class Sample
                            {
                                public Task<int> TestMethod(Func<int> work)
                                {
                                    return [|Task.Run(work).ContinueWith(t => t.Result + 1).ContinueWith(t => t.Result * 2)|];
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_StaticMethodOnSameLineAsFirstChainedMethod()
    {
        const string code = """
                            using System;
                            using System.Threading.Tasks;

                            public class Sample
                            {
                                public Task<int> TestMethod(Func<int> work)
                                {
                                    return [|Task.Run(work).ContinueWith(t => t.Result + 1)
                                        .ContinueWith(t => t.Result * 2)|];
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }
}