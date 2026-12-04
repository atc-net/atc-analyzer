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
    public async Task NoDiagnostic_SingleMethodCall()
    {
        const string code = """
                            using System.Threading;
                            using System.Threading.Tasks;

                            public class Sample
                            {
                                public async Task TestMethod(CancellationToken cancellationToken)
                                {
                                    var result = await GetDataAsync(cancellationToken);
                                }

                                private Task<string> GetDataAsync(CancellationToken cancellationToken)
                                {
                                    return Task.FromResult("data");
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_TwoMethodChainsOnSeparateLines()
    {
        const string code = """
                            public class Sample
                            {
                                public void TestMethod(string str)
                                {
                                    var result = str
                                        .Trim()
                                        .ToLower();
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_ThreeMethodChainsOnSeparateLines()
    {
        const string code = """
                            public class Sample
                            {
                                public void TestMethod(string str)
                                {
                                    var result = str
                                        .Trim()
                                        .Replace("xxx", "x")
                                        .ToLower();
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_AwaitWithConfigureAwaitOnSeparateLines()
    {
        const string code = """
                            using System.Threading.Tasks;

                            public class Sample
                            {
                                public async Task TestMethod()
                                {
                                    var result = await GetDataAsync()
                                        .ConfigureAwait(false);
                                }

                                private Task<string> GetDataAsync()
                                {
                                    return Task.FromResult("data");
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_MultipleMethodChainsOnSeparateLines()
    {
        const string code = """
                            public class Sample
                            {
                                public void TestMethod(string str)
                                {
                                    var result = str
                                        .Trim()
                                        .Replace("xxx", "x")
                                        .Replace("yyy", "y")
                                        .Trim();
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_MethodCallWithOneChainedMethod()
    {
        const string code = """
                            using System.Threading.Tasks;

                            public class Sample
                            {
                                public async Task TestMethod()
                                {
                                    var result = await GetDataAsync().ConfigureAwait(false);
                                }

                                private Task<string> GetDataAsync()
                                {
                                    return Task.FromResult("data");
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_LinqMethodChainsOnSeparateLines()
    {
        const string code = """
                            using System.Linq;
                            using System.Collections.Generic;

                            public class Sample
                            {
                                public void TestMethod(List<int> numbers)
                                {
                                    var result = numbers
                                        .Where(x => x > 0)
                                        .Select(x => x * 2)
                                        .ToList();
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_StringBuilderChainsOnSeparateLines()
    {
        const string code = """
                            using System.Text;

                            public class Sample
                            {
                                public void TestMethod()
                                {
                                    var result = new StringBuilder()
                                        .Append("hello")
                                        .Append(" world")
                                        .ToString();
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_PropertyAccessAfterMethodCall()
    {
        const string code = """
                            public class Sample
                            {
                                public void TestMethod(string str)
                                {
                                    var length = str.Trim().Length;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_TwoMethodChainsInConditionalExpression()
    {
        const string code = """
                            public class Sample
                            {
                                public void TestMethod(string str)
                                {
                                    if (str.Trim().ToLower() == "test")
                                    {
                                    }
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_TaskChainingWithContinueWith()
    {
        const string code = """
                            using System.Threading.Tasks;

                            public class Sample
                            {
                                public void TestMethod()
                                {
                                    var task = Task.Run(() => 42).ContinueWith(t => t.Result * 2);
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_GeneratedCodeClass_WithMethodChains()
    {
        const string code = """
                            using System.CodeDom.Compiler;

                            [GeneratedCode("MyGen", "1.0.1")]
                            public class GeneratedSample
                            {
                                public void TestMethod(string str)
                                {
                                    var result = str.Trim().ToLower();
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_AutoGeneratedHeader_WithMethodChains()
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
                                public void TestMethod(string str)
                                {
                                    var result = str.Trim().ToLower();
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_FluentAssertions_ShouldWithOneAssertion()
    {
        const string code = """
                            public class Sample
                            {
                                public void TestMethod()
                                {
                                    var actual = "test";
                                    actual.Should().Be("test");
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
    public async Task NoDiagnostic_FluentAssertions_ShouldWithNotBeNull()
    {
        const string code = """
                            public class Sample
                            {
                                public void TestMethod()
                                {
                                    var actual = "test";
                                    actual.Should().NotBeNull();
                                }
                            }

                            public static class Extensions
                            {
                                public static Assertions Should(this string value) => new Assertions();
                            }

                            public class Assertions
                            {
                                public Assertions NotBeNull() => this;
                                public Assertions And => this;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_FluentAssertions_ShouldWithBeEquivalentTo()
    {
        const string code = """
                            public class Sample
                            {
                                public void TestMethod()
                                {
                                    var actual = new { Name = "test" };
                                    var expected = new { Name = "test" };
                                    actual.Should().BeEquivalentTo(expected);
                                }
                            }

                            public static class Extensions
                            {
                                public static Assertions Should<T>(this T value) => new Assertions();
                            }

                            public class Assertions
                            {
                                public Assertions BeEquivalentTo<T>(T expected) => this;
                                public Assertions And => this;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_FluentAssertions_ShouldWithNotBeNullOrEmpty()
    {
        const string code = """
                            public class Sample
                            {
                                public void TestMethod()
                                {
                                    var actual = "test";
                                    actual.Should().NotBeNullOrEmpty();
                                }
                            }

                            public static class Extensions
                            {
                                public static Assertions Should(this string value) => new Assertions();
                            }

                            public class Assertions
                            {
                                public Assertions NotBeNullOrEmpty() => this;
                                public Assertions And => this;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_FluentAssertions_ShouldNotBeNullWithAndOnSeparateLines()
    {
        const string code = """
                            using System.Collections.Generic;

                            public class Sample
                            {
                                public void TestMethod()
                                {
                                    var actual = new Dictionary<int, string>();
                                    var expected = 3;
                                    actual
                                        .Should().NotBeNull()
                                        .And.BeOfType<Dictionary<int, string>>()
                                        .And.HaveCount(expected);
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
                                public Assertions<T> HaveCount(int count) => this;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_FluentAssertions_ShouldWithAndOnSeparateLines()
    {
        const string code = """
                            public class Sample
                            {
                                public void TestMethod()
                                {
                                    var actual = "test";
                                    actual
                                        .Should().Be("test")
                                        .And.NotBeNull();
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
    public async Task NoDiagnostic_FluentAssertions_ShouldWithMultipleAnds_ProperlyFormatted()
    {
        const string code = """
                            public class Sample
                            {
                                public void TestMethod()
                                {
                                    var actual = "test";
                                    actual
                                        .Should().Be("test")
                                        .And.StartWith("te")
                                        .And.EndWith("st");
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
    public async Task NoDiagnostic_FluentAssertions_ShouldOnSeparateLine()
    {
        const string code = """
                            public class Sample
                            {
                                public void TestMethod()
                                {
                                    var actual = "test";
                                    actual
                                        .Should()
                                        .Be("test");
                                }
                            }

                            public static class Extensions
                            {
                                public static Assertions Should(this string value) => new Assertions();
                            }

                            public class Assertions
                            {
                                public Assertions Be(string expected) => this;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_MethodCallWithArgumentFollowedByToString()
    {
        const string code = """
                            using System;
                            using System.Globalization;
                            using System.Threading;

                            public class Sample
                            {
                                private static int MethodA(string value)
                                {
                                    return 0;
                                }

                                private static string MethodB(string value)
                                {
                                    var methodValA = MethodA(value).ToString(Thread.CurrentThread.CurrentCulture);

                                    return value
                                        .Replace(methodValA, string.Empty, StringComparison.Ordinal)
                                        .Trim();
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_TwoMethodChainsInIfStatementCondition()
    {
        const string code = """
                            using System.Linq;
                            using System.Xml.Linq;

                            public class Sample
                            {
                                public void TestMethod(XElement rootElement)
                                {
                                    if (rootElement.Attributes("Sdk").Count() == 1)
                                    {
                                    }
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_TwoMethodChainsInIfStatementWithComplexCondition()
    {
        const string code = """
                            using System.Linq;

                            public class Sample
                            {
                                public void TestMethod(string text)
                                {
                                    if (text.Trim().ToLower() == "test" && text.Length > 0)
                                    {
                                    }
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    [SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
    public async Task NoDiagnostic_TwoMethodChainsOnOneLine_WithCustomMinChainLength()
    {
        // This chain has 2 methods on one line, but we set min_chain_length = 3
        // so it should NOT trigger a diagnostic
        const string code = """
                            public class Sample
                            {
                                public void TestMethod(string str)
                                {
                                    var result = str.Trim().ToLower();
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
    public async Task NoDiagnostic_MethodChainInsideInterpolatedString()
    {
        // Method chains inside interpolated strings should be skipped by ATC203
        // They are handled by ATC204 instead
        const string code = """
                            public class Sample
                            {
                                public void TestMethod()
                                {
                                    var myVar = "test";
                                    var result = $"Hello {myVar.ToString().ToLower()} world";
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_MultipleMethodChainsInsideInterpolatedString()
    {
        // Multiple method chains inside interpolated strings should be skipped by ATC203
        const string code = """
                            public class Sample
                            {
                                public void TestMethod()
                                {
                                    var a = "first";
                                    var b = "second";
                                    var result = $"{a.Trim().ToLower()} and {b.Trim().ToUpper()}";
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_StaticMethodOnPredefinedTypeFollowedBySingleMethod()
    {
        const string code = """
                            using System.Collections.Generic;

                            public class Sample
                            {
                                public void TestMethod(List<string> items, string text)
                                {
                                    var joined = string.Join(",", items).Trim();
                                    var number = int.Parse(text).ToString();
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_StaticMethodOnFullyQualifiedTypeFollowedBySingleMethod()
    {
        const string code = """
                            public class Sample
                            {
                                public string TestMethod(string folder, string file)
                                {
                                    return System.IO.Path.Combine(folder, file).Trim();
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_GenericStaticMethodFollowedBySingleMethod()
    {
        const string code = """
                            using System.Collections.Generic;
                            using System.Linq;

                            public class Sample
                            {
                                public List<int> TestMethod()
                                {
                                    return Enumerable.Empty<int>().ToList();
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_PropertyChainFollowedBySingleMethod()
    {
        const string code = """
                            using System;

                            public class Address
                            {
                                public string City { get; set; } = string.Empty;
                            }

                            public class Person
                            {
                                public Address Address { get; set; } = new Address();
                            }

                            public class Sample
                            {
                                public void TestMethod(Person person)
                                {
                                    var time = DateTime.Now.ToString();
                                    var city = person.Address.City.Trim();
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_SplitChainWithMultiLineLambdaArguments()
    {
        const string code = """
                            using System.Collections.Generic;
                            using System.Linq;

                            public class Sample
                            {
                                public List<string> TestMethod(List<string> items)
                                {
                                    return items
                                        .Where(x =>
                                        {
                                            return x.Length > 0;
                                        })
                                        .Select(x => x)
                                        .ToList();
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_SplitChainWithComments()
    {
        const string code = """
                            public class Sample
                            {
                                public string TestMethod(string str)
                                {
                                    return str
                                        // Remove surrounding whitespace
                                        .Trim() // trimmed
                                        .ToLower();
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_SplitChainInExpressionBodiedMember()
    {
        const string code = """
                            public class Sample
                            {
                                public string TestMethod(string str)
                                    => str
                                        .Trim()
                                        .ToLower();
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_MethodChainInsideVerbatimAndRawInterpolatedStrings()
    {
        const string code = """"
                            public class Sample
                            {
                                public void TestMethod(string name)
                                {
                                    var path = $@"C:\Users\{name.Trim().ToLower()}";
                                    var text = $"""Name: "{name.Trim().ToLower()}" """;
                                }
                            }
                            """";

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_MethodChainInsideLambdaInsideInterpolatedString()
    {
        // Method chains inside interpolated strings are handled by ATC204
        const string code = """
                            using System.Collections.Generic;
                            using System.Linq;

                            public class Sample
                            {
                                public string TestMethod(List<string> items)
                                {
                                    return $"Names: {string.Join(", ", items.Select(x => x.Trim().ToLower()))}";
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    [SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
    public async Task NoDiagnostic_TwoMethodsOnSameLineInSplitChain_WithCustomMinChainLength()
    {
        // Only 2 methods are chained, and min_chain_length = 3
        const string code = """
                            public class Sample
                            {
                                public void TestMethod(string str)
                                {
                                    var result = str
                                        .Trim().ToLower();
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
    public async Task NoDiagnostic_ThisQualifiedMethodFollowedBySingleMethod()
    {
        // "this.GetName()" is treated like "GetName()", which may be followed by a single method on one line
        const string code = """
                            public class Sample
                            {
                                public string TestMethod()
                                {
                                    return this.GetName().Trim();
                                }

                                private string GetName() => "  Test  ";
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_BaseQualifiedMethodFollowedBySingleMethod()
    {
        const string code = """
                            public class Sample
                            {
                                public override string ToString()
                                {
                                    return base.ToString().ToLower();
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_ThisQualifiedMethodWithArgumentFollowedBySingleMethod()
    {
        // Like "Format(value).Trim()", the call with arguments is the base expression
        const string code = """
                            public class Sample
                            {
                                public string TestMethod(string value)
                                {
                                    return this.Format(value).Trim();
                                }

                                private string Format(string value) => value;
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_ThisQualifiedMethodOnFirstLineAndChainedMethodsOnSeparateLines()
    {
        const string code = """
                            public class Sample
                            {
                                public string TestMethod()
                                {
                                    return this.GetName()
                                        .Trim()
                                        .ToLower();
                                }

                                private string GetName() => "  Test  ";
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_StaticMethodOnFirstLineAndChainedMethodsOnSeparateLines()
    {
        const string code = """
                            using System;
                            using System.Threading.Tasks;

                            public class Sample
                            {
                                public Task<int> TestMethod(Func<int> work)
                                {
                                    return Task.Run(work)
                                        .ContinueWith(t => t.Result + 1)
                                        .ContinueWith(t => t.Result * 2);
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_StaticMethodOnPredefinedTypeOnFirstLineAndChainedMethodsOnSeparateLines()
    {
        const string code = """
                            using System.Collections.Generic;

                            public class Sample
                            {
                                public string TestMethod(List<string> items)
                                {
                                    return string.Join(",", items)
                                        .Trim()
                                        .ToLower();
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_StaticMethodWithArgumentFollowedByTwoMethodsInIfStatementCondition()
    {
        // Like "Format(value)", a static method call with arguments is the base expression of the chain,
        // so only 2 methods are chained, which is allowed in an if-statement condition
        const string code = """
                            using System.Collections.Generic;

                            public class Sample
                            {
                                public bool TestMethod(List<string> items)
                                {
                                    if (string.Join(",", items).Trim().ToLower() == "a,b")
                                    {
                                        return true;
                                    }

                                    return false;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_FluentAssertions_PropertyOnLineOfFollowingCall()
    {
        const string code = """
                            public class Sample
                            {
                                public void TestMethod()
                                {
                                    var actual = "test";
                                    actual
                                        .Should()
                                        .Be("test")
                                        .And.NotBeNull();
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
    public async Task NoDiagnostic_PropertyBetweenCallsOnLineOfFollowingCall()
    {
        const string code = """
                            public class Sample
                            {
                                public string TestMethod(string value)
                                {
                                    return value
                                        .Trim()
                                        .Length.ToString()
                                        .PadLeft(5);
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }
}