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
                                              value = 2;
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
                                                   value = 2;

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
}