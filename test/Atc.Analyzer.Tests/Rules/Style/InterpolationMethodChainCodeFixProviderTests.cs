namespace Atc.Analyzer.Tests.Rules.Style;

#pragma warning disable SA1135 // Using directives must be qualified
using CodeFixVerifier = CSharpCodeFixVerifier<InterpolationMethodChainAnalyzer, InterpolationMethodChainCodeFixProvider>;
#pragma warning restore SA1135 // Using directives must be qualified

[SuppressMessage("", "AsyncFixer01:The method does not need to use async/await", Justification = "OK - Test code")]
public sealed class InterpolationMethodChainCodeFixProviderTests
{
    [Fact]
    public Task FixTwoChainedMethodsInInterpolation()
    {
        const string source = """
                              public class Sample
                              {
                                  public void TestMethod()
                                  {
                                      var myVar = "test";
                                      var result = $"Hello {myVar.ToString().ToLower()} world";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void TestMethod()
                                       {
                                           var myVar = "test";
                                           var lowerCaseValue = myVar
                                               .ToString()
                                               .ToLower();
                                           var result = $"Hello {lowerCaseValue} world";
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(6, 31, 6, 57),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixThreeChainedMethodsInInterpolation()
    {
        const string source = """
                              public class Sample
                              {
                                  public void TestMethod()
                                  {
                                      var myVar = "test";
                                      var result = $"Hello {myVar.ToString().Trim().ToLower()} world";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void TestMethod()
                                       {
                                           var myVar = "test";
                                           var lowerCaseValue = myVar
                                               .ToString()
                                               .Trim()
                                               .ToLower();
                                           var result = $"Hello {lowerCaseValue} world";
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(6, 31, 6, 64),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixChainedMethodsInVerbatimString()
    {
        const string source = """
                              public class Sample
                              {
                                  public void TestMethod()
                                  {
                                      var myVar = "test";
                                      var result = $@"Hello {myVar.ToString().ToLower()} world";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void TestMethod()
                                       {
                                           var myVar = "test";
                                           var lowerCaseValue = myVar
                                               .ToString()
                                               .ToLower();
                                           var result = $@"Hello {lowerCaseValue} world";
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(6, 32, 6, 58),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixChainedMethodsInRawString()
    {
        const string source = """"
                              public class Sample
                              {
                                  public void TestMethod()
                                  {
                                      var myVar = "test";
                                      var result = $"""Hello {myVar.ToString().ToLower()} world""";
                                  }
                              }
                              """";

        const string fixedSource = """"
                                   public class Sample
                                   {
                                       public void TestMethod()
                                       {
                                           var myVar = "test";
                                           var lowerCaseValue = myVar
                                               .ToString()
                                               .ToLower();
                                           var result = $"""Hello {lowerCaseValue} world""";
                                       }
                                   }
                                   """";

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(6, 33, 6, 59),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixChainedMethodsInReturnStatement()
    {
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod()
                                  {
                                      var myVar = "test";
                                      return $"Hello {myVar.ToString().ToLower()} world";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public string TestMethod()
                                       {
                                           var myVar = "test";
                                           var lowerCaseValue = myVar
                                               .ToString()
                                               .ToLower();
                                           return $"Hello {lowerCaseValue} world";
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(6, 25, 6, 51),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixChainedMethodsInMethodArgument()
    {
        const string source = """
                              using System;

                              public class Sample
                              {
                                  public void TestMethod()
                                  {
                                      var myVar = "test";
                                      Console.WriteLine($"Hello {myVar.ToString().ToLower()} world");
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System;

                                   public class Sample
                                   {
                                       public void TestMethod()
                                       {
                                           var myVar = "test";
                                           var lowerCaseValue = myVar
                                               .ToString()
                                               .ToLower();
                                           Console.WriteLine($"Hello {lowerCaseValue} world");
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(8, 36, 8, 62),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixChainedMethodsWithTrimMethod()
    {
        const string source = """
                              public class Sample
                              {
                                  public void TestMethod()
                                  {
                                      var myVar = "  test  ";
                                      var result = $"Hello {myVar.ToString().Trim()} world";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void TestMethod()
                                       {
                                           var myVar = "  test  ";
                                           var trimmedValue = myVar
                                               .ToString()
                                               .Trim();
                                           var result = $"Hello {trimmedValue} world";
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(6, 31, 6, 54),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixChainedMethodsWithReplaceMethod()
    {
        const string source = """
                              public class Sample
                              {
                                  public void TestMethod()
                                  {
                                      var myVar = "test";
                                      var result = $"Hello {myVar.Trim().Replace("a", "b")} world";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void TestMethod()
                                       {
                                           var myVar = "test";
                                           var replacedValue = myVar
                                               .Trim()
                                               .Replace("a", "b");
                                           var result = $"Hello {replacedValue} world";
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(6, 31, 6, 61),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixChainedMethodsWithToUpperMethod()
    {
        const string source = """
                              public class Sample
                              {
                                  public void TestMethod()
                                  {
                                      var myVar = "test";
                                      var result = $"Hello {myVar.ToString().ToUpper()} world";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void TestMethod()
                                       {
                                           var myVar = "test";
                                           var upperCaseValue = myVar
                                               .ToString()
                                               .ToUpper();
                                           var result = $"Hello {upperCaseValue} world";
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(6, 31, 6, 57),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixChainedLinqMethodsInInterpolation()
    {
        const string source = """
                              using System.Linq;
                              using System.Collections.Generic;

                              public class Sample
                              {
                                  public void TestMethod()
                                  {
                                      var items = new List<string> { "a", "b", "c" };
                                      var result = $"First: {items.First().ToUpper()}";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.Linq;
                                   using System.Collections.Generic;

                                   public class Sample
                                   {
                                       public void TestMethod()
                                       {
                                           var items = new List<string> { "a", "b", "c" };
                                           var upperCaseValue = items
                                               .First()
                                               .ToUpper();
                                           var result = $"First: {upperCaseValue}";
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(9, 32, 9, 55),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixNestedInterpolationChainedMethods()
    {
        const string source = """
                              public class Sample
                              {
                                  public void TestMethod()
                                  {
                                      var inner = "inner";
                                      var result = $"Outer: {$"Inner: {inner.Trim().ToLower()}"}";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void TestMethod()
                                       {
                                           var inner = "inner";
                                           var lowerCaseValue = inner
                                               .Trim()
                                               .ToLower();
                                           var result = $"Outer: {$"Inner: {lowerCaseValue}"}";
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(6, 42, 6, 64),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixChainedMethodsDeepNested()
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
                                              var myVar = "test";
                                              var result = $"Hello {myVar.ToString().ToLower()} world";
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
                                                   var myVar = "test";
                                                   var lowerCaseValue = myVar
                                                       .ToString()
                                                       .ToLower();
                                                   var result = $"Hello {lowerCaseValue} world";
                                               }
                                           }
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(10, 39, 10, 65),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixNullConditionalMethodChain()
    {
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod(string? name)
                                  {
                                      return $"Hello {name?.Trim().ToLower()}";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public string TestMethod(string? name)
                                       {
                                           var lowerCaseValue = name?.Trim().ToLower();
                                           return $"Hello {lowerCaseValue}";
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 25, 5, 47),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixChainedMethodsWithAlignment()
    {
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod(double value)
                                  {
                                      return $"[{value.ToString().Trim(),10}]";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public string TestMethod(double value)
                                       {
                                           var trimmedValue = value
                                               .ToString()
                                               .Trim();
                                           return $"[{trimmedValue,10}]";
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 20, 5, 43),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixChainedMethodsInIfCondition()
    {
        const string source = """
                              public class Sample
                              {
                                  public bool TestMethod(string name)
                                  {
                                      if ($"{name.Trim().ToLower()}" == "test")
                                      {
                                          return true;
                                      }

                                      return false;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public bool TestMethod(string name)
                                       {
                                           var lowerCaseValue = name
                                               .Trim()
                                               .ToLower();
                                           if ($"{lowerCaseValue}" == "test")
                                           {
                                               return true;
                                           }

                                           return false;
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 16, 5, 37),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixChainedMethodsInSwitchSection()
    {
        const string source = """
                              using System;

                              public class Sample
                              {
                                  public void TestMethod(string name, int option)
                                  {
                                      switch (option)
                                      {
                                          case 1:
                                              Console.WriteLine($"Hello {name.Trim().ToLower()}");
                                              break;
                                      }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System;

                                   public class Sample
                                   {
                                       public void TestMethod(string name, int option)
                                       {
                                           switch (option)
                                           {
                                               case 1:
                                                   var lowerCaseValue = name
                                                       .Trim()
                                                       .ToLower();
                                                   Console.WriteLine($"Hello {lowerCaseValue}");
                                                   break;
                                           }
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(10, 44, 10, 65),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixChainedMethodsInTopLevelStatement()
    {
        const string source = """
                              var name = "  World  ";
                              System.Console.WriteLine($"Hello {name.Trim().ToLower()}");
                              """;

        const string fixedSource = """
                                   var name = "  World  ";
                                   var lowerCaseValue = name
                                       .Trim()
                                       .ToLower();
                                   System.Console.WriteLine($"Hello {lowerCaseValue}");
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(2, 35, 2, 56),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixKeepsBlankLineAndCommentAboveExtractedVariable()
    {
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod(string name)
                                  {
                                      var prefix = "Hello";

                                      // Build the greeting
                                      return $"{prefix} {name.Trim().ToLower()}";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public string TestMethod(string name)
                                       {
                                           var prefix = "Hello";

                                           // Build the greeting
                                           var lowerCaseValue = name
                                               .Trim()
                                               .ToLower();
                                           return $"{prefix} {lowerCaseValue}";
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(8, 28, 8, 49),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixChainedMethodsWithTabIndentation()
    {
        var source = IndentWithTabs("""
                                    public class Sample
                                    {
                                        public string TestMethod(string name)
                                        {
                                            return $"Hello {name.Trim().ToLower()}";
                                        }
                                    }
                                    """);

        var fixedSource = IndentWithTabs("""
                                         public class Sample
                                         {
                                             public string TestMethod(string name)
                                             {
                                                 var lowerCaseValue = name
                                                     .Trim()
                                                     .ToLower();
                                                 return $"Hello {lowerCaseValue}";
                                             }
                                         }
                                         """);

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 19, 5, 40),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixAvoidsNameOfUnusedParameter()
    {
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod(string name, string lowerCaseValue)
                                  {
                                      return $"Hello {name.Trim().ToLower()}";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public string TestMethod(string name, string lowerCaseValue)
                                       {
                                           var lowerCaseValue1 = name
                                               .Trim()
                                               .ToLower();
                                           return $"Hello {lowerCaseValue1}";
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 25, 5, 46),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixAvoidsNameOfLocalInEnclosingBlock()
    {
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod(string name, bool condition)
                                  {
                                      var lowerCaseValue = "default";
                                      if (condition)
                                      {
                                          return $"Hello {name.Trim().ToLower()}";
                                      }

                                      return lowerCaseValue;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public string TestMethod(string name, bool condition)
                                       {
                                           var lowerCaseValue = "default";
                                           if (condition)
                                           {
                                               var lowerCaseValue1 = name
                                                   .Trim()
                                                   .ToLower();
                                               return $"Hello {lowerCaseValue1}";
                                           }

                                           return lowerCaseValue;
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(8, 29, 8, 50),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixAvoidsNameOfLocalDeclaredLaterInEnclosingBlock()
    {
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod(string name, bool condition)
                                  {
                                      if (condition)
                                      {
                                          return $"Hello {name.Trim().ToLower()}";
                                      }

                                      var lowerCaseValue = "default";
                                      return lowerCaseValue;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public string TestMethod(string name, bool condition)
                                       {
                                           if (condition)
                                           {
                                               var lowerCaseValue1 = name
                                                   .Trim()
                                                   .ToLower();
                                               return $"Hello {lowerCaseValue1}";
                                           }

                                           var lowerCaseValue = "default";
                                           return lowerCaseValue;
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(7, 29, 7, 50),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixAllChainsInSameInterpolatedString()
    {
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod(string first, string last)
                                  {
                                      return $"{first.Trim().ToLower()} {last.Trim().ToLower()}";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public string TestMethod(string first, string last)
                                       {
                                           var lowerCaseValue = first
                                               .Trim()
                                               .ToLower();
                                           var lowerCaseValue1 = last
                                               .Trim()
                                               .ToLower();
                                           return $"{lowerCaseValue} {lowerCaseValue1}";
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 19, 5, 41),
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 44, 5, 65),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixAllChainsInSeparateStatements()
    {
        const string source = """
                              public class Sample
                              {
                                  public void TestMethod(string first, string last)
                                  {
                                      var greeting = $"Hello {first.Trim().ToLower()}";
                                      var farewell = $"Bye {last.Trim().ToLower()}";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void TestMethod(string first, string last)
                                       {
                                           var lowerCaseValue = first
                                               .Trim()
                                               .ToLower();
                                           var greeting = $"Hello {lowerCaseValue}";
                                           var lowerCaseValue1 = last
                                               .Trim()
                                               .ToLower();
                                           var farewell = $"Bye {lowerCaseValue1}";
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 33, 5, 55),
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(6, 31, 6, 52),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixChainedMethodsInConditionalExpressionCondition()
    {
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod(string name)
                                  {
                                      return $"{name.Trim().ToLower()}" == "test" ? "yes" : "no";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public string TestMethod(string name)
                                       {
                                           var lowerCaseValue = name
                                               .Trim()
                                               .ToLower();
                                           return $"{lowerCaseValue}" == "test" ? "yes" : "no";
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 19, 5, 40),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixChainedMethodsInLeftOperandOfLogicalAnd()
    {
        const string source = """
                              public class Sample
                              {
                                  public bool TestMethod(string name, bool enabled)
                                  {
                                      return $"{name.Trim().ToLower()}" == "test" && enabled;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public bool TestMethod(string name, bool enabled)
                                       {
                                           var lowerCaseValue = name
                                               .Trim()
                                               .ToLower();
                                           return $"{lowerCaseValue}" == "test" && enabled;
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 19, 5, 40),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixChainedMethodsInLeftOperandOfLogicalOr()
    {
        const string source = """
                              public class Sample
                              {
                                  public bool TestMethod(string name, bool enabled)
                                  {
                                      return $"{name.Trim().ToLower()}" == "test" || enabled;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public bool TestMethod(string name, bool enabled)
                                       {
                                           var lowerCaseValue = name
                                               .Trim()
                                               .ToLower();
                                           return $"{lowerCaseValue}" == "test" || enabled;
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 19, 5, 40),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixChainedMethodsInLeftOperandOfCoalesce()
    {
        const string source = """
                              using System.Collections.Generic;

                              public class Sample
                              {
                                  public string TestMethod(Dictionary<string, string> values, string name)
                                  {
                                      return values.GetValueOrDefault($"{name.Trim().ToLower()}") ?? "default";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.Collections.Generic;

                                   public class Sample
                                   {
                                       public string TestMethod(Dictionary<string, string> values, string name)
                                       {
                                           var lowerCaseValue = name
                                               .Trim()
                                               .ToLower();
                                           return values.GetValueOrDefault($"{lowerCaseValue}") ?? "default";
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(7, 44, 7, 65),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixChainedMethodsInLeftOperandOfCoalesceAssignment()
    {
        const string source = """
                              using System.Collections.Generic;

                              public class Sample
                              {
                                  public void TestMethod(Dictionary<string, string?> values, string name)
                                  {
                                      values[$"{name.Trim().ToLower()}"] ??= "default";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.Collections.Generic;

                                   public class Sample
                                   {
                                       public void TestMethod(Dictionary<string, string?> values, string name)
                                       {
                                           var lowerCaseValue = name
                                               .Trim()
                                               .ToLower();
                                           values[$"{lowerCaseValue}"] ??= "default";
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(7, 19, 7, 40),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixChainedMethodsBeforeConditionalAccess()
    {
        const string source = """
                              public class Sample
                              {
                                  public int? TestMethod(string name)
                                  {
                                      return Find($"{name.Trim().ToLower()}")?.Length;
                                  }

                                  private static string? Find(string key) => key;
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public int? TestMethod(string name)
                                       {
                                           var lowerCaseValue = name
                                               .Trim()
                                               .ToLower();
                                           return Find($"{lowerCaseValue}")?.Length;
                                       }

                                       private static string? Find(string key) => key;
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 24, 5, 45),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixChainedMethodsInSwitchExpressionGoverningExpression()
    {
        const string source = """
                              public class Sample
                              {
                                  public int TestMethod(string name)
                                  {
                                      return $"{name.Trim().ToLower()}" switch
                                      {
                                          "test" => 1,
                                          _ => 0,
                                      };
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public int TestMethod(string name)
                                       {
                                           var lowerCaseValue = name
                                               .Trim()
                                               .ToLower();
                                           return $"{lowerCaseValue}" switch
                                           {
                                               "test" => 1,
                                               _ => 0,
                                           };
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 19, 5, 40),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixChainedMethodsInSwitchStatementGoverningExpression()
    {
        const string source = """
                              public class Sample
                              {
                                  public int TestMethod(string name)
                                  {
                                      switch ($"{name.Trim().ToLower()}")
                                      {
                                          case "test":
                                              return 1;
                                          default:
                                              return 0;
                                      }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public int TestMethod(string name)
                                       {
                                           var lowerCaseValue = name
                                               .Trim()
                                               .ToLower();
                                           switch ($"{lowerCaseValue}")
                                           {
                                               case "test":
                                                   return 1;
                                               default:
                                                   return 0;
                                           }
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 20, 5, 41),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixOutputNotReportedByAtc203_TwoChainedMethods()
    {
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod(string name)
                                  {
                                      return $"Hello {name.Trim().ToLower()}";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public string TestMethod(string name)
                                       {
                                           var lowerCaseValue = name
                                               .Trim()
                                               .ToLower();
                                           return $"Hello {lowerCaseValue}";
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 25, 5, 46),
        };

        return VerifyCodeFixNotReportedByMethodChainSeparationAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixOutputNotReportedByAtc203_StaticMethodFollowedByTwoMethods()
    {
        const string source = """
                              using System.Collections.Generic;

                              public class Sample
                              {
                                  public string TestMethod(List<string> items)
                                  {
                                      return $"Items: {string.Join(",", items).Trim().ToLower()}";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.Collections.Generic;

                                   public class Sample
                                   {
                                       public string TestMethod(List<string> items)
                                       {
                                           var lowerCaseValue = string.Join(",", items)
                                               .Trim()
                                               .ToLower();
                                           return $"Items: {lowerCaseValue}";
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(7, 26, 7, 66),
        };

        return VerifyCodeFixNotReportedByMethodChainSeparationAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixOutputNotReportedByAtc203_StaticMethodFollowedBySingleMethod()
    {
        // ATC203 allows a static method call followed by a single method on one line
        const string source = """
                              using System.Collections.Generic;

                              public class Sample
                              {
                                  public string TestMethod(List<string> items)
                                  {
                                      return $"Items: {string.Join(",", items).Trim()}";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.Collections.Generic;

                                   public class Sample
                                   {
                                       public string TestMethod(List<string> items)
                                       {
                                           var trimmedValue = string.Join(",", items).Trim();
                                           return $"Items: {trimmedValue}";
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(7, 26, 7, 56),
        };

        return VerifyCodeFixNotReportedByMethodChainSeparationAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixOutputNotReportedByAtc203_ThisQualifiedMethodFollowedByTwoMethods()
    {
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod()
                                  {
                                      return $"Hello {this.GetName().Trim().ToLower()}";
                                  }

                                  private string GetName() => "  Test  ";
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public string TestMethod()
                                       {
                                           var lowerCaseValue = this.GetName()
                                               .Trim()
                                               .ToLower();
                                           return $"Hello {lowerCaseValue}";
                                       }

                                       private string GetName() => "  Test  ";
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 25, 5, 56),
        };

        return VerifyCodeFixNotReportedByMethodChainSeparationAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixOutputNotReportedByAtc203_PropertyBetweenMethods()
    {
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod(string value)
                                  {
                                      return $"Length: {value.Trim().Length.ToString().PadLeft(5)}";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public string TestMethod(string value)
                                       {
                                           var formattedValue = value
                                               .Trim()
                                               .Length.ToString()
                                               .PadLeft(5);
                                           return $"Length: {formattedValue}";
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 27, 5, 68),
        };

        return VerifyCodeFixNotReportedByMethodChainSeparationAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixOutputNotReportedByAtc203_NullConditionalChain()
    {
        // ATC203 allows a null-conditional call followed by a single method on one line
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod(string? name)
                                  {
                                      return $"Hello {name?.Trim().ToLower()}";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public string TestMethod(string? name)
                                       {
                                           var lowerCaseValue = name?.Trim().ToLower();
                                           return $"Hello {lowerCaseValue}";
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 25, 5, 47),
        };

        return VerifyCodeFixNotReportedByMethodChainSeparationAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixOutputNotReportedByAtc203_ChainInLambdaArgument()
    {
        // The chain inside the lambda is no longer in an interpolated string, so it is placed on separate lines as well
        const string source = """
                              using System.Collections.Generic;
                              using System.Linq;

                              public class Sample
                              {
                                  public string TestMethod(List<string> items)
                                  {
                                      return $"First: {items.Where(x => x.Trim().ToLower() == "a").First().ToUpper()}";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.Collections.Generic;
                                   using System.Linq;

                                   public class Sample
                                   {
                                       public string TestMethod(List<string> items)
                                       {
                                           var upperCaseValue = items
                                               .Where(x => x
                                                   .Trim()
                                                   .ToLower() == "a")
                                               .First()
                                               .ToUpper();
                                           return $"First: {upperCaseValue}";
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(8, 26, 8, 87),
        };

        return VerifyCodeFixNotReportedByMethodChainSeparationAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixOutputNotReportedByAtc203_TabIndentation()
    {
        var source = IndentWithTabs("""
                                    public class Sample
                                    {
                                        public string TestMethod(string name)
                                        {
                                            return $"Hello {name.Trim().ToLower()}";
                                        }
                                    }
                                    """);

        var fixedSource = IndentWithTabs("""
                                         public class Sample
                                         {
                                             public string TestMethod(string name)
                                             {
                                                 var lowerCaseValue = name
                                                     .Trim()
                                                     .ToLower();
                                                 return $"Hello {lowerCaseValue}";
                                             }
                                         }
                                         """);

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 19, 5, 40),
        };

        return VerifyCodeFixNotReportedByMethodChainSeparationAsync(source, expected, fixedSource);
    }

    [Fact]
    [SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
    public Task FixOutputFollowsAtc203MinChainLength()
    {
        // With min_chain_length = 3, ATC203 allows 2 chained methods on one line, so the extracted chain stays on one line
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod(string name)
                                  {
                                      return $"Hello {name.Trim().ToLower()}";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public string TestMethod(string name)
                                       {
                                           var lowerCaseValue = name.Trim().ToLower();
                                           return $"Hello {lowerCaseValue}";
                                       }
                                   }
                                   """;

        var test = new CSharpCodeFixTest<InterpolationMethodChainAnalyzer, InterpolationMethodChainCodeFixProvider, DefaultVerifier>
        {
            ReferenceAssemblies = ReferenceAssemblies.Net.Net90,
            TestCode = source.NormalizeLineEndings(),
            FixedCode = fixedSource.NormalizeLineEndings(),
            CompilerDiagnostics = CompilerDiagnostics.None,
        };

        test.TestState.AnalyzerConfigFiles.Add(("/.editorconfig", "root = true\n\n[*]\nend_of_line = lf\ndotnet_diagnostic.ATC203.min_chain_length = 3\n"));
        test.ExpectedDiagnostics.Add(
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 25, 5, 46));

        return test.RunAsync();
    }

    [Fact]
    public Task NoCodeFix_ChainUsesLambdaParameter()
    {
        const string source = """
                              using System.Collections.Generic;
                              using System.Linq;

                              public class Sample
                              {
                                  public List<string> TestMethod(List<string> names)
                                  {
                                      return names.Select(name => $"Hello {name.Trim().ToLower()}").ToList();
                                  }
                              }
                              """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(8, 46, 8, 67),
        };

        return VerifyNoCodeFixAsync(source, expected);
    }

    [Fact]
    public Task NoCodeFix_ChainInLambdaBody()
    {
        // Extracting the chain out of the lambda would evaluate it once, instead of on every call
        const string source = """
                              using System;

                              public class Sample
                              {
                                  public Func<string> TestMethod(string name)
                                  {
                                      return () => $"Hello {name.Trim().ToLower()}";
                                  }
                              }
                              """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(7, 31, 7, 52),
        };

        return VerifyNoCodeFixAsync(source, expected);
    }

    [Fact]
    public Task NoCodeFix_ExpressionBodiedLocalFunction()
    {
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod(string name)
                                  {
                                      string Greet() => $"Hello {name.Trim().ToLower()}";

                                      return Greet();
                                  }
                              }
                              """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 36, 5, 57),
        };

        return VerifyNoCodeFixAsync(source, expected);
    }

    [Fact]
    public Task NoCodeFix_ExpressionBodiedMethod()
    {
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod(string name) => $"Hello {name.Trim().ToLower()}";
                              }
                              """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(3, 55, 3, 76),
        };

        return VerifyNoCodeFixAsync(source, expected);
    }

    [Fact]
    public Task NoCodeFix_FieldInitializer()
    {
        const string source = """
                              public class Sample
                              {
                                  private static readonly string Name = "  World  ";
                                  private readonly string greeting = $"Hello {Name.Trim().ToLower()}";
                              }
                              """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(4, 49, 4, 70),
        };

        return VerifyNoCodeFixAsync(source, expected);
    }

    [Fact]
    public Task NoCodeFix_EmbeddedStatementWithoutBraces()
    {
        const string source = """
                              using System;

                              public class Sample
                              {
                                  public void TestMethod(string name, bool condition)
                                  {
                                      if (condition)
                                          Console.WriteLine($"Hello {name.Trim().ToLower()}");
                                  }
                              }
                              """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(8, 40, 8, 61),
        };

        return VerifyNoCodeFixAsync(source, expected);
    }

    [Fact]
    public Task NoCodeFix_ElseIfCondition()
    {
        const string source = """
                              public class Sample
                              {
                                  public int TestMethod(string name)
                                  {
                                      if (name.Length == 0)
                                      {
                                          return 0;
                                      }
                                      else if ($"{name.Trim().ToLower()}" == "test")
                                      {
                                          return 1;
                                      }

                                      return 2;
                                  }
                              }
                              """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(9, 21, 9, 42),
        };

        return VerifyNoCodeFixAsync(source, expected);
    }

    [Fact]
    public Task NoCodeFix_LabeledStatement()
    {
        const string source = """
                              using System;

                              public class Sample
                              {
                                  public void TestMethod(string name)
                                  {
                                  start:
                                      Console.WriteLine($"Hello {name.Trim().ToLower()}");
                                      if (name.Length > 100)
                                      {
                                          goto start;
                                      }
                                  }
                              }
                              """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(8, 36, 8, 57),
        };

        return VerifyNoCodeFixAsync(source, expected);
    }

    [Fact]
    public Task NoCodeFix_WhileCondition()
    {
        // Extracting the chain out of the loop condition would evaluate it only once
        const string source = """
                              public class Sample
                              {
                                  public void TestMethod(string name)
                                  {
                                      while ($"{name.Trim().ToLower()}" != "done")
                                      {
                                          name = "done";
                                      }
                                  }
                              }
                              """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 19, 5, 40),
        };

        return VerifyNoCodeFixAsync(source, expected);
    }

    [Fact]
    public Task NoCodeFix_DoWhileCondition()
    {
        const string source = """
                              public class Sample
                              {
                                  public void TestMethod(string name)
                                  {
                                      do
                                      {
                                          name = "done";
                                      }
                                      while ($"{name.Trim().ToLower()}" != "done");
                                  }
                              }
                              """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(9, 19, 9, 40),
        };

        return VerifyNoCodeFixAsync(source, expected);
    }

    [Fact]
    public Task NoCodeFix_OutVariableDeclaredInStatement()
    {
        const string source = """
                              using System.Collections.Generic;

                              public class Sample
                              {
                                  public bool TestMethod(Dictionary<string, string> values)
                                  {
                                      return values.TryGetValue("key", out var value) && $"{value.Trim().ToLower()}" == "test";
                                  }
                              }
                              """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(7, 63, 7, 85),
        };

        return VerifyNoCodeFixAsync(source, expected);
    }

    [Fact]
    public Task NoCodeFix_PatternVariableDeclaredInStatement()
    {
        const string source = """
                              public class Sample
                              {
                                  public bool TestMethod(object value)
                                  {
                                      if (value is string text && $"{text.Trim().ToLower()}" == "test")
                                      {
                                          return true;
                                      }

                                      return false;
                                  }
                              }
                              """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 40, 5, 61),
        };

        return VerifyNoCodeFixAsync(source, expected);
    }

    [Fact]
    public Task NoCodeFix_ExceptionFilterUsesCatchVariable()
    {
        const string source = """
                              using System;

                              public class Sample
                              {
                                  public void TestMethod(Action action)
                                  {
                                      try
                                      {
                                          action();
                                      }
                                      catch (Exception ex) when ($"{ex.Message.Trim().ToLower()}" == "test")
                                      {
                                      }
                                  }
                              }
                              """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(11, 39, 11, 66),
        };

        return VerifyNoCodeFixAsync(source, expected);
    }

    [Fact]
    public Task NoCodeFix_ConditionalExpressionWhenTrue()
    {
        // Extracting the chain would also run it when str is null
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod(string? str)
                                  {
                                      return str is not null ? $"Hello {str.Trim().ToLower()}" : string.Empty;
                                  }
                              }
                              """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 43, 5, 63),
        };

        return VerifyNoCodeFixAsync(source, expected);
    }

    [Fact]
    public Task NoCodeFix_ConditionalExpressionWhenFalse()
    {
        // Extracting the chain would also run it when str is null
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod(string? str)
                                  {
                                      return str is null ? string.Empty : $"Hello {str.Trim().ToLower()}";
                                  }
                              }
                              """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 54, 5, 74),
        };

        return VerifyNoCodeFixAsync(source, expected);
    }

    [Fact]
    public Task NoCodeFix_ConditionalExpressionInsideInterpolation()
    {
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod(string? str)
                                  {
                                      return $"Hello {(str is null ? string.Empty : str.Trim().ToLower())}";
                                  }
                              }
                              """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 55, 5, 75),
        };

        return VerifyNoCodeFixAsync(source, expected);
    }

    [Fact]
    public Task NoCodeFix_RightOperandOfLogicalAnd()
    {
        const string source = """
                              public class Sample
                              {
                                  public bool TestMethod(string? str)
                                  {
                                      return str is not null && $"{str.Trim().ToLower()}" == "test";
                                  }
                              }
                              """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 38, 5, 58),
        };

        return VerifyNoCodeFixAsync(source, expected);
    }

    [Fact]
    public Task NoCodeFix_RightOperandOfLogicalOr()
    {
        const string source = """
                              public class Sample
                              {
                                  public bool TestMethod(string? str)
                                  {
                                      return str is null || $"{str.Trim().ToLower()}" == "test";
                                  }
                              }
                              """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 34, 5, 54),
        };

        return VerifyNoCodeFixAsync(source, expected);
    }

    [Fact]
    public Task NoCodeFix_RightOperandOfCoalesce()
    {
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod(string? cached, string name)
                                  {
                                      return cached ?? $"Hello {name.Trim().ToLower()}";
                                  }
                              }
                              """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 35, 5, 56),
        };

        return VerifyNoCodeFixAsync(source, expected);
    }

    [Fact]
    public Task NoCodeFix_RightOperandOfCoalesceAssignment()
    {
        const string source = """
                              public class Sample
                              {
                                  private string? greeting;

                                  public string TestMethod(string name)
                                  {
                                      greeting ??= $"Hello {name.Trim().ToLower()}";
                                      return greeting;
                                  }
                              }
                              """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(7, 31, 7, 52),
        };

        return VerifyNoCodeFixAsync(source, expected);
    }

    [Fact]
    public Task NoCodeFix_AfterConditionalAccess()
    {
        const string source = """
                              using System.Text;

                              public class Sample
                              {
                                  public void TestMethod(StringBuilder? builder, string name)
                                  {
                                      builder?.Append($"Hello {name.Trim().ToLower()}");
                                  }
                              }
                              """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(7, 34, 7, 55),
        };

        return VerifyNoCodeFixAsync(source, expected);
    }

    [Fact]
    public Task NoCodeFix_SwitchExpressionArm()
    {
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod(int option, string name)
                                  {
                                      return option switch
                                      {
                                          1 => $"Hello {name.Trim().ToLower()}",
                                          _ => string.Empty,
                                      };
                                  }
                              }
                              """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(7, 27, 7, 48),
        };

        return VerifyNoCodeFixAsync(source, expected);
    }

    [Fact]
    public Task NoCodeFix_CaseGuard()
    {
        const string source = """
                              public class Sample
                              {
                                  public int TestMethod(int option, string name)
                                  {
                                      switch (option)
                                      {
                                          case 1 when $"{name.Trim().ToLower()}" == "test":
                                              return 1;
                                          default:
                                              return 0;
                                      }
                                  }
                              }
                              """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(7, 28, 7, 49),
        };

        return VerifyNoCodeFixAsync(source, expected);
    }

    [Fact]
    public Task NoCodeFix_ExceptionFilter()
    {
        // The filter only runs when an exception is caught
        const string source = """
                              using System;

                              public class Sample
                              {
                                  public void TestMethod(Action action, string name)
                                  {
                                      try
                                      {
                                          action();
                                      }
                                      catch (InvalidOperationException) when ($"{name.Trim().ToLower()}" == "test")
                                      {
                                      }
                                  }
                              }
                              """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(11, 52, 11, 73),
        };

        return VerifyNoCodeFixAsync(source, expected);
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

    private static async Task VerifyCodeFixNotReportedByMethodChainSeparationAsync(
        string source,
        DiagnosticResult[] expected,
        string fixedSource)
    {
        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);

        // ATC203 does not report the code produced by the fix
        await CSharpAnalyzerVerifier<MethodChainSeparationAnalyzer>.VerifyAnalyzerAsync(fixedSource);
    }

    private static Task VerifyNoCodeFixAsync(
        string source,
        DiagnosticResult[] expected)
    {
        var normalizedSource = source.NormalizeLineEndings();

        // The fixed code equals the source: the test fails if a code fix is offered
        var test = new CSharpCodeFixTest<InterpolationMethodChainAnalyzer, InterpolationMethodChainCodeFixProvider, DefaultVerifier>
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

    [Fact]
    public Task NoCodeFix_SideEffectEarlierInStatement()
    {
        // Extracting the chain would read sb before sb.Append(x) has run
        const string source = """
                              using System.Text;

                              public class Sample
                              {
                                  public void TestMethod(StringBuilder sb, string x)
                                  {
                                      sb.Append(x).Append($"{sb.ToString().Trim().ToUpper()}");
                                  }
                              }
                              """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(7, 32, 7, 62),
        };

        return VerifyNoCodeFixAsync(source, expected);
    }

    [Fact]
    public Task NoCodeFix_SideEffectInEarlierInterpolationHole()
    {
        // Extracting the chain would peek before the dequeue has run
        const string source = """
                              using System.Collections.Generic;

                              public class Sample
                              {
                                  public string TestMethod(Queue<string> queue)
                                  {
                                      return $"{queue.Dequeue()} {queue.Peek().Trim().ToUpper()}";
                                  }
                              }
                              """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(7, 37, 7, 66),
        };

        return VerifyNoCodeFixAsync(source, expected);
    }

    [Fact]
    public Task FixChainedMethodsWithSideEffectLaterInStatement()
    {
        // Next() runs after the chain in both versions, so extracting the chain is safe
        const string source = """
                              public class Sample
                              {
                                  public void TestMethod(string name)
                                  {
                                      Log($"{name.Trim().ToLower()}", Next());
                                  }

                                  private static void Log(string message, int value)
                                  {
                                  }

                                  private static int Next() => 1;
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void TestMethod(string name)
                                       {
                                           var lowerCaseValue = name
                                               .Trim()
                                               .ToLower();
                                           Log($"{lowerCaseValue}", Next());
                                       }

                                       private static void Log(string message, int value)
                                       {
                                       }

                                       private static int Next() => 1;
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 16, 5, 37),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixChainedMethodsWithNameofEarlierInInterpolation()
    {
        // nameof(...) is evaluated at compile time, so it is not a side effect
        const string source = """
                              public class Sample
                              {
                                  public string TestMethod(string value)
                                  {
                                      return $"{nameof(TestMethod)}: {value.Trim().ToLower()}";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public string TestMethod(string value)
                                       {
                                           var lowerCaseValue = value
                                               .Trim()
                                               .ToLower();
                                           return $"{nameof(TestMethod)}: {lowerCaseValue}";
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 41, 5, 63),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixChainedMethodsWithLambdaEarlierInStatement()
    {
        // The call inside the lambda does not run before the chain, so extracting the chain is safe
        const string source = """
                              public class Sample
                              {
                                  public void TestMethod(string name)
                                  {
                                      Run(() => Next(), $"{name.Trim().ToLower()}");
                                  }

                                  private static void Run(System.Func<int> action, string message)
                                  {
                                  }

                                  private static int Next() => 1;
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void TestMethod(string name)
                                       {
                                           var lowerCaseValue = name
                                               .Trim()
                                               .ToLower();
                                           Run(() => Next(), $"{lowerCaseValue}");
                                       }

                                       private static void Run(System.Func<int> action, string message)
                                       {
                                       }

                                       private static int Next() => 1;
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC204",
                DiagnosticSeverity.Info)
                .WithSpan(5, 30, 5, 51),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }
}