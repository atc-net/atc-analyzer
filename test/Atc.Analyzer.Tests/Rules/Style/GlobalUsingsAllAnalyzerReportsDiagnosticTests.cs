namespace Atc.Analyzer.Tests.Rules.Style;

#pragma warning disable SA1135 // Using directives must be qualified
using AnalyzerVerifier = CSharpAnalyzerVerifier<GlobalUsingsAllAnalyzer>;
#pragma warning restore SA1135 // Using directives must be qualified

[SuppressMessage("", "AsyncFixer01:The method does not need to use async/await", Justification = "OK - Test code")]
[SuppressMessage("", "SA1135::The method does not need to use async/await", Justification = "OK - Test code")]
[SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
[SuppressMessage("Naming", "MA0048:File name must match type name", Justification = "OK - Partial class")]
public sealed partial class GlobalUsingsAllAnalyzerTests
{
    [Fact]
    public async Task ReportsDiagnostic_SystemNamespace_WhenExcludeCommonDisabled()
    {
        const string code = """
                            [|using System;|]

                            public class Sample
                            {
                                public static void DoSomething()
                                {
                                }
                            }
                            """;

        var test = new CSharpAnalyzerTest<GlobalUsingsAllAnalyzer, DefaultVerifier>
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
            dotnet_diagnostic.ATC220.exclude_common_namespaces = false
            """));

        await test.RunAsync();
    }

    [Fact]
    public async Task ReportsDiagnostic_SystemCollectionsGeneric_WhenExcludeCommonDisabled()
    {
        const string code = """
                            [|using System.Collections.Generic;|]

                            public class Sample
                            {
                                public static List<string> GetList() => new();
                            }
                            """;

        var test = new CSharpAnalyzerTest<GlobalUsingsAllAnalyzer, DefaultVerifier>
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
            dotnet_diagnostic.ATC220.exclude_common_namespaces = false
            """));

        await test.RunAsync();
    }

    [Fact]
    public async Task ReportsDiagnostic_ThirdPartyNamespace()
    {
        const string code = """
                            [|using Xunit;|]

                            public class Sample
                            {
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_CustomNamespace()
    {
        const string code = """
                            [|using MyCompany.Utilities;|]

                            public class Sample
                            {
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MicrosoftNamespace_WhenExcludeCommonDisabled()
    {
        const string code = """
                            [|using Microsoft.Extensions.Logging;|]

                            public class Sample
                            {
                            }
                            """;

        var test = new CSharpAnalyzerTest<GlobalUsingsAllAnalyzer, DefaultVerifier>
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
            dotnet_diagnostic.ATC220.exclude_common_namespaces = false
            """));

        await test.RunAsync();
    }

    [Fact]
    public async Task ReportsDiagnostic_AtcNamespace_WhenExcludeCommonDisabled()
    {
        const string code = """
                            [|using Atc.Utilities;|]

                            public class Sample
                            {
                            }
                            """;

        var test = new CSharpAnalyzerTest<GlobalUsingsAllAnalyzer, DefaultVerifier>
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
            dotnet_diagnostic.ATC220.exclude_common_namespaces = false
            """));

        await test.RunAsync();
    }

    [Fact]
    public async Task ReportsDiagnostic_MultipleNamespaces_OnlyNonCommon()
    {
        const string code = """
                            using System;
                            [|using Xunit;|]
                            [|using MyCompany.Utilities;|]

                            public class Sample
                            {
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_AllNamespaces_WhenExcludeCommonDisabled()
    {
        const string code = """
                            [|using System;|]
                            [|using Xunit;|]
                            [|using MyCompany.Utilities;|]

                            public class Sample
                            {
                            }
                            """;

        var test = new CSharpAnalyzerTest<GlobalUsingsAllAnalyzer, DefaultVerifier>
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
            dotnet_diagnostic.ATC220.exclude_common_namespaces = false
            """));

        await test.RunAsync();
    }

    [Fact]
    public async Task ReportsDiagnostic_UsingInsideBlockNamespace()
    {
        const string code = """
                            namespace MyCompany.Sample
                            {
                                [|using Xunit;|]

                                public class Sample
                                {
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_UsingInsideFileScopedNamespace()
    {
        const string code = """
                            namespace MyCompany.Sample;

                            [|using Xunit;|]

                            public class Sample
                            {
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_UsingBelowFileHeaderComment()
    {
        const string code = """
                            // Copyright (c) MyCompany. All rights reserved.
                            [|using Xunit;|]

                            public class Sample
                            {
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_GlobalQualifiedThirdPartyNamespace()
    {
        const string code = """
                            using global::Xunit;

                            public class Sample
                            {
                            }
                            """;

        // The message shows the namespace without the 'global::' qualifier
        await AnalyzerVerifier.VerifyAnalyzerAsync(
            code,
            new DiagnosticResult("ATC220", DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 21)
                .WithArguments("Xunit"));
    }

    [Fact]
    public async Task ReportsDiagnostic_NamespaceOnlyStartingWithCommonPrefixText()
    {
        // 'SystemX', 'Atcetera' and 'MicrosoftFoo' are not System/Atc/Microsoft namespaces,
        // so they are not excluded as common namespaces
        const string code = """
                            [|using SystemX.Tools;|]
                            [|using Atcetera;|]
                            [|using MicrosoftFoo.Bar;|]

                            public class Sample
                            {
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_SystemNamespace_WhenExcludeCommonIsUppercaseFalse()
    {
        const string code = """
                            [|using System;|]

                            public class Sample
                            {
                            }
                            """;

        var test = new CSharpAnalyzerTest<GlobalUsingsAllAnalyzer, DefaultVerifier>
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
            dotnet_diagnostic.ATC220.exclude_common_namespaces = FALSE
            """));

        await test.RunAsync();
    }

    [Fact]
    public async Task ReportsDiagnostic_NonCommonNamespace_WhenCustomCommonPrefixesSet()
    {
        // With custom ATC221 prefixes, Microsoft is no longer a common namespace
        const string code = """
                            using System;
                            [|using Microsoft.Extensions.Logging;|]

                            public class Sample
                            {
                            }
                            """;

        var test = new CSharpAnalyzerTest<GlobalUsingsAllAnalyzer, DefaultVerifier>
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
            dotnet_diagnostic.ATC221.namespace_prefixes = System
            """));

        await test.RunAsync();
    }

    [Fact]
    public async Task ReportsDiagnostic_BothRulesEnabled_EachUsingReportedOnce()
    {
        // ATC220 and ATC221 together: every using directive is reported by exactly one rule
        const string code = """
                            {|ATC221:using System;|}
                            {|ATC221:using System.Linq;|}
                            {|ATC221:using global::System.Text;|}
                            {|ATC221:using Microsoft.Extensions.Logging;|}
                            {|ATC221:using Atc.Utilities;|}
                            {|ATC220:using Xunit;|}
                            {|ATC220:using SystemX.Tools;|}
                            {|ATC220:using MyCompany.Utilities;|}
                            using static System.Math;
                            using Json = Newtonsoft.Json;

                            public class Sample
                            {
                            }
                            """;

        var test = new BothGlobalUsingsRulesAnalyzerTest
        {
            ReferenceAssemblies = ReferenceAssemblies.Net.Net90,
            TestCode = code,
            CompilerDiagnostics = CompilerDiagnostics.None,
        };

        await test.RunAsync();
    }

    private sealed class BothGlobalUsingsRulesAnalyzerTest : CSharpAnalyzerTest<GlobalUsingsAllAnalyzer, DefaultVerifier>
    {
        protected override IEnumerable<DiagnosticAnalyzer> GetDiagnosticAnalyzers()
            => [new GlobalUsingsAllAnalyzer(), new GlobalUsingsCommonAnalyzer()];
    }
}