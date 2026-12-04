namespace Atc.Analyzer.Tests.Rules.Usage;

#pragma warning disable SA1135 // Using directives must be qualified
using CodeFixVerifier = CSharpCodeFixVerifier<GeneratedRegexCompiledFlagAnalyzer, GeneratedRegexCompiledFlagCodeFixProvider>;
#pragma warning restore SA1135 // Using directives must be qualified

[SuppressMessage("", "AsyncFixer01:The method does not need to use async/await", Justification = "OK - Test code")]
public sealed class GeneratedRegexCompiledFlagCodeFixProviderTests
{
    [Fact]
    public async Task FixCompiledOption_WhenOnlyOption()
    {
        const string source = """
                              using System.Text.RegularExpressions;

                              public partial class Sample
                              {
                                  [GeneratedRegex("\\d+", RegexOptions.Compiled)]
                                  private static partial Regex NumberRegex();
                              }
                              """;

        const string fixedSource = """
                                   using System.Text.RegularExpressions;

                                   public partial class Sample
                                   {
                                       [GeneratedRegex("\\d+")]
                                       private static partial Regex NumberRegex();
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC301",
                DiagnosticSeverity.Warning)
                .WithSpan(5, 29, 5, 50),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixCompiledOption_WhenCompiledIsFirstInCombination()
    {
        const string source = """
                              using System.Text.RegularExpressions;

                              public partial class Sample
                              {
                                  [GeneratedRegex("\\d+", RegexOptions.Compiled | RegexOptions.IgnoreCase)]
                                  private static partial Regex NumberRegex();
                              }
                              """;

        const string fixedSource = """
                                   using System.Text.RegularExpressions;

                                   public partial class Sample
                                   {
                                       [GeneratedRegex("\\d+", RegexOptions.IgnoreCase)]
                                       private static partial Regex NumberRegex();
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC301",
                DiagnosticSeverity.Warning)
                .WithSpan(5, 29, 5, 50),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixCompiledOption_WhenCompiledIsLastInCombination()
    {
        const string source = """
                              using System.Text.RegularExpressions;

                              public partial class Sample
                              {
                                  [GeneratedRegex("\\d+", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
                                  private static partial Regex NumberRegex();
                              }
                              """;

        const string fixedSource = """
                                   using System.Text.RegularExpressions;

                                   public partial class Sample
                                   {
                                       [GeneratedRegex("\\d+", RegexOptions.IgnoreCase)]
                                       private static partial Regex NumberRegex();
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC301",
                DiagnosticSeverity.Warning)
                .WithSpan(5, 55, 5, 76),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixCompiledOption_WhenCompiledIsInMiddleOfCombination()
    {
        const string source = """
                              using System.Text.RegularExpressions;

                              public partial class Sample
                              {
                                  [GeneratedRegex("\\d+", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Multiline)]
                                  private static partial Regex NumberRegex();
                              }
                              """;

        const string fixedSource = """
                                   using System.Text.RegularExpressions;

                                   public partial class Sample
                                   {
                                       [GeneratedRegex("\\d+", RegexOptions.IgnoreCase | RegexOptions.Multiline)]
                                       private static partial Regex NumberRegex();
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC301",
                DiagnosticSeverity.Warning)
                .WithSpan(5, 55, 5, 76),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixCompiledOption_WithNamedParameter()
    {
        const string source = """
                              using System.Text.RegularExpressions;

                              public partial class Sample
                              {
                                  [GeneratedRegex("\\d+", options: RegexOptions.Compiled)]
                                  private static partial Regex NumberRegex();
                              }
                              """;

        const string fixedSource = """
                                   using System.Text.RegularExpressions;

                                   public partial class Sample
                                   {
                                       [GeneratedRegex("\\d+")]
                                       private static partial Regex NumberRegex();
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC301",
                DiagnosticSeverity.Warning)
                .WithSpan(5, 38, 5, 59),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixCompiledOption_WithNamedParameterAndMultipleOptions()
    {
        const string source = """
                              using System.Text.RegularExpressions;

                              public partial class Sample
                              {
                                  [GeneratedRegex("\\d+", options: RegexOptions.Compiled | RegexOptions.IgnoreCase)]
                                  private static partial Regex NumberRegex();
                              }
                              """;

        const string fixedSource = """
                                   using System.Text.RegularExpressions;

                                   public partial class Sample
                                   {
                                       [GeneratedRegex("\\d+", options: RegexOptions.IgnoreCase)]
                                       private static partial Regex NumberRegex();
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC301",
                DiagnosticSeverity.Warning)
                .WithSpan(5, 38, 5, 59),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixCompiledOption_WithMultilineAttribute()
    {
        const string source = """
                              using System.Text.RegularExpressions;

                              public partial class Sample
                              {
                                  [GeneratedRegex(
                                      pattern: "\\d+",
                                      options: RegexOptions.Compiled | RegexOptions.IgnoreCase,
                                      matchTimeoutMilliseconds: 1000)]
                                  private static partial Regex NumberRegex();
                              }
                              """;

        const string fixedSource = """
                                   using System.Text.RegularExpressions;

                                   public partial class Sample
                                   {
                                       [GeneratedRegex(
                                           pattern: "\\d+",
                                           options: RegexOptions.IgnoreCase,
                                           matchTimeoutMilliseconds: 1000)]
                                       private static partial Regex NumberRegex();
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC301",
                DiagnosticSeverity.Warning)
                .WithSpan(7, 18, 7, 39),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixCompiledOption_FullyQualifiedRegexOptions()
    {
        const string source = """
                              using System.Text.RegularExpressions;

                              public partial class Sample
                              {
                                  [GeneratedRegex("\\d+", System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.Compiled)]
                                  private static partial Regex NumberRegex();
                              }
                              """;

        const string fixedSource = """
                                   using System.Text.RegularExpressions;

                                   public partial class Sample
                                   {
                                       [GeneratedRegex("\\d+", System.Text.RegularExpressions.RegexOptions.IgnoreCase)]
                                       private static partial Regex NumberRegex();
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC301", DiagnosticSeverity.Warning)
                .WithSpan(5, 86, 5, 138),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixCompiledOption_UsingStaticRegexOptions()
    {
        const string source = """
                              using System.Text.RegularExpressions;
                              using static System.Text.RegularExpressions.RegexOptions;

                              public partial class Sample
                              {
                                  [GeneratedRegex("\\d+", IgnoreCase | Compiled)]
                                  private static partial Regex NumberRegex();
                              }
                              """;

        const string fixedSource = """
                                   using System.Text.RegularExpressions;
                                   using static System.Text.RegularExpressions.RegexOptions;

                                   public partial class Sample
                                   {
                                       [GeneratedRegex("\\d+", IgnoreCase)]
                                       private static partial Regex NumberRegex();
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC301", DiagnosticSeverity.Warning)
                .WithSpan(6, 42, 6, 50),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixCompiledOption_RegexOptionsAlias()
    {
        const string source = """
                              using System.Text.RegularExpressions;
                              using Options = System.Text.RegularExpressions.RegexOptions;

                              public partial class Sample
                              {
                                  [GeneratedRegex("\\d+", Options.Compiled | Options.Multiline)]
                                  private static partial Regex NumberRegex();
                              }
                              """;

        const string fixedSource = """
                                   using System.Text.RegularExpressions;
                                   using Options = System.Text.RegularExpressions.RegexOptions;

                                   public partial class Sample
                                   {
                                       [GeneratedRegex("\\d+", Options.Multiline)]
                                       private static partial Regex NumberRegex();
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC301", DiagnosticSeverity.Warning)
                .WithSpan(6, 29, 6, 45),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixCompiledOption_WhenOnlyOptionWithTimeoutAndCulture()
    {
        const string source = """
                              using System.Text.RegularExpressions;

                              public partial class Sample
                              {
                                  [GeneratedRegex("\\d+", RegexOptions.Compiled, 1000)]
                                  private static partial Regex TimeoutRegex();

                                  [GeneratedRegex("\\d+", RegexOptions.Compiled, "en-US")]
                                  private static partial Regex CultureRegex();

                                  [GeneratedRegex("\\d+", RegexOptions.Compiled, 1000, "en-US")]
                                  private static partial Regex TimeoutAndCultureRegex();
                              }
                              """;

        const string fixedSource = """
                                   using System.Text.RegularExpressions;

                                   public partial class Sample
                                   {
                                       [GeneratedRegex("\\d+", RegexOptions.None, 1000)]
                                       private static partial Regex TimeoutRegex();

                                       [GeneratedRegex("\\d+", RegexOptions.None, "en-US")]
                                       private static partial Regex CultureRegex();

                                       [GeneratedRegex("\\d+", RegexOptions.None, 1000, "en-US")]
                                       private static partial Regex TimeoutAndCultureRegex();
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC301", DiagnosticSeverity.Warning)
                .WithSpan(5, 29, 5, 50),
            new DiagnosticResult("ATC301", DiagnosticSeverity.Warning)
                .WithSpan(8, 29, 8, 50),
            new DiagnosticResult("ATC301", DiagnosticSeverity.Warning)
                .WithSpan(11, 29, 11, 50),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixCompiledOption_WhenOnlyOptionWithTimeoutAndCulture_FixedCodeCompiles()
    {
        const string source = """
                              using System.Text.RegularExpressions;

                              public partial class Sample
                              {
                                  [GeneratedRegex("\\d+", RegexOptions.Compiled, 1000)]
                                  private static partial Regex TimeoutRegex();

                                  [GeneratedRegex("\\d+", RegexOptions.Compiled, "en-US")]
                                  private static partial Regex CultureRegex();

                                  [GeneratedRegex(
                                      pattern: "\\d+",
                                      options: RegexOptions.Compiled,
                                      matchTimeoutMilliseconds: 1000)]
                                  private static partial Regex NamedTimeoutRegex();
                              }
                              """;

        const string fixedSource = """
                                   using System.Text.RegularExpressions;

                                   public partial class Sample
                                   {
                                       [GeneratedRegex("\\d+", RegexOptions.None, 1000)]
                                       private static partial Regex TimeoutRegex();

                                       [GeneratedRegex("\\d+", RegexOptions.None, "en-US")]
                                       private static partial Regex CultureRegex();

                                       [GeneratedRegex(
                                           pattern: "\\d+",
                                           options: RegexOptions.None,
                                           matchTimeoutMilliseconds: 1000)]
                                       private static partial Regex NamedTimeoutRegex();
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC301", DiagnosticSeverity.Warning)
                .WithSpan(5, 29, 5, 50),
            new DiagnosticResult("ATC301", DiagnosticSeverity.Warning)
                .WithSpan(8, 29, 8, 50),
            new DiagnosticResult("ATC301", DiagnosticSeverity.Warning)
                .WithSpan(13, 18, 13, 39),
        };

        // The [GeneratedRegex] source generator does not run in tests, so the partial methods
        // have no implementation part. Any other compiler error fails the test.
        var missingImplementationErrors = new[]
        {
            DiagnosticResult.CompilerError("CS8795")
                .WithSpan(6, 34, 6, 46)
                .WithArguments("Sample.TimeoutRegex()"),
            DiagnosticResult.CompilerError("CS8795")
                .WithSpan(9, 34, 9, 46)
                .WithArguments("Sample.CultureRegex()"),
            DiagnosticResult.CompilerError("CS8795")
                .WithSpan(15, 34, 15, 51)
                .WithArguments("Sample.NamedTimeoutRegex()"),
        };

        await VerifyCodeFixWithCompilerErrorsAsync(source, expected, fixedSource, missingImplementationErrors);
    }

    [Fact]
    public async Task FixCompiledOption_WhenOnlyOptionNamedBeforePattern()
    {
        const string source = """
                              using System.Text.RegularExpressions;

                              public partial class Sample
                              {
                                  [GeneratedRegex(options: RegexOptions.Compiled, pattern: "\\d+")]
                                  private static partial Regex NumberRegex();
                              }
                              """;

        const string fixedSource = """
                                   using System.Text.RegularExpressions;

                                   public partial class Sample
                                   {
                                       [GeneratedRegex(pattern: "\\d+")]
                                       private static partial Regex NumberRegex();
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC301", DiagnosticSeverity.Warning)
                .WithSpan(5, 30, 5, 51),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixCompiledOption_NamedOptionsAfterTimeout()
    {
        const string source = """
                              using System.Text.RegularExpressions;

                              public partial class Sample
                              {
                                  [GeneratedRegex("\\d+", matchTimeoutMilliseconds: 1000, options: RegexOptions.Compiled | RegexOptions.IgnoreCase)]
                                  private static partial Regex NumberRegex();
                              }
                              """;

        const string fixedSource = """
                                   using System.Text.RegularExpressions;

                                   public partial class Sample
                                   {
                                       [GeneratedRegex("\\d+", matchTimeoutMilliseconds: 1000, options: RegexOptions.IgnoreCase)]
                                       private static partial Regex NumberRegex();
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC301", DiagnosticSeverity.Warning)
                .WithSpan(5, 70, 5, 91),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixCompiledOption_PartialProperty()
    {
        const string source = """
                              using System.Text.RegularExpressions;

                              public partial class Sample
                              {
                                  [GeneratedRegex("\\d+", RegexOptions.Compiled)]
                                  private static partial Regex NumberRegex { get; }
                              }
                              """;

        const string fixedSource = """
                                   using System.Text.RegularExpressions;

                                   public partial class Sample
                                   {
                                       [GeneratedRegex("\\d+")]
                                       private static partial Regex NumberRegex { get; }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC301", DiagnosticSeverity.Warning)
                .WithSpan(5, 29, 5, 50),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixCompiledOption_ParenthesizedOptions()
    {
        const string source = """
                              using System.Text.RegularExpressions;

                              public partial class Sample
                              {
                                  [GeneratedRegex("\\d+", (RegexOptions.Compiled | RegexOptions.IgnoreCase))]
                                  private static partial Regex NumberRegex();

                                  [GeneratedRegex("\\d+", RegexOptions.Multiline | (RegexOptions.IgnoreCase | RegexOptions.Compiled))]
                                  private static partial Regex MultilineRegex();
                              }
                              """;

        const string fixedSource = """
                                   using System.Text.RegularExpressions;

                                   public partial class Sample
                                   {
                                       [GeneratedRegex("\\d+", RegexOptions.IgnoreCase)]
                                       private static partial Regex NumberRegex();

                                       [GeneratedRegex("\\d+", RegexOptions.Multiline | RegexOptions.IgnoreCase)]
                                       private static partial Regex MultilineRegex();
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC301", DiagnosticSeverity.Warning)
                .WithSpan(5, 30, 5, 51),
            new DiagnosticResult("ATC301", DiagnosticSeverity.Warning)
                .WithSpan(8, 81, 8, 102),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixCompiledOption_FlagsOnSeparateLines()
    {
        const string source = """
                              using System.Text.RegularExpressions;

                              public partial class Sample
                              {
                                  [GeneratedRegex(
                                      "\\d+",
                                      RegexOptions.IgnoreCase
                                      | RegexOptions.Compiled
                                      | RegexOptions.Multiline)]
                                  private static partial Regex LeadingOperatorRegex();

                                  [GeneratedRegex(
                                      "\\d+",
                                      RegexOptions.Compiled |
                                      RegexOptions.IgnoreCase |
                                      RegexOptions.Multiline)]
                                  private static partial Regex TrailingOperatorRegex();
                              }
                              """;

        const string fixedSource = """
                                   using System.Text.RegularExpressions;

                                   public partial class Sample
                                   {
                                       [GeneratedRegex(
                                           "\\d+",
                                           RegexOptions.IgnoreCase
                                           | RegexOptions.Multiline)]
                                       private static partial Regex LeadingOperatorRegex();

                                       [GeneratedRegex(
                                           "\\d+",
                                           RegexOptions.IgnoreCase |
                                           RegexOptions.Multiline)]
                                       private static partial Regex TrailingOperatorRegex();
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC301", DiagnosticSeverity.Warning)
                .WithSpan(8, 11, 8, 32),
            new DiagnosticResult("ATC301", DiagnosticSeverity.Warning)
                .WithSpan(14, 9, 14, 30),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    /// <summary>
    /// Verifies the code fix and also checks the compiler errors of both the source and the fixed code,
    /// so a fix that produces code that does not compile is caught.
    /// </summary>
    private static Task VerifyCodeFixWithCompilerErrorsAsync(
        string source,
        DiagnosticResult[] expected,
        string fixedSource,
        DiagnosticResult[] compilerErrors)
    {
        var test = new CSharpCodeFixTest<GeneratedRegexCompiledFlagAnalyzer, GeneratedRegexCompiledFlagCodeFixProvider, DefaultVerifier>
        {
            ReferenceAssemblies = ReferenceAssemblies.Net.Net90,
            TestCode = source.NormalizeLineEndings(),
            FixedCode = fixedSource.NormalizeLineEndings(),
            CompilerDiagnostics = CompilerDiagnostics.Errors,
        };

        test.ExpectedDiagnostics.AddRange(expected);
        test.ExpectedDiagnostics.AddRange(compilerErrors);
        test.FixedState.ExpectedDiagnostics.AddRange(compilerErrors);
        return test.RunAsync();
    }
}