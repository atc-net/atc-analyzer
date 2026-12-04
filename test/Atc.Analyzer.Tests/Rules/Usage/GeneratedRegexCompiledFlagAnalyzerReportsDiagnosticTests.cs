namespace Atc.Analyzer.Tests.Rules.Usage;

#pragma warning disable SA1135 // Using directives must be qualified
using AnalyzerVerifier = CSharpAnalyzerVerifier<GeneratedRegexCompiledFlagAnalyzer>;
#pragma warning restore SA1135 // Using directives must be qualified

[SuppressMessage("", "AsyncFixer01:The method does not need to use async/await", Justification = "OK - Test code")]
[SuppressMessage("Naming", "MA0048:File name must match type name", Justification = "OK - Partial class")]
public sealed partial class GeneratedRegexCompiledFlagAnalyzerTests
{
    [Fact]
    public async Task ReportsDiagnostic_GeneratedRegexWithCompiledOption()
    {
        const string source = """
                              using System.Text.RegularExpressions;

                              public partial class Sample
                              {
                                  [GeneratedRegex("\\d+", [|RegexOptions.Compiled|])]
                                  private static partial Regex NumberRegex();
                              }
                              """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(source);
    }

    [Fact]
    public async Task ReportsDiagnostic_GeneratedRegexWithCompiledAndIgnoreCase()
    {
        const string source = """
                              using System.Text.RegularExpressions;

                              public partial class Sample
                              {
                                  [GeneratedRegex("\\d+", [|RegexOptions.Compiled|] | RegexOptions.IgnoreCase)]
                                  private static partial Regex NumberRegex();
                              }
                              """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(source);
    }

    [Fact]
    public async Task ReportsDiagnostic_GeneratedRegexWithIgnoreCaseAndCompiled()
    {
        const string source = """
                              using System.Text.RegularExpressions;

                              public partial class Sample
                              {
                                  [GeneratedRegex("\\d+", RegexOptions.IgnoreCase | [|RegexOptions.Compiled|])]
                                  private static partial Regex NumberRegex();
                              }
                              """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(source);
    }

    [Fact]
    public async Task ReportsDiagnostic_GeneratedRegexWithMultipleOptionsIncludingCompiled()
    {
        const string source = """
                              using System.Text.RegularExpressions;

                              public partial class Sample
                              {
                                  [GeneratedRegex("\\d+", RegexOptions.IgnoreCase | [|RegexOptions.Compiled|] | RegexOptions.Multiline)]
                                  private static partial Regex NumberRegex();
                              }
                              """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(source);
    }

    [Fact]
    public async Task ReportsDiagnostic_GeneratedRegexWithNamedOptionsParameter()
    {
        const string source = """
                              using System.Text.RegularExpressions;

                              public partial class Sample
                              {
                                  [GeneratedRegex("\\d+", options: [|RegexOptions.Compiled|])]
                                  private static partial Regex NumberRegex();
                              }
                              """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(source);
    }

    [Fact]
    public async Task ReportsDiagnostic_GeneratedRegexWithNamedOptionsParameterAndMultipleFlags()
    {
        const string source = """
                              using System.Text.RegularExpressions;

                              public partial class Sample
                              {
                                  [GeneratedRegex("\\d+", options: [|RegexOptions.Compiled|] | RegexOptions.IgnoreCase)]
                                  private static partial Regex NumberRegex();
                              }
                              """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(source);
    }

    [Fact]
    public async Task ReportsDiagnostic_FullyQualifiedRegexOptions()
    {
        const string source = """
                              using System.Text.RegularExpressions;

                              public partial class Sample
                              {
                                  [GeneratedRegex("\\d+", [|System.Text.RegularExpressions.RegexOptions.Compiled|])]
                                  private static partial Regex NumberRegex();
                              }
                              """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(source);
    }

    [Fact]
    public async Task ReportsDiagnostic_UsingStaticRegexOptions()
    {
        const string source = """
                              using System.Text.RegularExpressions;
                              using static System.Text.RegularExpressions.RegexOptions;

                              public partial class Sample
                              {
                                  [GeneratedRegex("\\d+", [|Compiled|])]
                                  private static partial Regex NumberRegex();

                                  [GeneratedRegex("\\d+", IgnoreCase | [|Compiled|])]
                                  private static partial Regex CaseInsensitiveRegex();
                              }
                              """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(source);
    }

    [Fact]
    public async Task ReportsDiagnostic_RegexOptionsAlias()
    {
        const string source = """
                              using System.Text.RegularExpressions;
                              using Options = System.Text.RegularExpressions.RegexOptions;

                              public partial class Sample
                              {
                                  [GeneratedRegex("\\d+", [|Options.Compiled|] | Options.IgnoreCase)]
                                  private static partial Regex NumberRegex();
                              }
                              """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(source);
    }

    [Fact]
    public async Task ReportsDiagnostic_AttributeAlias()
    {
        const string source = """
                              using System.Text.RegularExpressions;
                              using SourceRegex = System.Text.RegularExpressions.GeneratedRegexAttribute;

                              public partial class Sample
                              {
                                  [SourceRegex("\\d+", [|RegexOptions.Compiled|])]
                                  private static partial Regex NumberRegex();
                              }
                              """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(source);
    }

    [Fact]
    public async Task ReportsDiagnostic_AttributeSuffixAndFullyQualifiedAttribute()
    {
        const string source = """
                              using System.Text.RegularExpressions;

                              public partial class Sample
                              {
                                  [GeneratedRegexAttribute("\\d+", [|RegexOptions.Compiled|])]
                                  private static partial Regex NumberRegex();

                                  [System.Text.RegularExpressions.GeneratedRegex("\\w+", [|RegexOptions.Compiled|])]
                                  private static partial Regex WordRegex();
                              }
                              """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(source);
    }

    [Fact]
    public async Task ReportsDiagnostic_PartialProperty()
    {
        const string source = """
                              using System.Text.RegularExpressions;

                              public partial class Sample
                              {
                                  [GeneratedRegex("\\d+", RegexOptions.IgnoreCase | [|RegexOptions.Compiled|])]
                                  private static partial Regex NumberRegex { get; }
                              }
                              """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(source);
    }

    [Fact]
    public async Task ReportsDiagnostic_NamedOptionsAfterTimeout()
    {
        const string source = """
                              using System.Text.RegularExpressions;

                              public partial class Sample
                              {
                                  [GeneratedRegex("\\d+", matchTimeoutMilliseconds: 1000, options: [|RegexOptions.Compiled|])]
                                  private static partial Regex NumberRegex();
                              }
                              """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(source);
    }

    [Fact]
    public async Task ReportsDiagnostic_NamedOptionsBeforePattern()
    {
        const string source = """
                              using System.Text.RegularExpressions;

                              public partial class Sample
                              {
                                  [GeneratedRegex(options: RegexOptions.IgnoreCase | [|RegexOptions.Compiled|], pattern: "\\d+")]
                                  private static partial Regex NumberRegex();
                              }
                              """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(source);
    }

    [Fact]
    public async Task ReportsDiagnostic_WithTimeoutAndCulture()
    {
        const string source = """
                              using System.Text.RegularExpressions;

                              public partial class Sample
                              {
                                  [GeneratedRegex("\\d+", [|RegexOptions.Compiled|], 1000, "en-US")]
                                  private static partial Regex NumberRegex();

                                  [GeneratedRegex("\\d+", RegexOptions.IgnoreCase | [|RegexOptions.Compiled|], "en-US")]
                                  private static partial Regex CultureRegex();
                              }
                              """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(source);
    }

    [Fact]
    public async Task ReportsDiagnostic_ParenthesizedOptions()
    {
        const string source = """
                              using System.Text.RegularExpressions;

                              public partial class Sample
                              {
                                  [GeneratedRegex("\\d+", (RegexOptions.IgnoreCase | [|RegexOptions.Compiled|]))]
                                  private static partial Regex NumberRegex();

                                  [GeneratedRegex("\\d+", RegexOptions.Multiline | ([|RegexOptions.Compiled|] | RegexOptions.IgnoreCase))]
                                  private static partial Regex MultilineRegex();
                              }
                              """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(source);
    }
}