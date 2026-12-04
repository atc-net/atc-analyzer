namespace Atc.Analyzer.Tests.Rules.Style;

#pragma warning disable SA1135 // Using directives must be qualified
using CodeFixVerifier = CSharpCodeFixVerifier<ParameterSeparationAnalyzer, ParameterSeparationCodeFixProvider>;
#pragma warning restore SA1135 // Using directives must be qualified

[SuppressMessage("", "AsyncFixer01:The method does not need to use async/await", Justification = "OK - Test code")]
public sealed class ParameterSeparationCodeFixProviderTests
{
    [Fact]
    public async Task FixMethod_TwoParametersOnSameLine()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Process(int id, string name)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Process(
                                           int id,
                                           string name)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 24, 3, 45),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixMethod_ThreeParametersOnSameLine()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Process(int id, string name, bool active)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Process(
                                           int id,
                                           string name,
                                           bool active)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 24, 3, 58),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixMethod_WithModifiers()
    {
        const string source = """
                              using System.Threading.Tasks;

                              public class Sample
                              {
                                  public static async Task ProcessAsync(int id, string name)
                                  {
                                      await Task.CompletedTask;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.Threading.Tasks;

                                   public class Sample
                                   {
                                       public static async Task ProcessAsync(
                                           int id,
                                           string name)
                                       {
                                           await Task.CompletedTask;
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(5, 42, 5, 63),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixMethod_WithDefaultValues()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Process(int id = 0, string name = "default")
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Process(
                                           int id = 0,
                                           string name = "default")
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 24, 3, 61),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixMethod_WithNullableParameters()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Process(int? id, string? name)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Process(
                                           int? id,
                                           string? name)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 24, 3, 47),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixMethod_WithGenericParameters()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Process<T>(T value, string name)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Process<T>(
                                           T value,
                                           string name)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 27, 3, 49),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixConstructor_TwoParametersOnSameLine()
    {
        const string source = """
                              public class Sample
                              {
                                  public Sample(int id, string name)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public Sample(
                                           int id,
                                           string name)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 18, 3, 39),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixConstructor_WithMultipleParameters()
    {
        const string source = """
                              using System;

                              public class Sample
                              {
                                  public Sample(int id, string name, bool active, DateTime created)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System;

                                   public class Sample
                                   {
                                       public Sample(
                                           int id,
                                           string name,
                                           bool active,
                                           DateTime created)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(5, 18, 5, 70),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixLocalFunction_TwoParametersOnSameLine()
    {
        const string source = """
                              public class Sample
                              {
                                  public void ProcessData()
                                  {
                                      int Calculate(int x, int y)
                                      {
                                          return x + y;
                                      }

                                      var result = Calculate(1, 2);
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void ProcessData()
                                       {
                                           int Calculate(
                                               int x,
                                               int y)
                                           {
                                               return x + y;
                                           }

                                           var result = Calculate(1, 2);
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(5, 22, 5, 36),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixDelegate_TwoParametersOnSameLine()
    {
        const string source = """
                              using System;

                              public delegate void ProcessHandler(object sender, EventArgs e);
                              """;

        const string fixedSource = """
                                   using System;

                                   public delegate void ProcessHandler(
                                       object sender,
                                       EventArgs e);
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 36, 3, 64),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixDelegate_ThreeParametersOnSameLine()
    {
        const string source = """
                              using System;

                              public delegate void ProcessHandler(object sender, EventArgs e, string message);
                              """;

        const string fixedSource = """
                                   using System;

                                   public delegate void ProcessHandler(
                                       object sender,
                                       EventArgs e,
                                       string message);
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 36, 3, 80),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixMethod_NestedClass()
    {
        const string source = """
                              public class Outer
                              {
                                  public class Inner
                                  {
                                      public void Process(int id, string name)
                                      {
                                      }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Outer
                                   {
                                       public class Inner
                                       {
                                           public void Process(
                                               int id,
                                               string name)
                                           {
                                           }
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(5, 28, 5, 49),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixMethod_DeeplyNestedClass()
    {
        const string source = """
                              public class Level1
                              {
                                  public class Level2
                                  {
                                      public class Level3
                                      {
                                          public void Process(int id, string name)
                                          {
                                          }
                                      }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Level1
                                   {
                                       public class Level2
                                       {
                                           public class Level3
                                           {
                                               public void Process(
                                                   int id,
                                                   string name)
                                               {
                                               }
                                           }
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(7, 32, 7, 53),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixMethod_WithAttributes()
    {
        const string source = """
                              using System;

                              public class Sample
                              {
                                  [Obsolete("Use ProcessNew instead")]
                                  public void Process(int id, string name)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System;

                                   public class Sample
                                   {
                                       [Obsolete("Use ProcessNew instead")]
                                       public void Process(
                                           int id,
                                           string name)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(6, 24, 6, 45),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixMethod_WithParamModifiers()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Process(ref int id, out string name)
                                  {
                                      name = "test";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Process(
                                           ref int id,
                                           out string name)
                                       {
                                           name = "test";
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 24, 3, 53),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixMethod_WithParamsKeyword()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Process(string name, params int[] values)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Process(
                                           string name,
                                           params int[] values)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 24, 3, 58),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixMethod_WithComplexTypes()
    {
        const string source = """
                              using System.Collections.Generic;

                              public class Sample
                              {
                                  public void Process(Dictionary<string, int> data, List<string> names)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.Collections.Generic;

                                   public class Sample
                                   {
                                       public void Process(
                                           Dictionary<string, int> data,
                                           List<string> names)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(5, 24, 5, 74),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixMethod_InterfaceMethod()
    {
        const string source = """
                              public interface ISample
                              {
                                  void Process(int id, string name);
                              }
                              """;

        const string fixedSource = """
                                   public interface ISample
                                   {
                                       void Process(
                                           int id,
                                           string name);
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 17, 3, 38),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixMethod_AbstractMethod()
    {
        const string source = """
                              public abstract class Sample
                              {
                                  public abstract void Process(int id, string name);
                              }
                              """;

        const string fixedSource = """
                                   public abstract class Sample
                                   {
                                       public abstract void Process(
                                           int id,
                                           string name);
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 33, 3, 54),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixMethod_ExpressionBodiedMethod()
    {
        const string source = """
                              public class Sample
                              {
                                  public int Add(int x, int y) => x + y;
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public int Add(
                                           int x,
                                           int y) => x + y;
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 19, 3, 33),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact(Skip = "Primary constructors are not supported by ParameterSeparationAnalyzer")]
    public async Task FixConstructor_PrimaryConstructor()
    {
        const string source = """
                              public class Sample(int id, string name)
                              {
                              }
                              """;

        const string fixedSource = """
                                   public class Sample(
                                       int id,
                                       string name)
                                   {
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 13, 1, 34),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact(Skip = "Primary constructors (record) are not supported by ParameterSeparationAnalyzer")]
    public async Task FixMethod_RecordPrimaryConstructor()
    {
        const string source = """
                              public record Sample(int Id, string Name);
                              """;

        const string fixedSource = """
                                   public record Sample(
                                       int Id,
                                       string Name);
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 14, 1, 34),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixLocalFunction_StaticLocalFunction()
    {
        const string source = """
                              public class Sample
                              {
                                  public void ProcessData()
                                  {
                                      static int Calculate(int x, int y)
                                      {
                                          return x + y;
                                      }

                                      var result = Calculate(1, 2);
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void ProcessData()
                                       {
                                           static int Calculate(
                                               int x,
                                               int y)
                                           {
                                               return x + y;
                                           }

                                           var result = Calculate(1, 2);
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(5, 29, 5, 43),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    // ===== COMMENTS AND TRIVIA =====
    [Fact]
    public async Task FixMethod_KeepsBlockCommentBetweenParameters()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Process(int id, /* the name */ string name)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Process(
                                           int id,
                                           /* the name */ string name)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 24, 3, 60),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixMethod_KeepsLineCommentAfterComma()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Process(int id, string name, // the name
                                      bool flag)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Process(
                                           int id,
                                           string name, // the name
                                           bool flag)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 24, 4, 19),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixMethod_KeepsLineCommentAfterOpenParen()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Process( // the values
                                      int id, string name)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Process( // the values
                                           int id,
                                           string name)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 24, 4, 29),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixMethod_KeepsOwnLineCommentBeforeParameter_Reindented()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Process(int id,
                                          // the name, misaligned
                                          string name, bool flag)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Process(
                                           int id,
                                           // the name, misaligned
                                           string name,
                                           bool flag)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 24, 5, 36),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixMethod_KeepsLineCommentAfterLastParameter()
    {
        // The comment keeps the closing paren on its own line
        const string source = """
                              public class Sample
                              {
                                  public void Process(int id, string name // the name
                                  )
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Process(
                                           int id,
                                           string name // the name
                                       )
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 24, 4, 6),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixMethod_KeepsBlockCommentBeforeCloseParen()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Process(int id, string name /* the name */)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Process(
                                           int id,
                                           string name /* the name */)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 24, 3, 60),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixMethod_CloseParenOnOwnLineWithoutComment_IsJoined()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Process(int id, string name
                                  )
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Process(
                                           int id,
                                           string name)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 24, 4, 6),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixMethod_PreprocessorDirectiveInParameterList_NoFixOffered()
    {
        // Directives cannot be re-flowed safely, so no fix is offered (the directive must not be lost)
        const string source = """
                              public class Sample
                              {
                                  public void Process(
                              #if DEBUG
                                      int id,
                              #endif
                                      string name, bool flag)
                                  {
                                  }
                              }
                              """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 24, 7, 32),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, source);
    }

    [Fact]
    public async Task FixMethod_LineCommentBetweenParameterAndComma_NoFixOffered()
    {
        // The comma would have to move past the single-line comment, so no fix is offered
        const string source = """
                              public class Sample
                              {
                                  public void Process(int id // the identifier
                                      , string name, bool flag)
                                  {
                                  }
                              }
                              """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 24, 4, 34),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, source);
    }

    [Fact]
    public async Task FixMethod_ParameterStartsOnLineWherePreviousMultiLineParameterEnds()
    {
        const string source = """
                              using System.Diagnostics.CodeAnalysis;

                              public class Sample
                              {
                                  public void Process(
                                      [NotNull]
                                      object? value, int count)
                                  {
                                      value = new object();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.Diagnostics.CodeAnalysis;

                                   public class Sample
                                   {
                                       public void Process(
                                           [NotNull]
                                           object? value,
                                           int count)
                                       {
                                           value = new object();
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(5, 24, 7, 34),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixMethod_WithParameterAttributes()
    {
        const string source = """
                              using System.Diagnostics.CodeAnalysis;

                              public class Sample
                              {
                                  public bool TryGet([NotNullWhen(true)] string? key, [MaybeNullWhen(false)] out string value)
                                  {
                                      value = key;
                                      return key is not null;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.Diagnostics.CodeAnalysis;

                                   public class Sample
                                   {
                                       public bool TryGet(
                                           [NotNullWhen(true)] string? key,
                                           [MaybeNullWhen(false)] out string value)
                                       {
                                           value = key;
                                           return key is not null;
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(5, 23, 5, 97),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    // ===== INDENTATION =====
    [Fact]
    public async Task FixMethod_TabIndentation()
    {
        // Built with escapes so the tabs are explicit; every parameter gets the same tab indentation
        const string source =
            "public class Sample\n" +
            "{\n" +
            "\tpublic void Process(int id, string name)\n" +
            "\t{\n" +
            "\t}\n" +
            "}";

        const string fixedSource =
            "public class Sample\n" +
            "{\n" +
            "\tpublic void Process(\n" +
            "\t\tint id,\n" +
            "\t\tstring name)\n" +
            "\t{\n" +
            "\t}\n" +
            "}";

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 21, 3, 42),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    [SuppressMessage("", "S2699:Add at least one assertion to this test case", Justification = "OK - RunAsync is the assertion")]
    public async Task FixDelegate_IndentStyleTab_UnindentedDeclaration()
    {
        // The declaration has no indentation of its own, so indent_style decides the indentation unit
        const string source = "public delegate void Handler(object sender, int value);";

        const string fixedSource =
            "public delegate void Handler(\n" +
            "\tobject sender,\n" +
            "\tint value);";

        var test = new CSharpCodeFixTest<ParameterSeparationAnalyzer, ParameterSeparationCodeFixProvider, DefaultVerifier>
        {
            ReferenceAssemblies = ReferenceAssemblies.Net.Net90,
            TestCode = source,
            FixedCode = fixedSource,
            CompilerDiagnostics = CompilerDiagnostics.None,
        };

        test.TestState.AnalyzerConfigFiles.Add(("/.editorconfig", "root = true\n\n[*]\nend_of_line = lf\nindent_style = tab\n"));
        test.ExpectedDiagnostics.Add(
            new DiagnosticResult("ATC202", DiagnosticSeverity.Warning)
                .WithSpan(1, 29, 1, 55));

        await test.RunAsync();
    }

    [Fact]
    public async Task FixDelegate_WhitespaceOnlyLineAboveDeclaration()
    {
        // The blank line above the delegate contains spaces; the indentation must come from the delegate's own line.
        // Built with concatenation so editors cannot strip the whitespace-only line.
        const string source =
            "namespace MyCompany.Events;\n" +
            "    \n" +
            "public delegate void Handler(object sender, int value);";

        const string fixedSource =
            "namespace MyCompany.Events;\n" +
            "    \n" +
            "public delegate void Handler(\n" +
            "    object sender,\n" +
            "    int value);";

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 29, 3, 55),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixMethod_BlockCommentBeforeDeclarationOnSameLine()
    {
        // The parameters are indented one level deeper than the line, not relative to the comment
        const string source = """
                              public class Sample
                              {
                                  /* legacy */ public void Process(int id, string name)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       /* legacy */ public void Process(
                                           int id,
                                           string name)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 37, 3, 58),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    // ===== OTHER DECLARATIONS =====
    [Fact]
    public async Task FixMethod_GenericConstraintsStayAfterCloseParen()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Process<TKey, TValue>(TKey key, TValue value) where TKey : notnull
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Process<TKey, TValue>(
                                           TKey key,
                                           TValue value) where TKey : notnull
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 38, 3, 62),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixTopLevelLocalFunction()
    {
        const string source = """
                              int Add(int a, int b) => a + b;

                              System.Console.WriteLine(Add(1, 2));
                              """;

        const string fixedSource = """
                                   int Add(
                                       int a,
                                       int b) => a + b;

                                   System.Console.WriteLine(Add(1, 2));
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 8, 1, 22),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixAll_MethodWithLocalFunctionAndDelegate()
    {
        // The local function is fixed inside the method whose own parameter list is fixed too
        const string source = """
                              public class Sample
                              {
                                  public void Process(int id, string name)
                                  {
                                      int Add(int a, int b) => a + b;
                                  }

                                  public delegate void Handler(object sender, int value);
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Process(
                                           int id,
                                           string name)
                                       {
                                           int Add(
                                               int a,
                                               int b) => a + b;
                                       }

                                       public delegate void Handler(
                                           object sender,
                                           int value);
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 24, 3, 45),
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(5, 16, 5, 30),
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(8, 33, 8, 59),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    // ===== FIRST PARAMETER ON THE LINE OF THE OPENING PARENTHESIS =====
    [Fact]
    public async Task FixMethod_FirstParameterOnOpenParenLine()
    {
        const string source = """
                              public class Sample
                              {
                                  public void M(int a,
                                      int b)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void M(
                                           int a,
                                           int b)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 18, 4, 15),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixMethod_FirstParameterOnOpenParenLine_AlignedUnderParen_IsReindented()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Process(int id,
                                                      string name,
                                                      bool flag)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Process(
                                           int id,
                                           string name,
                                           bool flag)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 24, 5, 35),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixMethod_FirstParameterOnOpenParenLine_KeepsLineCommentAfterFirstParameter()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Process(int id, // the identifier
                                      string name)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Process(
                                           int id, // the identifier
                                           string name)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 24, 4, 21),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixMethod_FirstParameterOnOpenParenLine_KeepsBlockCommentBeforeFirstParameter()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Process(/* the identifier */ int id,
                                      string name)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Process(
                                           /* the identifier */ int id,
                                           string name)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 24, 4, 21),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixMethod_FirstParameterOnOpenParenLine_PreprocessorDirective_NoFixOffered()
    {
        // Directives cannot be re-flowed safely, so no fix is offered (the directive must not be lost)
        const string source = """
                              public class Sample
                              {
                                  public void Process(int id,
                              #if DEBUG
                                      string trace,
                              #endif
                                      bool flag)
                                  {
                                  }
                              }
                              """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 24, 7, 19),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, source);
    }

    // ===== OPERATORS =====
    [Fact]
    public async Task FixOperator_TwoParametersOnSameLine()
    {
        const string source = """
                              public readonly struct Money
                              {
                                  public static Money operator +(Money left, Money right) => left;
                              }
                              """;

        const string fixedSource = """
                                   public readonly struct Money
                                   {
                                       public static Money operator +(
                                           Money left,
                                           Money right) => left;
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 35, 3, 60),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixOperator_FirstParameterOnOpenParenLine()
    {
        const string source = """
                              public readonly struct Money
                              {
                                  public static bool operator ==(Money left,
                                                                 Money right)
                                  {
                                      return true;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public readonly struct Money
                                   {
                                       public static bool operator ==(
                                           Money left,
                                           Money right)
                                       {
                                           return true;
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 35, 4, 48),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public async Task FixConversionOperator_TwoParametersOnSameLine()
    {
        // Deliberately invalid C#: a conversion operator takes exactly one parameter.
        // The parameter list is still fixed like any other declaration.
        const string source = """
                              public readonly struct Money
                              {
                                  public static implicit operator decimal(Money value, int scale) => 0m;

                                  public static explicit operator Money(decimal amount, string currency) => default;
                              }
                              """;

        const string fixedSource = """
                                   public readonly struct Money
                                   {
                                       public static implicit operator decimal(
                                           Money value,
                                           int scale) => 0m;

                                       public static explicit operator Money(
                                           decimal amount,
                                           string currency) => default;
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 44, 3, 68),
            new DiagnosticResult(
                "ATC202",
                DiagnosticSeverity.Warning)
                .WithSpan(5, 42, 5, 75),
        };

        await CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }
}