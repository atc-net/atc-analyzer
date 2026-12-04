namespace Atc.Analyzer.Tests.Rules.Style;

#pragma warning disable SA1135 // Using directives must be qualified
using CodeFixVerifier = CSharpCodeFixVerifier<MethodChainSeparationAnalyzer, MethodChainSeparationCodeFixProvider>;
#pragma warning restore SA1135 // Using directives must be qualified

[SuppressMessage("", "AsyncFixer01:The method does not need to use async/await", Justification = "OK - Test code")]
public sealed class MethodChainSeparationCodeFixProviderTests
{
    [Fact]
    public Task FixTwoMethodChainsOnOneLine()
    {
        const string source = """
                              public class Sample
                              {
                                  public void TestMethod(string str)
                                  {
                                      var result = str.Trim().ToLower();
                                  }
                              }
                              """;

        const string fixedSource = """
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

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(5, 22, 5, 42),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixThreeMethodChainsOnOneLine()
    {
        const string source = """
                              public class Sample
                              {
                                  public void TestMethod(string str)
                                  {
                                      var result = str.Trim().Replace("xxx", "x").ToLower();
                                  }
                              }
                              """;

        const string fixedSource = """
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

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(5, 22, 5, 62),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixLinqMethodChainsOnOneLine()
    {
        const string source = """
                              using System.Linq;
                              using System.Collections.Generic;

                              public class Sample
                              {
                                  public void TestMethod(List<int> numbers)
                                  {
                                      var result = numbers.Where(x => x > 0).Select(x => x * 2).ToList();
                                  }
                              }
                              """;

        const string fixedSource = """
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

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(8, 22, 8, 75),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixStringBuilderChainsOnOneLine()
    {
        const string source = """
                              using System.Text;

                              public class Sample
                              {
                                  public void TestMethod()
                                  {
                                      var result = new StringBuilder().Append("hello").Append(" world").ToString();
                                  }
                              }
                              """;

        const string fixedSource = """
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

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(7, 22, 7, 85),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethodChainInReturnStatement()
    {
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod(string str)
                                  {
                                      return str.Trim().ToLower();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public string TestMethod(string str)
                                       {
                                           return str
                                               .Trim()
                                               .ToLower();
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(5, 16, 5, 36),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixAwaitMethodChainOnOneLine()
    {
        const string source = """
                              using System.Threading.Tasks;

                              public class Sample
                              {
                                  private Task<string> dataTask = Task.FromResult("data");

                                  public async Task TestMethod()
                                  {
                                      var result = await dataTask.ContinueWith(t => t.Result).ConfigureAwait(false);
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.Threading.Tasks;

                                   public class Sample
                                   {
                                       private Task<string> dataTask = Task.FromResult("data");

                                       public async Task TestMethod()
                                       {
                                           var result = await dataTask
                                               .ContinueWith(t => t.Result)
                                               .ConfigureAwait(false);
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(9, 22, 9, 86),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethodChainWithComplexArguments()
    {
        const string source = """
                              public class Sample
                              {
                                  public void TestMethod(string str)
                                  {
                                      var result = str.Replace("xxx", "x").Replace("yyy", "y").Trim();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void TestMethod(string str)
                                       {
                                           var result = str
                                               .Replace("xxx", "x")
                                               .Replace("yyy", "y")
                                               .Trim();
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(5, 22, 5, 72),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethodChainStartingWithNew()
    {
        const string source = """
                              using System;

                              public class Sample
                              {
                                  public void TestMethod()
                                  {
                                      var result = new Uri("http://example.com").ToString().ToLower();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System;

                                   public class Sample
                                   {
                                       public void TestMethod()
                                       {
                                           var result = new Uri("http://example.com")
                                               .ToString()
                                               .ToLower();
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(7, 22, 7, 72),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethodChainInAssignment()
    {
        const string source = """
                              public class Sample
                              {
                                  public void TestMethod(string str)
                                  {
                                      string result;
                                      result = str.Trim().ToLower();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void TestMethod(string str)
                                       {
                                           string result;
                                           result = str
                                               .Trim()
                                               .ToLower();
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(6, 18, 6, 38),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethodChainInMethodArgument()
    {
        const string source = """
                              using System;

                              public class Sample
                              {
                                  public void TestMethod(string str)
                                  {
                                      Console.WriteLine(str.Trim().ToLower());
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System;

                                   public class Sample
                                   {
                                       public void TestMethod(string str)
                                       {
                                           Console.WriteLine(str
                                               .Trim()
                                               .ToLower());
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(7, 27, 7, 47),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixDeepNestedIndentation()
    {
        const string source = """
                              public class Sample
                              {
                                  public void TestMethod()
                                  {
                                      if (true)
                                      {
                                          if (true)
                                          {
                                              var result = "test".Trim().ToLower();
                                          }
                                      }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void TestMethod()
                                       {
                                           if (true)
                                           {
                                               if (true)
                                               {
                                                   var result = "test"
                                                       .Trim()
                                                       .ToLower();
                                               }
                                           }
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(9, 30, 9, 53),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixStringBuilderWithFourMethodCalls()
    {
        const string source = """
                              using System.Text;

                              public class Sample
                              {
                                  public void TestMethod()
                                  {
                                      var sb = new StringBuilder().Append("Hello").Append(" ").Append("World").ToString();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.Text;

                                   public class Sample
                                   {
                                       public void TestMethod()
                                       {
                                           var sb = new StringBuilder()
                                               .Append("Hello")
                                               .Append(" ")
                                               .Append("World")
                                               .ToString();
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(7, 18, 7, 92),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixStringBuilderWithNewKeyword()
    {
        const string source = """
                              using System.Text;

                              public class Sample
                              {
                                  public void TestMethod()
                                  {
                                      var result = new StringBuilder().Append("Test").ToString();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.Text;

                                   public class Sample
                                   {
                                       public void TestMethod()
                                       {
                                           var result = new StringBuilder()
                                               .Append("Test")
                                               .ToString();
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(7, 22, 7, 67),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixStringBuilderWithPartiallyFormattedChain()
    {
        const string source = """
                              using System.Text;

                              public class Sample
                              {
                                  public void TestMethod()
                                  {
                                      var sb = new StringBuilder().Append("Hello")
                                          .Append(" ").Append("World")
                                          .ToString();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.Text;

                                   public class Sample
                                   {
                                       public void TestMethod()
                                       {
                                           var sb = new StringBuilder()
                                               .Append("Hello")
                                               .Append(" ")
                                               .Append("World")
                                               .ToString();
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(7, 18, 9, 24),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethodChainInExpressionBodiedMethod()
    {
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod(string str) => str.Trim().ToLower();
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public string TestMethod(string str) => str
                                           .Trim()
                                           .ToLower();
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(3, 45, 3, 65),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethodChainInExpressionBodiedProperty()
    {
        const string source = """
                              public class Sample
                              {
                                  private readonly string name = "  Test  ";

                                  public string Normalized => name.Trim().ToLower();
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       private readonly string name = "  Test  ";

                                       public string Normalized => name
                                           .Trim()
                                           .ToLower();
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(5, 33, 5, 54),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethodChainInFieldInitializer()
    {
        const string source = """
                              public class Sample
                              {
                                  private readonly string value = "  Test  ".Trim().ToLower();
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       private readonly string value = "  Test  "
                                           .Trim()
                                           .ToLower();
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(3, 37, 3, 64),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethodChainInMultiLineArgumentList()
    {
        const string source = """
                              using System;

                              public class Sample
                              {
                                  public void TestMethod(string first, string second)
                                  {
                                      Console.WriteLine(
                                          first,
                                          second.Trim().ToLower());
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System;

                                   public class Sample
                                   {
                                       public void TestMethod(string first, string second)
                                       {
                                           Console.WriteLine(
                                               first,
                                               second
                                                   .Trim()
                                                   .ToLower());
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(9, 13, 9, 36),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethodChainOnConditionalExpressionContinuationLine()
    {
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod(string str)
                                  {
                                      return str.Length > 0
                                          ? str.Trim().ToLower()
                                          : string.Empty;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public string TestMethod(string str)
                                       {
                                           return str.Length > 0
                                               ? str
                                                   .Trim()
                                                   .ToLower()
                                               : string.Empty;
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(6, 15, 6, 35),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethodChainInObjectInitializer()
    {
        const string source = """
                              public class Person
                              {
                                  public string Name { get; set; } = string.Empty;
                              }

                              public class Sample
                              {
                                  public Person TestMethod(string name)
                                  {
                                      return new Person
                                      {
                                          Name = name.Trim().ToLower(),
                                      };
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Person
                                   {
                                       public string Name { get; set; } = string.Empty;
                                   }

                                   public class Sample
                                   {
                                       public Person TestMethod(string name)
                                       {
                                           return new Person
                                           {
                                               Name = name
                                                   .Trim()
                                                   .ToLower(),
                                           };
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(12, 20, 12, 41),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethodChainInSwitchExpressionArm()
    {
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod(string str)
                                  {
                                      return str switch
                                      {
                                          "" => string.Empty,
                                          _ => str.Trim().ToLower(),
                                      };
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public string TestMethod(string str)
                                       {
                                           return str switch
                                           {
                                               "" => string.Empty,
                                               _ => str
                                                   .Trim()
                                                   .ToLower(),
                                           };
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(8, 18, 8, 38),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethodChainInLambdaExpressionBody()
    {
        const string source = """
                              using System;

                              public class Sample
                              {
                                  public Func<string> TestMethod(string str)
                                  {
                                      return () => str.Trim().ToLower();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System;

                                   public class Sample
                                   {
                                       public Func<string> TestMethod(string str)
                                       {
                                           return () => str
                                               .Trim()
                                               .ToLower();
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(7, 22, 7, 42),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethodChainWithTabIndentation()
    {
        var source = IndentWithTabs("""
                                    public class Sample
                                    {
                                        public void TestMethod(string str)
                                        {
                                            var result = str.Trim().ToLower();
                                        }
                                    }
                                    """);

        var fixedSource = IndentWithTabs("""
                                         public class Sample
                                         {
                                             public void TestMethod(string str)
                                             {
                                                 var result = str
                                                     .Trim()
                                                     .ToLower();
                                             }
                                         }
                                         """);

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(5, 16, 5, 36),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethodChainPreservesTrailingComment()
    {
        const string source = """
                              public class Sample
                              {
                                  public void TestMethod(string str)
                                  {
                                      var result = str.Trim() // remove surrounding whitespace
                                          .ToLower()
                                          .Replace("a", "b");
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void TestMethod(string str)
                                       {
                                           var result = str
                                               .Trim() // remove surrounding whitespace
                                               .ToLower()
                                               .Replace("a", "b");
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(5, 22, 7, 31),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethodChainPreservesCommentLineBeforeMethod()
    {
        const string source = """
                              public class Sample
                              {
                                  public void TestMethod(string str)
                                  {
                                      var result = str
                                          // normalize the casing
                                          .Trim().ToLower();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void TestMethod(string str)
                                       {
                                           var result = str
                                               // normalize the casing
                                               .Trim()
                                               .ToLower();
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(5, 22, 7, 30),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethodChainPreservesBlockComment()
    {
        const string source = """
                              public class Sample
                              {
                                  public void TestMethod(string str)
                                  {
                                      var result = str.Trim() /* trimmed */ .ToLower();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void TestMethod(string str)
                                       {
                                           var result = str
                                               .Trim() /* trimmed */
                                               .ToLower();
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(5, 22, 5, 57),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task NoCodeFix_PreprocessorDirectivesBetweenMethods()
    {
        // Rewriting the line breaks would remove the #if/#endif directives, so no fix is offered
        const string source = """
                              public class Sample
                              {
                                  public void TestMethod(string str)
                                  {
                                      var result = str.Trim()
                              #if DEBUG
                                          .ToLower()
                              #endif
                                          .Replace("a", "b");
                                  }
                              }
                              """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(5, 22, 9, 31),
        };

        return VerifyNoCodeFixAsync(source, expected);
    }

    [Fact]
    public Task FixMethodCallWithArgumentsFollowedByTwoMethods()
    {
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod(string value)
                                  {
                                      return Format(value).Trim().ToLower();
                                  }

                                  private static string Format(string value) => value;
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public string TestMethod(string value)
                                       {
                                           return Format(value)
                                               .Trim()
                                               .ToLower();
                                       }

                                       private static string Format(string value) => value;
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(5, 16, 5, 46),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixTwoMethodsOnSameLineInSplitChain()
    {
        const string source = """
                              public class Sample
                              {
                                  public void TestMethod(string str)
                                  {
                                      var result = str
                                          .Trim().ToLower()
                                          .Replace("a", "b");
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void TestMethod(string str)
                                       {
                                           var result = str
                                               .Trim()
                                               .ToLower()
                                               .Replace("a", "b");
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(5, 22, 7, 31),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixParameterlessMethodOnSameLineAsFirstChainedMethod()
    {
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod()
                                  {
                                      return GetValue().Trim()
                                          .ToLower();
                                  }

                                  private static string GetValue() => "  Test  ";
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public string TestMethod()
                                       {
                                           return GetValue()
                                               .Trim()
                                               .ToLower();
                                       }

                                       private static string GetValue() => "  Test  ";
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(5, 16, 6, 23),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixAwaitedMethodChainInArgument()
    {
        const string source = """
                              using System;
                              using System.Threading.Tasks;

                              public class Sample
                              {
                                  public async Task TestMethod(Task<string> task)
                                  {
                                      Console.WriteLine(await task.ContinueWith(t => t.Result).ConfigureAwait(false));
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System;
                                   using System.Threading.Tasks;

                                   public class Sample
                                   {
                                       public async Task TestMethod(Task<string> task)
                                       {
                                           Console.WriteLine(await task
                                               .ContinueWith(t => t.Result)
                                               .ConfigureAwait(false));
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(8, 27, 8, 87),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixGenericMethodChain()
    {
        const string source = """
                              using System.Collections.Generic;
                              using System.Linq;

                              public class Sample
                              {
                                  public List<string> TestMethod(List<object> items)
                                  {
                                      return items.OfType<string>().Distinct().ToList();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.Collections.Generic;
                                   using System.Linq;

                                   public class Sample
                                   {
                                       public List<string> TestMethod(List<object> items)
                                       {
                                           return items
                                               .OfType<string>()
                                               .Distinct()
                                               .ToList();
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(8, 16, 8, 58),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixAllNestedMethodChainInLambda()
    {
        // The chain inside the lambda is indented relative to the formatted outer chain
        const string source = """
                              using System.Collections.Generic;
                              using System.Linq;

                              public class Sample
                              {
                                  public List<string> TestMethod(List<string> items)
                                  {
                                      return items.Where(x => x.Trim().ToLower() == "a").ToList();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.Collections.Generic;
                                   using System.Linq;

                                   public class Sample
                                   {
                                       public List<string> TestMethod(List<string> items)
                                       {
                                           return items
                                               .Where(x => x
                                                   .Trim()
                                                   .ToLower() == "a")
                                               .ToList();
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(8, 16, 8, 68),
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(8, 33, 8, 51),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixAllMethodChainsInMultipleStatements()
    {
        const string source = """
                              public class Sample
                              {
                                  public void TestMethod(string a, string b)
                                  {
                                      var first = a.Trim().ToLower();
                                      var second = b.Trim().ToUpper();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void TestMethod(string a, string b)
                                       {
                                           var first = a
                                               .Trim()
                                               .ToLower();
                                           var second = b
                                               .Trim()
                                               .ToUpper();
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(5, 21, 5, 39),
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(6, 22, 6, 40),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixStaticMethodChainKeepsTypeAndFirstCallTogether()
    {
        const string source = """
                              using System;
                              using System.Threading.Tasks;

                              public class Sample
                              {
                                  public Task<int> TestMethod(Func<int> work)
                                  {
                                      return Task.Run(work).ContinueWith(t => t.Result + 1).ContinueWith(t => t.Result * 2);
                                  }
                              }
                              """;

        const string fixedSource = """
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

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(8, 16, 8, 94),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixStaticMethodOnPredefinedTypeKeepsTypeAndFirstCallTogether()
    {
        const string source = """
                              using System.Collections.Generic;

                              public class Sample
                              {
                                  public string TestMethod(List<string> items)
                                  {
                                      return string.Join(",", items).Trim().ToLower();
                                  }
                              }
                              """;

        const string fixedSource = """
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

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(7, 16, 7, 56),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixStaticMethodSplitFromTypeIsJoinedWithType()
    {
        // A static method call placed on the line after its type is moved back to the type
        const string source = """
                              using System;
                              using System.Threading.Tasks;

                              public class Sample
                              {
                                  public Task<int> TestMethod(Func<int> work)
                                  {
                                      return Task
                                          .Run(work)
                                          .ContinueWith(t => t.Result + 1).ContinueWith(t => t.Result * 2);
                                  }
                              }
                              """;

        const string fixedSource = """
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

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(8, 16, 10, 77),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixThisQualifiedMethodChainKeepsThisAndFirstCallTogether()
    {
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod()
                                  {
                                      return this.GetName().Trim().ToLower();
                                  }

                                  private string GetName() => "  Test  ";
                              }
                              """;

        const string fixedSource = """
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

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(5, 16, 5, 47),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixThisQualifiedMethodWithArgumentKeepsThisAndFirstCallTogether()
    {
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod(string value)
                                  {
                                      return this.Format(value).Trim()
                                          .ToLower();
                                  }

                                  private string Format(string value) => value;
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public string TestMethod(string value)
                                       {
                                           return this.Format(value)
                                               .Trim()
                                               .ToLower();
                                       }

                                       private string Format(string value) => value;
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(5, 16, 6, 23),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixBaseQualifiedMethodChainKeepsBaseAndFirstCallTogether()
    {
        const string source = """
                              public class Sample
                              {
                                  public override string ToString()
                                  {
                                      return base.ToString().Trim().ToLower();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public override string ToString()
                                       {
                                           return base.ToString()
                                               .Trim()
                                               .ToLower();
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(5, 16, 5, 48),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixThisQualifiedPropertyStaysAsBaseExpression()
    {
        // A property the chain starts from is not a method call, so it stays on the first line
        const string source = """
                              public class Sample
                              {
                                  public string Name { get; set; } = string.Empty;

                                  public string TestMethod()
                                  {
                                      return this.Name.Trim().ToLower();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public string Name { get; set; } = string.Empty;

                                       public string TestMethod()
                                       {
                                           return this.Name
                                               .Trim()
                                               .ToLower();
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(7, 16, 7, 42),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixFluentAssertionsPropertyMovesDownWithFollowingCall()
    {
        const string source = """
                              public class Sample
                              {
                                  public void TestMethod()
                                  {
                                      var actual = "test";
                                      actual.Should().Be("test").And.NotBeNull();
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

        const string fixedSource = """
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

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(6, 9, 6, 51),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixPropertyAtEndOfLineMovesDownWithFollowingCall()
    {
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod(string value)
                                  {
                                      return value.Trim().Length
                                          .ToString().PadLeft(5);
                                  }
                              }
                              """;

        const string fixedSource = """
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

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(5, 16, 6, 35),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixPropertyAfterStaticMethodMovesDownWithFollowingCall()
    {
        const string source = """
                              using System;
                              using System.Threading.Tasks;

                              public class Sample
                              {
                                  public string TestMethod(Func<string> work)
                                  {
                                      return Task.Run(work).Result.Trim().ToLower();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System;
                                   using System.Threading.Tasks;

                                   public class Sample
                                   {
                                       public string TestMethod(Func<string> work)
                                       {
                                           return Task.Run(work)
                                               .Result.Trim()
                                               .ToLower();
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(8, 16, 8, 54),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixPropertyBeforeCallWithCommentKeepsLineBreakBeforeCall()
    {
        // The comment after the property stays, so the line break stays in front of the following call
        const string source = """
                              public class Sample
                              {
                                  public void TestMethod()
                                  {
                                      var actual = "test";
                                      actual.Should().Be("test").And // and
                                          .NotBeNull();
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

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void TestMethod()
                                       {
                                           var actual = "test";
                                           actual
                                               .Should()
                                               .Be("test").And // and
                                               .NotBeNull();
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

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC203",
                DiagnosticSeverity.Info)
                .WithSpan(6, 9, 7, 25),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    private static string IndentWithTabs(string code)
        => string.Join(
            '\n',
            code
                .NormalizeLineEndings()
                .Split('\n')
                .Select(line =>
                {
                    var indentLength = line.Length - line.TrimStart(' ').Length;
                    return new string('\t', indentLength / 4) + line[indentLength..];
                }));

    private static Task VerifyNoCodeFixAsync(
        string source,
        DiagnosticResult[] expected)
    {
        var normalizedSource = source.NormalizeLineEndings();

        // The fixed code equals the source: the test fails if a code fix is offered
        var test = new CSharpCodeFixTest<MethodChainSeparationAnalyzer, MethodChainSeparationCodeFixProvider, DefaultVerifier>
        {
            ReferenceAssemblies = ReferenceAssemblies.Net.Net90,
            TestCode = normalizedSource,
            FixedCode = normalizedSource,
            CompilerDiagnostics = CompilerDiagnostics.None,
        };

        test.TestState.AnalyzerConfigFiles.Add(("/.editorconfig", "root = true\n\n[*]\nend_of_line = lf\n"));
        test.ExpectedDiagnostics.AddRange(expected);
        test.FixedState.ExpectedDiagnostics.AddRange(expected);
        return test.RunAsync();
    }
}