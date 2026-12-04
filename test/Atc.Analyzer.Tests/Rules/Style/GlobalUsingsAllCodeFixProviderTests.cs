namespace Atc.Analyzer.Tests.Rules.Style;

#pragma warning disable SA1135 // Using directives must be qualified
using CodeFixVerifier = GlobalUsingsCodeFixVerifier<GlobalUsingsAllAnalyzer, GlobalUsingsAllCodeFixProvider>;
#pragma warning restore SA1135 // Using directives must be qualified

[SuppressMessage("", "AsyncFixer01:The method does not need to use async/await", Justification = "OK - Test code")]
[SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
public sealed class GlobalUsingsAllCodeFixProviderTests
{
    [Fact]
    public Task FixUsing_MoveSystemNamespaceToGlobalUsings()
    {
        const string source = """
                              using System;

                              public class Sample
                              {
                                  public static void DoSomething()
                                  {
                                      Console.WriteLine("Hello");
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static void DoSomething()
                                       {
                                           Console.WriteLine("Hello");
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC220",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 14),
        };

        // GlobalUsings.cs does not exist, so it is created
        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource: null,
            fixedGlobalUsingsSource: "global using System;",
            editorConfigOptions: "dotnet_diagnostic.ATC220.exclude_common_namespaces = false\n");
    }

    [Fact]
    public Task FixUsing_MoveThirdPartyNamespace()
    {
        const string source = """
                              using Xunit;

                              public class Sample
                              {
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC220",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 13),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource: null,
            fixedGlobalUsingsSource: "global using Xunit;");
    }

    [Fact]
    public Task FixUsing_MoveCustomNamespace()
    {
        const string source = """
                              using MyCompany.Utilities;
                              public class Sample
                              {
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC220",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 27),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource: null,
            fixedGlobalUsingsSource: "global using MyCompany.Utilities;");
    }

    [Fact]
    public async Task FixUsing_OrderingSystemNamespacesFirst()
    {
        // Test that System namespaces are placed before all other namespaces in GlobalUsings.cs
        const string source = """
                              using Xunit;

                              public class Sample
                              {
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                   }
                                   """;

        const string globalUsingsSource = """
                                          global using Atc.Utilities;
                                          global using Microsoft.Extensions.Logging;
                                          global using Newtonsoft.Json;
                                          """;

        const string fixedGlobalUsingsSource = """
                                                global using Atc.Utilities;
                                                global using Microsoft.Extensions.Logging;
                                                global using Newtonsoft.Json;
                                                global using Xunit;
                                                """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC220",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 13),
        };

        var test = new CSharpCodeFixTest<GlobalUsingsAllAnalyzer, GlobalUsingsAllCodeFixProvider, DefaultVerifier>
        {
            ReferenceAssemblies = ReferenceAssemblies.Net.Net90,
            CompilerDiagnostics = CompilerDiagnostics.None,
        };

        test.TestState.Sources.Add(source.NormalizeLineEndings());
        test.TestState.Sources.Add(("GlobalUsings.cs", globalUsingsSource.NormalizeLineEndings()));

        test.FixedState.Sources.Add(fixedSource.NormalizeLineEndings());
        test.FixedState.Sources.Add(("GlobalUsings.cs", fixedGlobalUsingsSource.NormalizeLineEndings()));

        test.ExpectedDiagnostics.AddRange(expected);
        test.TestState.AnalyzerConfigFiles.Add(("/.editorconfig", "root = true\n\n[*]\nend_of_line = lf\n"));

        await test.RunAsync();

        Assert.True(true);
    }

    [Fact]
    public async Task FixUsing_OrderingSystemNamespacesAlphabetically()
    {
        // Test that System namespaces are sorted alphabetically among themselves
        const string source = """
                              using System.Text;

                              public class Sample
                              {
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                   }
                                   """;

        const string globalUsingsSource = """
                                          global using System.Linq;
                                          global using System;
                                          """;

        const string fixedGlobalUsingsSource = """
                                               global using System;
                                               global using System.Linq;
                                               global using System.Text;
                                               """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC220",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 19),
        };

        var test = new CSharpCodeFixTest<GlobalUsingsAllAnalyzer, GlobalUsingsAllCodeFixProvider, DefaultVerifier>
        {
            ReferenceAssemblies = ReferenceAssemblies.Net.Net90,
            CompilerDiagnostics = CompilerDiagnostics.None,
        };

        test.TestState.Sources.Add(source.NormalizeLineEndings());
        test.TestState.Sources.Add(("GlobalUsings.cs", globalUsingsSource.NormalizeLineEndings()));

        test.FixedState.Sources.Add(fixedSource.NormalizeLineEndings());
        test.FixedState.Sources.Add(("GlobalUsings.cs", fixedGlobalUsingsSource.NormalizeLineEndings()));

        test.ExpectedDiagnostics.AddRange(expected);
        test.TestState.AnalyzerConfigFiles.Add(("/.editorconfig", "root = true\n\n[*]\nend_of_line = lf\ndotnet_diagnostic.ATC220.exclude_common_namespaces = false\n"));

        await test.RunAsync();

        Assert.True(true);
    }

    [Fact]
    public async Task FixUsing_OrderingNonSystemNamespacesAlphabetically()
    {
        // Test that non-System namespaces are sorted alphabetically after System namespaces
        const string source = """
                              using Atc.Data;

                              public class Sample
                              {
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                   }
                                   """;

        const string globalUsingsSource = """
                                          global using System;
                                          global using Microsoft.Extensions.Logging;
                                          global using Atc.Utilities;
                                          """;

        const string fixedGlobalUsingsSource = """
                                               global using System;
                                               global using Atc.Data;
                                               global using Atc.Utilities;
                                               global using Microsoft.Extensions.Logging;
                                               """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC220",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 16),
        };

        var test = new CSharpCodeFixTest<GlobalUsingsAllAnalyzer, GlobalUsingsAllCodeFixProvider, DefaultVerifier>
        {
            ReferenceAssemblies = ReferenceAssemblies.Net.Net90,
            CompilerDiagnostics = CompilerDiagnostics.None,
        };

        test.TestState.Sources.Add(source.NormalizeLineEndings());
        test.TestState.Sources.Add(("GlobalUsings.cs", globalUsingsSource.NormalizeLineEndings()));

        test.FixedState.Sources.Add(fixedSource.NormalizeLineEndings());
        test.FixedState.Sources.Add(("GlobalUsings.cs", fixedGlobalUsingsSource.NormalizeLineEndings()));

        test.ExpectedDiagnostics.AddRange(expected);
        test.TestState.AnalyzerConfigFiles.Add(("/.editorconfig", "root = true\n\n[*]\nend_of_line = lf\ndotnet_diagnostic.ATC220.exclude_common_namespaces = false\n"));

        await test.RunAsync();

        Assert.True(true);
    }

    [Fact]
    [SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
    public async Task FixUsing_RelativeUsingInsideNamespace_MovesFullyQualifiedNamespace()
    {
        // 'using Models;' inside 'namespace Company.Product' means Company.Product.Models
        const string source = """
                              namespace Company.Product
                              {
                                  using Models;

                                  public class Sample
                                  {
                                      public Customer? Customer { get; set; }
                                  }
                              }
                              """;

        const string modelsSource = """
                                    namespace Company.Product.Models
                                    {
                                        public class Customer
                                        {
                                        }
                                    }
                                    """;

        const string fixedSource = """
                                   namespace Company.Product
                                   {
                                       public class Sample
                                       {
                                           public Customer? Customer { get; set; }
                                       }
                                   }
                                   """;

        var test = CodeFixVerifier.CreateTest();

        test.TestState.Sources.Add(source.NormalizeLineEndings());
        test.TestState.Sources.Add(modelsSource.NormalizeLineEndings());

        test.FixedState.Sources.Add(fixedSource.NormalizeLineEndings());
        test.FixedState.Sources.Add(modelsSource.NormalizeLineEndings());
        test.FixedState.Sources.Add(("GlobalUsings.cs", "global using Company.Product.Models;"));

        test.ExpectedDiagnostics.Add(
            new DiagnosticResult("ATC220", DiagnosticSeverity.Warning)
                .WithSpan("/0/Test0.cs", 3, 5, 3, 18));

        await test.RunAsync();
    }

    [Fact]
    public Task FixUsing_AliasInGlobalUsingsIsNotADuplicate()
    {
        // 'global using Json = Newtonsoft.Json;' does not import the namespace, so it must still be added
        const string source = """
                              using Newtonsoft.Json;

                              public class Sample
                              {
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                   }
                                   """;

        const string globalUsingsSource = """
                                          global using System;
                                          global using Json = Newtonsoft.Json;
                                          """;

        const string fixedGlobalUsingsSource = """
                                               global using System;
                                               global using Newtonsoft.Json;
                                               global using Json = Newtonsoft.Json;
                                               """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC220",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 23),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource,
            fixedGlobalUsingsSource);
    }

    [Fact]
    public Task FixUsing_GlobalQualifiedThirdPartyUsing()
    {
        const string source = """
                              using global::Xunit;

                              public class Sample
                              {
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC220",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 21),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource: null,
            fixedGlobalUsingsSource: "global using Xunit;");
    }

    [Fact]
    public Task FixUsing_NamespaceStartingWithSystemText_SortedWithOtherNamespaces()
    {
        // 'SystemX' is not a System namespace, so it is not placed in the System group
        const string source = """
                              using SystemX.Tools;

                              public class Sample
                              {
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                   }
                                   """;

        const string globalUsingsSource = """
                                          global using System;
                                          global using Atc.Utilities;
                                          """;

        const string fixedGlobalUsingsSource = """
                                               global using System;
                                               global using Atc.Utilities;
                                               global using SystemX.Tools;
                                               """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC220",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 21),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource,
            fixedGlobalUsingsSource);
    }

    [Fact]
    public Task FixUsing_AllNamespaces_WhenExcludeCommonDisabled_FixAllSortsGlobalUsings()
    {
        const string source = """
                              using Xunit;
                              using System.Linq;
                              using MyCompany.Utilities;
                              using System;
                              using Microsoft.Extensions.Logging;
                              using static System.Math;
                              using Json = Newtonsoft.Json;

                              public class Sample
                              {
                              }
                              """;

        const string fixedSource = """
                                   using static System.Math;
                                   using Json = Newtonsoft.Json;

                                   public class Sample
                                   {
                                   }
                                   """;

        const string fixedGlobalUsingsSource = """
                                               global using System;
                                               global using System.Linq;
                                               global using Microsoft.Extensions.Logging;
                                               global using MyCompany.Utilities;
                                               global using Xunit;
                                               """;

        var expected = new[]
        {
            new DiagnosticResult("ATC220", DiagnosticSeverity.Warning).WithSpan(1, 1, 1, 13),
            new DiagnosticResult("ATC220", DiagnosticSeverity.Warning).WithSpan(2, 1, 2, 19),
            new DiagnosticResult("ATC220", DiagnosticSeverity.Warning).WithSpan(3, 1, 3, 27),
            new DiagnosticResult("ATC220", DiagnosticSeverity.Warning).WithSpan(4, 1, 4, 14),
            new DiagnosticResult("ATC220", DiagnosticSeverity.Warning).WithSpan(5, 1, 5, 36),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource: null,
            fixedGlobalUsingsSource,
            editorConfigOptions: "dotnet_diagnostic.ATC220.exclude_common_namespaces = false\n");
    }
}