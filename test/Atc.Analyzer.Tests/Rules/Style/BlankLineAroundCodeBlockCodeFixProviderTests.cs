namespace Atc.Analyzer.Tests.Rules.Style;

#pragma warning disable SA1135 // Using directives must be qualified
using CodeFixVerifier = CSharpCodeFixVerifier<BlankLineAroundCodeBlockAnalyzer, BlankLineAroundCodeBlockCodeFixProvider>;
#pragma warning restore SA1135 // Using directives must be qualified

[SuppressMessage("", "AsyncFixer01:The method does not need to use async/await", Justification = "OK - Test code")]
public sealed class BlankLineAroundCodeBlockCodeFixProviderTests
{
    [Fact]
    public async Task Fix_AddBlankLinesAroundTryCatch()
    {
        const string source = """
                              using System.Threading.Tasks;

                              public class Sample
                              {
                                  public bool IsBusy { get; set; }

                                  public async Task MyMethod1()
                                  {
                                      IsBusy = true;
                                      try
                                      {
                                          await Task.Delay(100);
                                      }
                                      catch
                                      {
                                      }
                                      IsBusy = false;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.Threading.Tasks;

                                   public class Sample
                                   {
                                       public bool IsBusy { get; set; }

                                       public async Task MyMethod1()
                                       {
                                           IsBusy = true;

                                           try
                                           {
                                               await Task.Delay(100);
                                           }
                                           catch
                                           {
                                           }

                                           IsBusy = false;
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(10, 9, 16, 10),
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(17, 9, 17, 24),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_AddBlankLinesAroundIf()
    {
        const string source = """
                              using System.Threading.Tasks;

                              public class Sample
                              {
                                  public bool IsBusy { get; set; }

                                  public async Task MyMethod2()
                                  {
                                      IsBusy = true;
                                      if (true)
                                      {
                                          await Task.Delay(100);
                                      }
                                      IsBusy = false;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.Threading.Tasks;

                                   public class Sample
                                   {
                                       public bool IsBusy { get; set; }

                                       public async Task MyMethod2()
                                       {
                                           IsBusy = true;

                                           if (true)
                                           {
                                               await Task.Delay(100);
                                           }

                                           IsBusy = false;
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(10, 9, 13, 10),
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(14, 9, 14, 24),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_PreservesCommentAboveStatement()
    {
        const string source = """
                              public class Sample
                              {
                                  public int Method(int value)
                                  {
                                      while (value > 10)
                                      {
                                          value--;
                                      }
                                      // Return the result
                                      return value;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public int Method(int value)
                                       {
                                           while (value > 10)
                                           {
                                               value--;
                                           }

                                           // Return the result
                                           return value;
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(10, 9, 10, 22),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_InsideSwitchSection()
    {
        const string source = """
                              public class Sample
                              {
                                  public int Method(int value)
                                  {
                                      switch (value)
                                      {
                                          case 1:
                                              System.Console.WriteLine(value);
                                              if (value > 1)
                                              {
                                                  value = 3;
                                              }
                                              break;
                                      }

                                      return value;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public int Method(int value)
                                       {
                                           switch (value)
                                           {
                                               case 1:
                                                   System.Console.WriteLine(value);

                                                   if (value > 1)
                                                   {
                                                       value = 3;
                                                   }

                                                   break;
                                           }

                                           return value;
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(9, 17, 12, 18),
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(13, 17, 13, 23),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_CommentDirectlyBeforeTryAndAfterCatch()
    {
        const string source = """
                              using System.Threading.Tasks;

                              public class Sample
                              {
                                  public bool IsBusy { get; set; }

                                  public async Task MyMethod1()
                                  {
                                      IsBusy = true;
                                      // Here is my try part...
                                      try
                                      {
                                          await Task.Delay(100);
                                      }
                                      catch
                                      {
                                      }
                                      // Reset the busy flag
                                      IsBusy = false;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.Threading.Tasks;

                                   public class Sample
                                   {
                                       public bool IsBusy { get; set; }

                                       public async Task MyMethod1()
                                       {
                                           IsBusy = true;

                                           // Here is my try part...
                                           try
                                           {
                                               await Task.Delay(100);
                                           }
                                           catch
                                           {
                                           }

                                           // Reset the busy flag
                                           IsBusy = false;
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(11, 9, 17, 10),
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(19, 9, 19, 24),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_MultipleCommentLinesDirectlyBeforeIf()
    {
        const string source = """
                              public class Sample
                              {
                                  public int Method(int value)
                                  {
                                      value++;
                                      // First comment line
                                      // Second comment line
                                      if (value > 10)
                                      {
                                          value--;
                                      }

                                      return value;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public int Method(int value)
                                       {
                                           value++;

                                           // First comment line
                                           // Second comment line
                                           if (value > 10)
                                           {
                                               value--;
                                           }

                                           return value;
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(8, 9, 11, 10),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_BlockCommentDirectlyBeforeWhile()
    {
        const string source = """
                              public class Sample
                              {
                                  public int Method(int value)
                                  {
                                      value++;
                                      /* Count down
                                         to ten */
                                      while (value > 10)
                                      {
                                          value--;
                                      }

                                      return value;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public int Method(int value)
                                       {
                                           value++;

                                           /* Count down
                                              to ten */
                                           while (value > 10)
                                           {
                                               value--;
                                           }

                                           return value;
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(8, 9, 11, 10),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_KeepsPragmaDirectives()
    {
        const string source = """
                              public class Sample
                              {
                                  public int Method(int value)
                                  {
                                      value++;
                              #pragma warning disable CS0162
                                      if (value > 10)
                                      {
                                          value--;
                                      }
                              #pragma warning restore CS0162
                                      return value;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public int Method(int value)
                                       {
                                           value++;

                                   #pragma warning disable CS0162
                                           if (value > 10)
                                           {
                                               value--;
                                           }
                                   #pragma warning restore CS0162

                                           return value;
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(7, 9, 10, 10),
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(12, 9, 12, 22),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_KeepsXmlDocComment()
    {
        const string source = """
                              public class Sample
                              {
                                  public int Method(int value)
                                  {
                                      value++;
                                      /// <summary>Documentation style comment.</summary>
                                      if (value > 10)
                                      {
                                          value--;
                                      }

                                      return value;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public int Method(int value)
                                       {
                                           value++;

                                           /// <summary>Documentation style comment.</summary>
                                           if (value > 10)
                                           {
                                               value--;
                                           }

                                           return value;
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(7, 9, 10, 10),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_KeepsInactivePreprocessorCode()
    {
        const string source = """
                              public class Sample
                              {
                                  public int Method(int value)
                                  {
                                      value++;
                              #if NEVER_DEFINED
                                      value = 0;
                              #endif
                                      while (value > 10)
                                      {
                                          value--;
                                      }

                                      return value;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public int Method(int value)
                                       {
                                           value++;

                                   #if NEVER_DEFINED
                                           value = 0;
                                   #endif
                                           while (value > 10)
                                           {
                                               value--;
                                           }

                                           return value;
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(9, 9, 12, 10),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_AfterTrailingCommentOnClosingBrace()
    {
        const string source = """
                              public class Sample
                              {
                                  public int Method(int value)
                                  {
                                      value++;

                                      if (value > 10)
                                      {
                                          value--;
                                      } // end if
                                      return value;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public int Method(int value)
                                       {
                                           value++;

                                           if (value > 10)
                                           {
                                               value--;
                                           } // end if

                                           return value;
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(11, 9, 11, 22),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_WithTabIndentation()
    {
        var source = """
                     public class Sample
                     {
                         public int Method(int value)
                         {
                             value++;
                             if (value > 10)
                             {
                                 value--;
                             }
                             return value;
                         }
                     }
                     """.Replace("    ", "\t", StringComparison.Ordinal);

        var fixedSource = """
                          public class Sample
                          {
                              public int Method(int value)
                              {
                                  value++;

                                  if (value > 10)
                                  {
                                      value--;
                                  }

                                  return value;
                              }
                          }
                          """.Replace("    ", "\t", StringComparison.Ordinal);

        var expected = new[]
        {
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(6, 3, 9, 4),
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(10, 3, 10, 16),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_KeepsCrLfLineEndings()
    {
        var source = """
                     public class Sample
                     {
                         public int Method(int value)
                         {
                             value++;
                             // Comment
                             if (value > 10)
                             {
                                 value--;
                             }
                             return value;
                         }
                     }
                     """.ReplaceLineEndings("\r\n");

        var fixedSource = """
                          public class Sample
                          {
                              public int Method(int value)
                              {
                                  value++;

                                  // Comment
                                  if (value > 10)
                                  {
                                      value--;
                                  }

                                  return value;
                              }
                          }
                          """.ReplaceLineEndings("\r\n");

        var expected = new[]
        {
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(7, 9, 10, 10),
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(11, 9, 11, 22),
        };

        await VerifyCodeFixWithoutLineEndingNormalizationAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_FixAllInOneBlock()
    {
        const string source = """
                              public class Sample
                              {
                                  public int Method(int value)
                                  {
                                      value++;
                                      if (value > 10)
                                      {
                                          value--;
                                      }
                                      value++;
                                      while (value > 20)
                                      {
                                          value--;
                                      }
                                      value++;
                                      do
                                      {
                                          value--;
                                      }
                                      while (value > 30);
                                      return value;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public int Method(int value)
                                       {
                                           value++;

                                           if (value > 10)
                                           {
                                               value--;
                                           }

                                           value++;

                                           while (value > 20)
                                           {
                                               value--;
                                           }

                                           value++;

                                           do
                                           {
                                               value--;
                                           }
                                           while (value > 30);

                                           return value;
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(6, 9, 9, 10),
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(10, 9, 10, 17),
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(11, 9, 14, 10),
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(15, 9, 15, 17),
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(16, 9, 20, 28),
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(21, 9, 21, 22),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_DeconstructionForeach()
    {
        const string source = """
                              using System.Collections.Generic;

                              public class Sample
                              {
                                  public int Method(Dictionary<string, int> items)
                                  {
                                      var total = 0;
                                      foreach (var (key, value) in items)
                                      {
                                          total += value;
                                      }
                                      return total;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.Collections.Generic;

                                   public class Sample
                                   {
                                       public int Method(Dictionary<string, int> items)
                                       {
                                           var total = 0;

                                           foreach (var (key, value) in items)
                                           {
                                               total += value;
                                           }

                                           return total;
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(8, 9, 11, 10),
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(12, 9, 12, 22),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_TogetherWithAtc230()
    {
        const string source = """
                              public class Sample
                              {
                                  public int Method(int value)
                                  {
                                      value++;
                                      if (value > 0)
                                      {
                                          value--;
                                      }
                                      while (value > 5)
                                      {
                                          value--;
                                      }
                                      value++;
                                      // Comment
                                      for (var i = 0; i < 3; i++)
                                      {
                                          value++;
                                      }


                                      switch (value)
                                      {
                                          default:
                                              break;
                                      }
                                      return value;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public int Method(int value)
                                       {
                                           value++;

                                           if (value > 0)
                                           {
                                               value--;
                                           }

                                           while (value > 5)
                                           {
                                               value--;
                                           }

                                           value++;

                                           // Comment
                                           for (var i = 0; i < 3; i++)
                                           {
                                               value++;
                                           }

                                           switch (value)
                                           {
                                               default:
                                                   break;
                                           }

                                           return value;
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(6, 9, 9, 10),
            new DiagnosticResult("ATC230", DiagnosticSeverity.Warning)
                .WithSpan(10, 9, 13, 10),
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(14, 9, 14, 17),
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(16, 9, 19, 10),
            new DiagnosticResult("ATC230", DiagnosticSeverity.Warning)
                .WithSpan(22, 9, 26, 10),
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(27, 9, 27, 22),
        };

        await VerifyCodeFixWithBothRulesAsync(source, expected, fixedSource);
    }

    /// <summary>
    /// Verifies the code fix without the LF normalization done by <see cref="CSharpCodeFixVerifier{TAnalyzer, TCodeFix}"/>,
    /// so the line endings of the fixed code are checked exactly.
    /// </summary>
    private static Task VerifyCodeFixWithoutLineEndingNormalizationAsync(
        string source,
        DiagnosticResult[] expected,
        string fixedSource)
    {
        var test = new CSharpCodeFixTest<BlankLineAroundCodeBlockAnalyzer, BlankLineAroundCodeBlockCodeFixProvider, DefaultVerifier>
        {
            ReferenceAssemblies = ReferenceAssemblies.Net.Net90,
            TestCode = source,
            FixedCode = fixedSource,
            CompilerDiagnostics = CompilerDiagnostics.None,
        };

        test.ExpectedDiagnostics.AddRange(expected);
        return test.RunAsync();
    }

    /// <summary>
    /// Verifies the code fixes of ATC230 and ATC231 applied together, as in a real project.
    /// </summary>
    private static Task VerifyCodeFixWithBothRulesAsync(
        string source,
        DiagnosticResult[] expected,
        string fixedSource)
    {
        var test = new BothBlankLineRulesCodeFixTest
        {
            ReferenceAssemblies = ReferenceAssemblies.Net.Net90,
            TestCode = source,
            FixedCode = fixedSource,
            CompilerDiagnostics = CompilerDiagnostics.None,

            // Fix All runs one provider at a time, so the other rule's diagnostics need a second pass
            NumberOfFixAllIterations = 2,
            NumberOfFixAllInDocumentIterations = 2,
            NumberOfFixAllInProjectIterations = 2,
        };

        test.ExpectedDiagnostics.AddRange(expected);
        return test.RunAsync();
    }

    /// <summary>
    /// Runs ATC230 and ATC231 and their code fixes together.
    /// </summary>
    private sealed class BothBlankLineRulesCodeFixTest
        : CSharpCodeFixTest<BlankLineAroundCodeBlockAnalyzer, BlankLineAroundCodeBlockCodeFixProvider, DefaultVerifier>
    {
        protected override IEnumerable<DiagnosticAnalyzer> GetDiagnosticAnalyzers()
            => [new BlankLineAroundCodeBlockAnalyzer(), new BlankLineBetweenCodeBlocksAnalyzer()];

        protected override IEnumerable<CodeFixProvider> GetCodeFixProviders()
            => [new BlankLineAroundCodeBlockCodeFixProvider(), new BlankLineBetweenCodeBlocksCodeFixProvider()];
    }

    [Fact]
    public async Task Fix_AddsBlankLineAfterClosingEndIf()
    {
        // The #endif closes the region above, so the blank line goes below it, outside the conditional region
        const string source = """
                              public class Sample
                              {
                                  public void Method(bool flag)
                                  {
                                      flag = !flag;
                              #if !NEVER_DEFINED
                                      System.Console.WriteLine(flag);
                              #endif
                                      if (flag)
                                      {
                                          flag = false;
                                      }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Method(bool flag)
                                       {
                                           flag = !flag;
                                   #if !NEVER_DEFINED
                                           System.Console.WriteLine(flag);
                                   #endif

                                           if (flag)
                                           {
                                               flag = false;
                                           }
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(9, 9, 12, 10),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }
}