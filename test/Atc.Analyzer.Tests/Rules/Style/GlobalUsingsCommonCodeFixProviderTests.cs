namespace Atc.Analyzer.Tests.Rules.Style;

#pragma warning disable SA1135 // Using directives must be qualified
using CodeFixVerifier = GlobalUsingsCodeFixVerifier<GlobalUsingsCommonAnalyzer, GlobalUsingsCommonCodeFixProvider>;
#pragma warning restore SA1135 // Using directives must be qualified

[SuppressMessage("", "AsyncFixer01:The method does not need to use async/await", Justification = "OK - Test code")]
public sealed class GlobalUsingsCommonCodeFixProviderTests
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
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 14),
        };

        // GlobalUsings.cs does not exist, so it is created
        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource: null,
            fixedGlobalUsingsSource: "global using System;");
    }

    [Fact]
    public Task FixUsing_MoveSystemCollectionsGeneric()
    {
        const string source = """
                              using System.Collections.Generic;

                              public class Sample
                              {
                                  public static List<string> GetList() => new();
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static List<string> GetList() => new();
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 34),
        };

        // GlobalUsings.cs does not exist, so it is created
        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource: null,
            fixedGlobalUsingsSource: "global using System.Collections.Generic;");
    }

    [Fact]
    public Task FixUsing_MoveSystemLinq()
    {
        const string source = """
                              using System.Linq;

                              public class Sample
                              {
                                  public static int GetCount(int[] values) => values.Count();
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static int GetCount(int[] values) => values.Count();
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 19),
        };

        // GlobalUsings.cs does not exist, so it is created
        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource: null,
            fixedGlobalUsingsSource: "global using System.Linq;");
    }

    [Fact]
    public Task FixUsing_MoveMicrosoftNamespace()
    {
        const string source = """
                              using Microsoft.Extensions.Logging;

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
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 36),
        };

        // GlobalUsings.cs does not exist, so it is created
        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource: null,
            fixedGlobalUsingsSource: "global using Microsoft.Extensions.Logging;");
    }

    [Fact]
    public Task FixUsing_MoveAtcNamespace()
    {
        const string source = """
                              using Atc.Utilities;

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
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 21),
        };

        // GlobalUsings.cs does not exist, so it is created
        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource: null,
            fixedGlobalUsingsSource: "global using Atc.Utilities;");
    }

    [Fact]
    public Task FixUsing_MoveMultipleSystemUsings()
    {
        const string source = """
                              using System;
                              using System.Collections.Generic;
                              using System.Linq;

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
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 14),
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(2, 1, 2, 34),
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 1, 3, 19),
        };

        const string fixedGlobalUsingsSource = """
                                               global using System;
                                               global using System.Collections.Generic;
                                               global using System.Linq;
                                               """;

        // GlobalUsings.cs does not exist, so it is created
        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource: null,
            fixedGlobalUsingsSource);
    }

    [Fact]
    public Task FixUsing_PreserveThirdPartyUsings()
    {
        const string source = """
                              using System;
                              using Xunit;

                              public class Sample
                              {
                              }
                              """;

        const string fixedSource = """
                                   using Xunit;

                                   public class Sample
                                   {
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 14),
        };

        // GlobalUsings.cs does not exist, so it is created
        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource: null,
            fixedGlobalUsingsSource: "global using System;");
    }

    [Fact]
    public Task FixUsing_MixedSystemAndThirdPartyUsings()
    {
        const string source = """
                              using System;
                              using Xunit;
                              using System.Collections.Generic;
                              using FluentAssertions;

                              public class Sample
                              {
                              }
                              """;

        const string fixedSource = """
                                   using Xunit;
                                   using FluentAssertions;

                                   public class Sample
                                   {
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 14),
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 1, 3, 34),
        };

        const string fixedGlobalUsingsSource = """
                                               global using System;
                                               global using System.Collections.Generic;
                                               """;

        // GlobalUsings.cs does not exist, so it is created
        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource: null,
            fixedGlobalUsingsSource);
    }

    [Fact]
    public async Task FixUsing_OrderingSystemNamespacesFirst()
    {
        // Test that System namespaces are placed before all other namespaces in GlobalUsings.cs
        const string source = """
                              using Xunit;
                              using System.Linq;

                              public class Sample
                              {
                              }
                              """;

        const string fixedSource = """
                                   using Xunit;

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
                                               global using System.Linq;
                                               global using Atc.Utilities;
                                               global using Microsoft.Extensions.Logging;
                                               global using Newtonsoft.Json;
                                               """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(2, 1, 2, 19),
        };

        var test = new CSharpCodeFixTest<GlobalUsingsCommonAnalyzer, GlobalUsingsCommonCodeFixProvider, DefaultVerifier>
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
                              using Xunit;

                              public class Sample
                              {
                              }
                              """;

        const string fixedSource = """
                                   using Xunit;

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
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 19),
        };

        var test = new CSharpCodeFixTest<GlobalUsingsCommonAnalyzer, GlobalUsingsCommonCodeFixProvider, DefaultVerifier>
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
    public async Task FixUsing_OrderingNonSystemNamespacesAlphabetically()
    {
        // Test that non-System namespaces are sorted alphabetically after System namespaces
        const string source = """
                              using Atc.Data;
                              using Xunit;

                              public class Sample
                              {
                              }
                              """;

        const string fixedSource = """
                                   using Xunit;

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
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 16),
        };

        var test = new CSharpCodeFixTest<GlobalUsingsCommonAnalyzer, GlobalUsingsCommonCodeFixProvider, DefaultVerifier>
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
    public Task FixUsing_KeepsFileHeaderComment()
    {
        const string source = """
                              // Copyright (c) MyCompany. All rights reserved.
                              // Licensed under the MIT license.
                              using System;

                              namespace MyCompany.Sample;

                              public class Sample
                              {
                              }
                              """;

        const string fixedSource = """
                                   // Copyright (c) MyCompany. All rights reserved.
                                   // Licensed under the MIT license.

                                   namespace MyCompany.Sample;

                                   public class Sample
                                   {
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 1, 3, 14),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource: "global using System.Linq;",
            fixedGlobalUsingsSource: "global using System;\nglobal using System.Linq;");
    }

    [Fact]
    public Task FixUsing_KeepsFileHeaderComment_WhenOtherUsingsRemain()
    {
        const string source = """
                              // Copyright (c) MyCompany. All rights reserved.

                              using System;

                              using Xunit;

                              public class Sample
                              {
                              }
                              """;

        const string fixedSource = """
                                   // Copyright (c) MyCompany. All rights reserved.

                                   using Xunit;

                                   public class Sample
                                   {
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 1, 3, 14),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource: null,
            fixedGlobalUsingsSource: "global using System;");
    }

    [Fact]
    public Task FixUsing_AllUsingsRemoved_KeepsCommentLinesAboveType()
    {
        // The comment lines must stay on their own lines (they must not comment out the class)
        const string source = """
                              using System;

                              // The sample class.
                              // It has no members.
                              public class Sample
                              {
                              }
                              """;

        const string fixedSource = """
                                   // The sample class.
                                   // It has no members.
                                   public class Sample
                                   {
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 14),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource: null,
            fixedGlobalUsingsSource: "global using System;");
    }

    [Fact]
    public Task FixUsing_KeepsNullableDirective()
    {
        const string source = """
                              #nullable enable
                              using System;

                              public class Sample
                              {
                              }
                              """;

        const string fixedSource = """
                                   #nullable enable

                                   public class Sample
                                   {
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(2, 1, 2, 14),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource: null,
            fixedGlobalUsingsSource: "global using System;");
    }

    [Fact]
    public Task FixUsing_KeepsRegionDirectivesBalanced()
    {
        const string source = """
                              #region Usings
                              using System;
                              using System.Linq;
                              #endregion

                              public class Sample
                              {
                              }
                              """;

        const string fixedSource = """
                                   #region Usings
                                   #endregion

                                   public class Sample
                                   {
                                   }
                                   """;

        const string fixedGlobalUsingsSource = """
                                               global using System;
                                               global using System.Linq;
                                               """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(2, 1, 2, 14),
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 1, 3, 19),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource: null,
            fixedGlobalUsingsSource);
    }

    [Fact]
    public Task FixUsing_UsingInsideBlockNamespace_NoBlankLineAfterBrace()
    {
        const string source = """
                              namespace MyCompany.Sample
                              {
                                  using System;

                                  public class Sample
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   namespace MyCompany.Sample
                                   {
                                       public class Sample
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 5, 3, 18),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource: null,
            fixedGlobalUsingsSource: "global using System;");
    }

    [Fact]
    public Task FixUsing_UsingInsideBlockNamespace_KeepsThirdPartyUsing()
    {
        const string source = """
                              namespace MyCompany.Sample
                              {
                                  using System;
                                  using Xunit;
                                  using System.Linq;

                                  public class Sample
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   namespace MyCompany.Sample
                                   {
                                       using Xunit;

                                       public class Sample
                                       {
                                       }
                                   }
                                   """;

        const string fixedGlobalUsingsSource = """
                                               global using System;
                                               global using System.Linq;
                                               global using System.Text;
                                               """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 5, 3, 18),
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(5, 5, 5, 23),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource: "global using System.Text;",
            fixedGlobalUsingsSource);
    }

    [Fact]
    public Task FixUsing_UsingInsideFileScopedNamespace()
    {
        const string source = """
                              namespace MyCompany.Sample;

                              using System;

                              public class Sample
                              {
                              }
                              """;

        const string fixedSource = """
                                   namespace MyCompany.Sample;

                                   public class Sample
                                   {
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 1, 3, 14),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource: null,
            fixedGlobalUsingsSource: "global using System;");
    }

    [Fact]
    public Task FixUsing_GlobalQualifiedUsing_AddedWithoutGlobalQualifier()
    {
        const string source = """
                              using global::System.Text;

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
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 27),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource: "global using System;",
            fixedGlobalUsingsSource: "global using System;\nglobal using System.Text;");
    }

    [Fact]
    public Task FixUsing_AlreadyInGlobalUsings_NotDuplicated()
    {
        const string source = """
                              using System.Linq;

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
                                          global using System.Linq;
                                          """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 19),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource,
            fixedGlobalUsingsSource: globalUsingsSource);
    }

    [Fact]
    public Task FixUsing_GlobalQualifiedEntryInGlobalUsings_NotDuplicated()
    {
        const string source = """
                              using System.Linq;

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
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 19),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource: "global using global::System.Linq;",
            fixedGlobalUsingsSource: "global using global::System.Linq;");
    }

    [Fact]
    [SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
    public async Task FixUsing_GlobalUsingsInSubfolderWithDifferentCase()
    {
        const string source = """
                              using System;

                              public class Sample
                              {
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                   }
                                   """;

        var test = CodeFixVerifier.CreateTest();

        test.TestState.Sources.Add(source.NormalizeLineEndings());
        test.TestState.Sources.Add(("/0/Properties/globalusings.cs", "global using System.Linq;"));

        test.FixedState.Sources.Add(fixedSource.NormalizeLineEndings());
        test.FixedState.Sources.Add(("/0/Properties/globalusings.cs", "global using System;\nglobal using System.Linq;"));

        test.ExpectedDiagnostics.Add(
            new DiagnosticResult("ATC221", DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 14));

        await test.RunAsync();
    }

    [Fact]
    public Task FixUsing_KeepsGlobalUsingsFileHeaderAtTop()
    {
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
                                          // Global usings for the project.

                                          global using Microsoft.Extensions.Logging;
                                          """;

        const string fixedGlobalUsingsSource = """
                                               // Global usings for the project.

                                               global using Atc.Data;
                                               global using Microsoft.Extensions.Logging;
                                               """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 16),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource,
            fixedGlobalUsingsSource);
    }

    [Fact]
    public Task FixUsing_KeepsCommentsStaticAndAliasUsingsInGlobalUsings()
    {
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
                                          global using System; // Core types
                                          global using System.Linq;
                                          global using Microsoft.Extensions.Logging;
                                          global using static System.Math;
                                          global using Json = Newtonsoft.Json;
                                          """;

        const string fixedGlobalUsingsSource = """
                                               global using System; // Core types
                                               global using System.Linq;
                                               global using Atc.Data;
                                               global using Microsoft.Extensions.Logging;
                                               global using static System.Math;
                                               global using Json = Newtonsoft.Json;
                                               """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 16),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource,
            fixedGlobalUsingsSource);
    }

    [Fact]
    public Task FixUsing_KeepsFinalNewLineInGlobalUsings()
    {
        const string source = """
                              using System;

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
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 14),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource: "global using System.Linq;\nglobal using Xunit;\n",
            fixedGlobalUsingsSource: "global using System;\nglobal using System.Linq;\nglobal using Xunit;\n");
    }

    [Fact]
    public Task FixUsing_KeepsContentAfterUsingsInGlobalUsings()
    {
        const string source = """
                              using System;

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

                                          [assembly: System.CLSCompliant(false)]
                                          """;

        const string fixedGlobalUsingsSource = """
                                               global using System;
                                               global using System.Linq;

                                               [assembly: System.CLSCompliant(false)]
                                               """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 14),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource,
            fixedGlobalUsingsSource);
    }

    [Fact]
    public Task FixUsing_GlobalUsingsWithOnlyComment()
    {
        const string source = """
                              using System;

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
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 14),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource: "// Global usings for the project.",
            fixedGlobalUsingsSource: "// Global usings for the project.\nglobal using System;");
    }

    [Fact]
    public Task FixUsing_KeepsBlankLinesBetweenGroupsInGlobalUsings()
    {
        const string source = """
                              using System.Text;
                              using Atc.Data;
                              using Microsoft.AspNetCore.Http;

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
                                          global using System.Linq;

                                          global using Atc.Utilities;

                                          global using Microsoft.Extensions.Logging;
                                          """;

        const string fixedGlobalUsingsSource = """
                                               global using System;
                                               global using System.Linq;
                                               global using System.Text;

                                               global using Atc.Data;
                                               global using Atc.Utilities;

                                               global using Microsoft.AspNetCore.Http;
                                               global using Microsoft.Extensions.Logging;
                                               """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 19),
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(2, 1, 2, 16),
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 1, 3, 33),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource,
            fixedGlobalUsingsSource);
    }

    [Fact]
    [SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
    public async Task FixUsing_UsesSourceLineEndings_WhenGlobalUsingsHasSingleLine()
    {
        // GlobalUsings.cs has no line break to copy, so the source file's CRLF is used
        var test = CodeFixVerifier.CreateTest();

        test.TestState.Sources.Add("using System;\r\n\r\npublic class Sample\r\n{\r\n}");
        test.TestState.Sources.Add(("GlobalUsings.cs", "global using System.Linq;"));

        test.FixedState.Sources.Add("public class Sample\r\n{\r\n}");
        test.FixedState.Sources.Add(("GlobalUsings.cs", "global using System;\r\nglobal using System.Linq;"));

        test.ExpectedDiagnostics.Add(
            new DiagnosticResult("ATC221", DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 14));

        await test.RunAsync();
    }

    [Fact]
    [SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
    public async Task FixUsing_CreatesGlobalUsingsWithSourceLineEndings()
    {
        var test = CodeFixVerifier.CreateTest();

        test.TestState.Sources.Add("using System;\r\nusing System.Linq;\r\n\r\npublic class Sample\r\n{\r\n}");

        test.FixedState.Sources.Add("public class Sample\r\n{\r\n}");
        test.FixedState.Sources.Add(("GlobalUsings.cs", "global using System;\r\nglobal using System.Linq;"));

        test.ExpectedDiagnostics.Add(
            new DiagnosticResult("ATC221", DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 14));
        test.ExpectedDiagnostics.Add(
            new DiagnosticResult("ATC221", DiagnosticSeverity.Warning)
                .WithSpan(2, 1, 2, 19));

        await test.RunAsync();
    }

    [Fact]
    [SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
    public async Task FixUsing_MultipleDocuments_AllUsingsMovedToExistingGlobalUsings()
    {
        const string source1 = """
                               using System;
                               using System.Text;
                               using Microsoft.Extensions.Logging;
                               using Atc.Utilities;

                               public class Sample
                               {
                               }
                               """;

        const string source2 = """
                               using System.IO;
                               using Xunit;

                               public class Other
                               {
                               }
                               """;

        const string fixedSource1 = """
                                    public class Sample
                                    {
                                    }
                                    """;

        const string fixedSource2 = """
                                    using Xunit;

                                    public class Other
                                    {
                                    }
                                    """;

        const string globalUsingsSource = """
                                          global using System.Linq;
                                          global using Xunit.Abstractions;
                                          """;

        const string fixedGlobalUsingsSource = """
                                               global using System;
                                               global using System.IO;
                                               global using System.Linq;
                                               global using System.Text;
                                               global using Atc.Utilities;
                                               global using Microsoft.Extensions.Logging;
                                               global using Xunit.Abstractions;
                                               """;

        var test = CodeFixVerifier.CreateTest();

        test.TestState.Sources.Add(source1.NormalizeLineEndings());
        test.TestState.Sources.Add(source2.NormalizeLineEndings());
        test.TestState.Sources.Add(("GlobalUsings.cs", globalUsingsSource.NormalizeLineEndings()));

        test.FixedState.Sources.Add(fixedSource1.NormalizeLineEndings());
        test.FixedState.Sources.Add(fixedSource2.NormalizeLineEndings());
        test.FixedState.Sources.Add(("GlobalUsings.cs", fixedGlobalUsingsSource.NormalizeLineEndings()));

        test.ExpectedDiagnostics.AddRange(
        [
            new DiagnosticResult("ATC221", DiagnosticSeverity.Warning).WithSpan("/0/Test0.cs", 1, 1, 1, 14),
            new DiagnosticResult("ATC221", DiagnosticSeverity.Warning).WithSpan("/0/Test0.cs", 2, 1, 2, 19),
            new DiagnosticResult("ATC221", DiagnosticSeverity.Warning).WithSpan("/0/Test0.cs", 3, 1, 3, 36),
            new DiagnosticResult("ATC221", DiagnosticSeverity.Warning).WithSpan("/0/Test0.cs", 4, 1, 4, 21),
            new DiagnosticResult("ATC221", DiagnosticSeverity.Warning).WithSpan("/0/Test1.cs", 1, 1, 1, 17),
        ]);

        await test.RunAsync();
    }

    [Fact]
    [SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
    public async Task FixUsing_MultipleDocuments_CreatesOneGlobalUsings()
    {
        const string source1 = """
                               using System;
                               using System.Linq;

                               public class Sample
                               {
                               }
                               """;

        const string source2 = """
                               using System.Text;
                               using System;

                               public class Other
                               {
                               }
                               """;

        const string fixedSource1 = """
                                    public class Sample
                                    {
                                    }
                                    """;

        const string fixedSource2 = """
                                    public class Other
                                    {
                                    }
                                    """;

        const string fixedGlobalUsingsSource = """
                                               global using System;
                                               global using System.Linq;
                                               global using System.Text;
                                               """;

        var test = CodeFixVerifier.CreateTest();

        test.TestState.Sources.Add(source1.NormalizeLineEndings());
        test.TestState.Sources.Add(source2.NormalizeLineEndings());

        test.FixedState.Sources.Add(fixedSource1.NormalizeLineEndings());
        test.FixedState.Sources.Add(fixedSource2.NormalizeLineEndings());
        test.FixedState.Sources.Add(("GlobalUsings.cs", fixedGlobalUsingsSource.NormalizeLineEndings()));

        test.ExpectedDiagnostics.AddRange(
        [
            new DiagnosticResult("ATC221", DiagnosticSeverity.Warning).WithSpan("/0/Test0.cs", 1, 1, 1, 14),
            new DiagnosticResult("ATC221", DiagnosticSeverity.Warning).WithSpan("/0/Test0.cs", 2, 1, 2, 19),
            new DiagnosticResult("ATC221", DiagnosticSeverity.Warning).WithSpan("/0/Test1.cs", 1, 1, 1, 19),
            new DiagnosticResult("ATC221", DiagnosticSeverity.Warning).WithSpan("/0/Test1.cs", 2, 1, 2, 14),
        ]);

        await test.RunAsync();
    }

    [Fact]
    [SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
    public async Task FixUsing_MultipleProjects_EachProjectUsesItsOwnGlobalUsings()
    {
        const string source = """
                              using System;

                              public class Sample
                              {
                              }
                              """;

        const string otherSource = """
                                   using System.Text;

                                   public class Other
                                   {
                                   }
                                   """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                   }
                                   """;

        const string fixedOtherSource = """
                                        public class Other
                                        {
                                        }
                                        """;

        var test = CodeFixVerifier.CreateTest();

        test.TestState.Sources.Add(source.NormalizeLineEndings());
        test.TestState.Sources.Add(("GlobalUsings.cs", "global using System.Linq;"));
        test.TestState.AdditionalProjects["OtherProject"].Sources.Add(("/OtherProject/Other.cs", otherSource.NormalizeLineEndings()));

        test.FixedState.Sources.Add(fixedSource.NormalizeLineEndings());
        test.FixedState.Sources.Add(("GlobalUsings.cs", "global using System;\nglobal using System.Linq;"));
        test.FixedState.AdditionalProjects["OtherProject"].Sources.Add(("/OtherProject/Other.cs", fixedOtherSource.NormalizeLineEndings()));
        test.FixedState.AdditionalProjects["OtherProject"].Sources.Add(("/OtherProject/GlobalUsings.cs", "global using System.Text;"));

        test.ExpectedDiagnostics.AddRange(
        [
            new DiagnosticResult("ATC221", DiagnosticSeverity.Warning).WithSpan("/0/Test0.cs", 1, 1, 1, 14),
            new DiagnosticResult("ATC221", DiagnosticSeverity.Warning).WithSpan("/OtherProject/Other.cs", 1, 1, 1, 19),
        ]);

        await test.RunAsync();
    }

    [Fact]
    public Task FixUsing_GlobalUsingsWithConditionalBlock_InsertsOutsideBlockWithoutReordering()
    {
        // Sorting System.Linq after System.Buffers would put it inside the #if block
        const string source = """
                              using System.Linq;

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
                                          #if !NEVER_DEFINED
                                          global using System.Buffers;
                                          #endif
                                          global using Xunit;
                                          """;

        const string fixedGlobalUsingsSource = """
                                               global using System;
                                               global using System.Linq;
                                               #if !NEVER_DEFINED
                                               global using System.Buffers;
                                               #endif
                                               global using Xunit;
                                               """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 19),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource,
            fixedGlobalUsingsSource);
    }

    [Fact]
    public Task FixUsing_GlobalUsingsEntirelyConditional_NoFixOffered()
    {
        // Every position in GlobalUsings.cs is inside the #if block, so the using cannot be moved without becoming conditional
        const string source = """
                              using System.Linq;

                              public class Sample
                              {
                              }
                              """;

        const string globalUsingsSource = """
                                          #if !NEVER_DEFINED
                                          global using System;
                                          #endif
                                          """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 19),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            source,
            globalUsingsSource,
            globalUsingsSource);
    }

    [Fact]
    public Task FixUsing_GlobalUsingsInsideRegion_SortsAsUsual()
    {
        // A region around all global usings does not affect compilation, so the usings are sorted as usual
        const string source = """
                              using System.Linq;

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
                                          #region Global usings
                                          global using System;
                                          global using Xunit;
                                          #endregion
                                          """;

        const string fixedGlobalUsingsSource = """
                                               #region Global usings
                                               global using System;
                                               global using System.Linq;
                                               global using Xunit;
                                               #endregion
                                               """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 19),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource,
            fixedGlobalUsingsSource);
    }

    [Fact]
    public Task FixUsing_NamespaceOnlyImportedInsideConditionalBlock_NoFixOffered()
    {
        // GlobalUsings.cs only imports System.Linq when the condition is true; removing the using would break the other builds
        const string source = """
                              using System.Linq;

                              public class Sample
                              {
                              }
                              """;

        const string fixedSource = """
                                   using System.Linq;

                                   public class Sample
                                   {
                                   }
                                   """;

        const string globalUsingsSource = """
                                          global using System;
                                          #if !NEVER_DEFINED
                                          global using System.Linq;
                                          #endif
                                          """;

        const string fixedGlobalUsingsSource = """
                                               global using System;
                                               #if !NEVER_DEFINED
                                               global using System.Linq;
                                               #endif
                                               """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 19),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource,
            fixedGlobalUsingsSource);
    }

    [Fact]
    public Task FixUsing_TrailingCommentMovesToNewGlobalUsing()
    {
        // The comment at the end of the using line moves with it
        const string source = """
                              using System.Linq; // Needed for Where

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
                                          global using Xunit;
                                          """;

        const string fixedGlobalUsingsSource = """
                                               global using System;
                                               global using System.Linq; // Needed for Where
                                               global using Xunit;
                                               """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 19),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource,
            fixedGlobalUsingsSource);
    }

    [Fact]
    public Task FixUsing_TrailingCommentMovesToCreatedGlobalUsings()
    {
        // The comment at the end of the using line moves with it to the new GlobalUsings.cs
        const string source = """
                              using System.Linq; // Needed for Where

                              public class Sample
                              {
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                   }
                                   """;

        const string fixedGlobalUsingsSource = """
                                               global using System.Linq; // Needed for Where
                                               """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 19),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource: null,
            fixedGlobalUsingsSource);
    }

    [Fact]
    public Task FixUsing_TrailingCommentAddedToExistingGlobalUsingWithoutComment()
    {
        // GlobalUsings.cs already imports System.Linq, so only the comment is added to its line
        const string source = """
                              using System.Linq; // Needed for Where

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
                                          global using System.Linq;
                                          """;

        const string fixedGlobalUsingsSource = """
                                               global using System;
                                               global using System.Linq; // Needed for Where
                                               """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 19),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource,
            fixedGlobalUsingsSource);
    }

    [Fact]
    public Task FixUsing_TrailingCommentNotAddedToExistingGlobalUsingWithComment()
    {
        // GlobalUsings.cs already imports System.Linq with its own comment, which is kept
        const string source = """
                              using System.Linq; // Needed for Where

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
                                          global using System.Linq; // LINQ everywhere
                                          """;

        const string fixedGlobalUsingsSource = """
                                               global using System;
                                               global using System.Linq; // LINQ everywhere
                                               """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC221",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 19),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(
            source,
            expected,
            fixedSource,
            globalUsingsSource,
            fixedGlobalUsingsSource);
    }

    [Fact]
    [SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
    public async Task FixUsing_SkipsNamespaceOnlyImportedInsideConditionalBlock_MovesOthers()
    {
        // System.Linq stays (GlobalUsings.cs only imports it in some builds); System.Text is added above the #if block
        const string source = """
                              using System.Linq;
                              using System.Text;

                              public class Sample
                              {
                              }
                              """;

        const string fixedSource = """
                                   using System.Linq;

                                   public class Sample
                                   {
                                   }
                                   """;

        const string globalUsingsSource = """
                                          global using System;
                                          #if !NEVER_DEFINED
                                          global using System.Linq;
                                          #endif
                                          """;

        const string fixedGlobalUsingsSource = """
                                               global using System;
                                               global using System.Text;
                                               #if !NEVER_DEFINED
                                               global using System.Linq;
                                               #endif
                                               """;

        var test = CodeFixVerifier.CreateTest();

        test.TestState.Sources.Add(source.NormalizeLineEndings());
        test.TestState.Sources.Add((CodeFixVerifier.GlobalUsingsFileName, globalUsingsSource.NormalizeLineEndings()));

        test.FixedState.Sources.Add(fixedSource.NormalizeLineEndings());
        test.FixedState.Sources.Add((CodeFixVerifier.GlobalUsingsFileName, fixedGlobalUsingsSource.NormalizeLineEndings()));

        test.ExpectedDiagnostics.Add(
            new DiagnosticResult("ATC221", DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 19));
        test.ExpectedDiagnostics.Add(
            new DiagnosticResult("ATC221", DiagnosticSeverity.Warning)
                .WithSpan(2, 1, 2, 19));

        test.FixedState.ExpectedDiagnostics.Add(
            new DiagnosticResult("ATC221", DiagnosticSeverity.Warning)
                .WithSpan(1, 1, 1, 19));

        await test.RunAsync();
    }
}