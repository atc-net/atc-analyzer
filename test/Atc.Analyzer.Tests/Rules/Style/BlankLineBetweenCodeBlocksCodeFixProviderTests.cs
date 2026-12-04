namespace Atc.Analyzer.Tests.Rules.Style;

#pragma warning disable SA1135 // Using directives must be qualified
using CodeFixVerifier = CSharpCodeFixVerifier<BlankLineBetweenCodeBlocksAnalyzer, BlankLineBetweenCodeBlocksCodeFixProvider>;
#pragma warning restore SA1135 // Using directives must be qualified

[SuppressMessage("", "AsyncFixer01:The method does not need to use async/await", Justification = "OK - Test code")]
public sealed class BlankLineBetweenCodeBlocksCodeFixProviderTests
{
    [Fact]
    public async Task Fix_AddBlankLineBetweenTwoIfStatements()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Method()
                                  {
                                      if (true)
                                      {
                                      }
                                      if (true)
                                      {
                                      }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Method()
                                       {
                                           if (true)
                                           {
                                           }

                                           if (true)
                                           {
                                           }
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC230",
                DiagnosticSeverity.Warning)
                .WithSpan(8, 9, 10, 10),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_AddBlankLineBetweenForAndWhile()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Method()
                                  {
                                      for (int i = 0; i < 10; i++)
                                      {
                                      }
                                      while (true)
                                      {
                                          break;
                                      }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Method()
                                       {
                                           for (int i = 0; i < 10; i++)
                                           {
                                           }

                                           while (true)
                                           {
                                               break;
                                           }
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC230",
                DiagnosticSeverity.Warning)
                .WithSpan(8, 9, 11, 10),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_RemoveExtraBlankLinesBetweenTwoIfStatements()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Method()
                                  {
                                      if (true)
                                      {
                                      }


                                      if (true)
                                      {
                                      }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Method()
                                       {
                                           if (true)
                                           {
                                           }

                                           if (true)
                                           {
                                           }
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC230",
                DiagnosticSeverity.Warning)
                .WithSpan(10, 9, 12, 10),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_RemoveThreeExtraBlankLines()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Method()
                                  {
                                      if (true)
                                      {
                                      }



                                      if (true)
                                      {
                                      }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Method()
                                       {
                                           if (true)
                                           {
                                           }

                                           if (true)
                                           {
                                           }
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC230",
                DiagnosticSeverity.Warning)
                .WithSpan(11, 9, 13, 10),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_AddBlankLineInNestedBlock()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Method()
                                  {
                                      if (true)
                                      {
                                          if (true)
                                          {
                                          }
                                          if (true)
                                          {
                                          }
                                      }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Method()
                                       {
                                           if (true)
                                           {
                                               if (true)
                                               {
                                               }

                                               if (true)
                                               {
                                               }
                                           }
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC230",
                DiagnosticSeverity.Warning)
                .WithSpan(10, 13, 12, 14),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_AddBlankLineBetweenForeachAndSwitch()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Method(int[] items)
                                  {
                                      foreach (var item in items)
                                      {
                                      }
                                      switch (items.Length)
                                      {
                                          default:
                                              break;
                                      }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Method(int[] items)
                                       {
                                           foreach (var item in items)
                                           {
                                           }

                                           switch (items.Length)
                                           {
                                               default:
                                                   break;
                                           }
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC230",
                DiagnosticSeverity.Warning)
                .WithSpan(8, 9, 12, 10),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_AddBlankLineBetweenTryBlocks()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Method()
                                  {
                                      try
                                      {
                                      }
                                      catch
                                      {
                                      }
                                      try
                                      {
                                      }
                                      catch
                                      {
                                      }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Method()
                                       {
                                           try
                                           {
                                           }
                                           catch
                                           {
                                           }

                                           try
                                           {
                                           }
                                           catch
                                           {
                                           }
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC230",
                DiagnosticSeverity.Warning)
                .WithSpan(11, 9, 16, 10),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_AddBlankLineKeepsPragmaDirective()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Method()
                                  {
                                      if (true)
                                      {
                                      }
                              #pragma warning disable CS0162
                                      if (true)
                                      {
                                      }
                              #pragma warning restore CS0162
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Method()
                                       {
                                           if (true)
                                           {
                                           }

                                   #pragma warning disable CS0162
                                           if (true)
                                           {
                                           }
                                   #pragma warning restore CS0162
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC230", DiagnosticSeverity.Warning)
                .WithSpan(9, 9, 11, 10),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_RemoveExtraBlankLinesKeepsPragmaDirective()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Method()
                                  {
                                      if (true)
                                      {
                                      }


                              #pragma warning disable CS0162
                                      if (true)
                                      {
                                      }
                              #pragma warning restore CS0162
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Method()
                                       {
                                           if (true)
                                           {
                                           }

                                   #pragma warning disable CS0162
                                           if (true)
                                           {
                                           }
                                   #pragma warning restore CS0162
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC230", DiagnosticSeverity.Warning)
                .WithSpan(11, 9, 13, 10),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_AddBlankLineKeepsXmlDocComment()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Method()
                                  {
                                      if (true)
                                      {
                                      }
                                      /// <summary>Documentation style comment.</summary>
                                      if (true)
                                      {
                                      }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Method()
                                       {
                                           if (true)
                                           {
                                           }

                                           /// <summary>Documentation style comment.</summary>
                                           if (true)
                                           {
                                           }
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC230", DiagnosticSeverity.Warning)
                .WithSpan(9, 9, 11, 10),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_AddBlankLineKeepsInactivePreprocessorCode()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Method()
                                  {
                                      if (true)
                                      {
                                      }
                              #if NEVER_DEFINED
                                      System.Console.WriteLine("Inactive");
                              #endif
                                      if (true)
                                      {
                                      }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Method()
                                       {
                                           if (true)
                                           {
                                           }

                                   #if NEVER_DEFINED
                                           System.Console.WriteLine("Inactive");
                                   #endif
                                           if (true)
                                           {
                                           }
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC230", DiagnosticSeverity.Warning)
                .WithSpan(11, 9, 13, 10),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_AddBlankLineKeepsIndentationOfMultipleCommentLines()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Method()
                                  {
                                      if (true)
                                      {
                                      }
                                      // First comment line
                                      // Second comment line
                                      if (true)
                                      {
                                      }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Method()
                                       {
                                           if (true)
                                           {
                                           }

                                           // First comment line
                                           // Second comment line
                                           if (true)
                                           {
                                           }
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC230", DiagnosticSeverity.Warning)
                .WithSpan(10, 9, 12, 10),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_AddBlankLineKeepsBlankLineBetweenComments()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Method()
                                  {
                                      if (true)
                                      {
                                      }
                                      // First comment

                                      // Second comment
                                      if (true)
                                      {
                                      }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Method()
                                       {
                                           if (true)
                                           {
                                           }

                                           // First comment

                                           // Second comment
                                           if (true)
                                           {
                                           }
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC230", DiagnosticSeverity.Warning)
                .WithSpan(11, 9, 13, 10),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_RemoveExtraBlankLinesBeforeComment()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Method()
                                  {
                                      if (true)
                                      {
                                      }


                                      /* Block comment
                                         over two lines */
                                      if (true)
                                      {
                                      }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Method()
                                       {
                                           if (true)
                                           {
                                           }

                                           /* Block comment
                                              over two lines */
                                           if (true)
                                           {
                                           }
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC230", DiagnosticSeverity.Warning)
                .WithSpan(12, 9, 14, 10),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_RemoveBlankLinesContainingWhitespace()
    {
        var source = """
                     public class Sample
                     {
                         public void Method()
                         {
                             if (true)
                             {
                             }
                     {WS}
                     {WS}
                             if (true)
                             {
                             }
                         }
                     }
                     """.Replace("{WS}", "        ", StringComparison.Ordinal);

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Method()
                                       {
                                           if (true)
                                           {
                                           }

                                           if (true)
                                           {
                                           }
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC230", DiagnosticSeverity.Warning)
                .WithSpan(10, 9, 12, 10),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_AddBlankLineAfterTrailingCommentOnClosingBrace()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Method()
                                  {
                                      if (true)
                                      {
                                      } // end if
                                      if (true)
                                      {
                                      }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Method()
                                       {
                                           if (true)
                                           {
                                           } // end if

                                           if (true)
                                           {
                                           }
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC230", DiagnosticSeverity.Warning)
                .WithSpan(8, 9, 10, 10),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_AddBlankLineWithTabIndentation()
    {
        var source = """
                     public class Sample
                     {
                         public void Method()
                         {
                             if (true)
                             {
                             }
                             // Comment
                             if (true)
                             {
                             }
                         }
                     }
                     """.Replace("    ", "\t", StringComparison.Ordinal);

        var fixedSource = """
                          public class Sample
                          {
                              public void Method()
                              {
                                  if (true)
                                  {
                                  }

                                  // Comment
                                  if (true)
                                  {
                                  }
                              }
                          }
                          """.Replace("    ", "\t", StringComparison.Ordinal);

        var expected = new[]
        {
            new DiagnosticResult("ATC230", DiagnosticSeverity.Warning)
                .WithSpan(9, 3, 11, 4),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_KeepsCrLfLineEndings()
    {
        var source = """
                     public class Sample
                     {
                         public void Method()
                         {
                             if (true)
                             {
                             }
                             // Comment
                             if (true)
                             {
                             }


                             while (false)
                             {
                             }
                         }
                     }
                     """.ReplaceLineEndings("\r\n");

        var fixedSource = """
                          public class Sample
                          {
                              public void Method()
                              {
                                  if (true)
                                  {
                                  }

                                  // Comment
                                  if (true)
                                  {
                                  }

                                  while (false)
                                  {
                                  }
                              }
                          }
                          """.ReplaceLineEndings("\r\n");

        var expected = new[]
        {
            new DiagnosticResult("ATC230", DiagnosticSeverity.Warning)
                .WithSpan(9, 9, 11, 10),
            new DiagnosticResult("ATC230", DiagnosticSeverity.Warning)
                .WithSpan(14, 9, 16, 10),
        };

        await VerifyCodeFixWithoutLineEndingNormalizationAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_FixAllInOneBlock()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Method(int[] items)
                                  {
                                      if (true)
                                      {
                                      }
                                      foreach (var item in items)
                                      {
                                      }


                                      while (false)
                                      {
                                      }
                                      // Comment
                                      do
                                      {
                                      }
                                      while (false);
                                      switch (items.Length)
                                      {
                                          default:
                                              break;
                                      }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Method(int[] items)
                                       {
                                           if (true)
                                           {
                                           }

                                           foreach (var item in items)
                                           {
                                           }

                                           while (false)
                                           {
                                           }

                                           // Comment
                                           do
                                           {
                                           }
                                           while (false);

                                           switch (items.Length)
                                           {
                                               default:
                                                   break;
                                           }
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC230", DiagnosticSeverity.Warning)
                .WithSpan(8, 9, 10, 10),
            new DiagnosticResult("ATC230", DiagnosticSeverity.Warning)
                .WithSpan(13, 9, 15, 10),
            new DiagnosticResult("ATC230", DiagnosticSeverity.Warning)
                .WithSpan(17, 9, 20, 23),
            new DiagnosticResult("ATC230", DiagnosticSeverity.Warning)
                .WithSpan(21, 9, 25, 10),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_AddBlankLineBetweenDeconstructionForeachAndAwaitUsing()
    {
        const string source = """
                              using System;
                              using System.Collections.Generic;
                              using System.Threading.Tasks;

                              public class Sample
                              {
                                  public async Task Method(Dictionary<string, int> items, IAsyncDisposable resource)
                                  {
                                      foreach (var (key, value) in items)
                                      {
                                      }
                                      await using (resource)
                                      {
                                      }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System;
                                   using System.Collections.Generic;
                                   using System.Threading.Tasks;

                                   public class Sample
                                   {
                                       public async Task Method(Dictionary<string, int> items, IAsyncDisposable resource)
                                       {
                                           foreach (var (key, value) in items)
                                           {
                                           }

                                           await using (resource)
                                           {
                                           }
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC230", DiagnosticSeverity.Warning)
                .WithSpan(12, 9, 14, 10),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_AddBlankLineInLambda()
    {
        const string source = """
                              using System;

                              public class Sample
                              {
                                  public void Method()
                                  {
                                      Action action = () =>
                                      {
                                          if (true)
                                          {
                                          }
                                          while (false)
                                          {
                                          }
                                      };
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System;

                                   public class Sample
                                   {
                                       public void Method()
                                       {
                                           Action action = () =>
                                           {
                                               if (true)
                                               {
                                               }

                                               while (false)
                                               {
                                               }
                                           };
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC230", DiagnosticSeverity.Warning)
                .WithSpan(12, 13, 14, 14),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_AddBlankLineBetweenBlocksOnSameLine()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Method()
                                  {
                                      if (true) { } if (false) { }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Method()
                                       {
                                           if (true) { }

                                           if (false) { }
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC230", DiagnosticSeverity.Warning)
                .WithSpan(5, 23, 5, 37),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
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
        var test = new CSharpCodeFixTest<BlankLineBetweenCodeBlocksAnalyzer, BlankLineBetweenCodeBlocksCodeFixProvider, DefaultVerifier>
        {
            ReferenceAssemblies = ReferenceAssemblies.Net.Net90,
            TestCode = source,
            FixedCode = fixedSource,
            CompilerDiagnostics = CompilerDiagnostics.None,
        };

        test.ExpectedDiagnostics.AddRange(expected);
        return test.RunAsync();
    }

    [Fact]
    public async Task Fix_AddBlankLineBetweenBlocksInSwitchSection()
    {
        const string source = """
                              public class Sample
                              {
                                  public int Method(int value)
                                  {
                                      switch (value)
                                      {
                                          case 1:
                                              if (value > 0)
                                              {
                                                  value--;
                                              }
                                              while (value > 5)
                                              {
                                                  value--;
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
                                                   if (value > 0)
                                                   {
                                                       value--;
                                                   }

                                                   while (value > 5)
                                                   {
                                                       value--;
                                                   }

                                                   break;
                                           }

                                           return value;
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC230", DiagnosticSeverity.Warning)
                .WithSpan(12, 17, 15, 18),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_AddsBlankLineAfterClosingEndRegion()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Method(bool a, bool b)
                                  {
                                      #region First
                                      if (a)
                                      {
                                          a = false;
                                      }
                                      #endregion
                                      if (b)
                                      {
                                          b = false;
                                      }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Method(bool a, bool b)
                                       {
                                           #region First
                                           if (a)
                                           {
                                               a = false;
                                           }
                                           #endregion

                                           if (b)
                                           {
                                               b = false;
                                           }
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC230", DiagnosticSeverity.Warning)
                .WithSpan(11, 9, 14, 10),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task Fix_RemovesExtraBlankLinesBeforeClosingEndRegion()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Method(bool a, bool b)
                                  {
                                      #region First
                                      if (a)
                                      {
                                          a = false;
                                      }


                                      #endregion
                                      if (b)
                                      {
                                          b = false;
                                      }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Method(bool a, bool b)
                                       {
                                           #region First
                                           if (a)
                                           {
                                               a = false;
                                           }
                                           #endregion

                                           if (b)
                                           {
                                               b = false;
                                           }
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult("ATC230", DiagnosticSeverity.Warning)
                .WithSpan(13, 9, 16, 10),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }
}