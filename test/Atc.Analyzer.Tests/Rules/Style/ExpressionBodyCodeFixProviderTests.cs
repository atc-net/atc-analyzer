namespace Atc.Analyzer.Tests.Rules.Style;

#pragma warning disable SA1135 // Using directives must be qualified
using CodeFixVerifier = CSharpCodeFixVerifier<ExpressionBodyAnalyzer, ExpressionBodyCodeFixProvider>;
#pragma warning restore SA1135 // Using directives must be qualified

[SuppressMessage("", "AsyncFixer01:The method does not need to use async/await", Justification = "OK - Test code")]
public sealed class ExpressionBodyCodeFixProviderTests
{
    // ===== CONVERT BLOCK BODY TO EXPRESSION BODY =====
    [Fact]
    public Task FixMethod_ConvertToExpressionBody_SimpleReturn()
    {
        const string source = """
                              public class Sample
                              {
                                  public static string GetData()
                                  {
                                      return "Sample Data";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static string GetData() => "Sample Data";
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 26, 3, 33),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_ConvertToExpressionBody_IntReturn()
    {
        const string source = """
                              public class Sample
                              {
                                  public static int GetNumber()
                                  {
                                      return 42;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static int GetNumber() => 42;
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 23, 3, 32),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_ConvertToExpressionBody_Calculation()
    {
        const string source = """
                              public class Sample
                              {
                                  public static int Calculate(int x, int y)
                                  {
                                      return x + y;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static int Calculate(int x, int y) => x + y;
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 23, 3, 32),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_ConvertToExpressionBody_MethodCall()
    {
        const string source = """
                              public class Sample
                              {
                                  public static string GetUpperCase(string input)
                                  {
                                      return input.ToUpper();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static string GetUpperCase(string input) => input.ToUpper();
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 26, 3, 38),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_ConvertToExpressionBody_TernaryExpression()
    {
        const string source = """
                              public class Sample
                              {
                                  public static int GetValue(bool condition)
                                  {
                                      return condition ? 1 : 0;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static int GetValue(bool condition) => condition ? 1 : 0;
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 23, 3, 31),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_ConvertToExpressionBody_NullCoalescing()
    {
        const string source = """
                              public class Sample
                              {
                                  public static string GetName(string? input)
                                  {
                                      return input ?? "default";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static string GetName(string? input) => input ?? "default";
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 26, 3, 33),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_ConvertToExpressionBody_AsyncMethod()
    {
        const string source = """
                              using System.Threading.Tasks;

                              public class Sample
                              {
                                  public static async Task<string> GetAsync()
                                  {
                                      return await Task.FromResult("x");
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.Threading.Tasks;

                                   public class Sample
                                   {
                                       public static async Task<string> GetAsync() => await Task.FromResult("x");
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(5, 38, 5, 46),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_ConvertToExpressionBody_Lambda()
    {
        const string source = """
                              using System;

                              public class Sample
                              {
                                  public static Func<int, int> GetMultiplier(int factor)
                                  {
                                      return x => x * factor;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System;

                                   public class Sample
                                   {
                                       public static Func<int, int> GetMultiplier(int factor) => x => x * factor;
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(5, 34, 5, 47),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_ConvertToExpressionBody_NewObject()
    {
        const string source = """
                              public class Sample
                              {
                                  public static object CreateObject()
                                  {
                                      return new object();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static object CreateObject() => new object();
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 26, 3, 38),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_ConvertToExpressionBody_Array()
    {
        const string source = """
                              public class Sample
                              {
                                  public static int[] GetArray()
                                  {
                                      return new[] { 1, 2, 3 };
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static int[] GetArray() => new[] { 1, 2, 3 };
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 25, 3, 33),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_ConvertToExpressionBody_GenericMethod()
    {
        const string source = """
                              public class Sample
                              {
                                  public static T GetDefault<T>()
                                  {
                                      return default(T)!;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static T GetDefault<T>() => default(T)!;
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 21, 3, 31),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_ConvertToExpressionBody_PrivateMethod()
    {
        const string source = """
                              public class Sample
                              {
                                  private static string GetData()
                                  {
                                      return "Sample Data";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       private static string GetData() => "Sample Data";
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 27, 3, 34),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_ConvertToExpressionBody_InstanceMethod()
    {
        const string source = """
                              public class Sample
                              {
                                  public string GetData()
                                  {
                                      return "Sample Data";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public string GetData() => "Sample Data";
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 19, 3, 26),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixAccessor_ConvertToExpressionBody_GetAccessor()
    {
        const string source = """
                              public class Sample
                              {
                                  private string name = string.Empty;

                                  public string Name
                                  {
                                      get
                                      {
                                          return name;
                                      }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       private string name = string.Empty;

                                       public string Name
                                       {
                                           get => name;
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(7, 9, 7, 12),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    // ===== MOVE ARROW TO NEW LINE (LINE TOO LONG) =====
    [Fact]
    public Task FixMethod_MoveArrowToNewLine_LineTooLong()
    {
        const string source = """
                              public class Sample
                              {
                                  public static string GetData() => "Sample Dataaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static string GetData()
                                           => "Sample Dataaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 36, 3, 38),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    // ===== MOVE ARROW TO NEW LINE (MULTI-LINE TERNARY) =====
    [Fact]
    public Task FixMethod_MoveArrowToNewLine_MultiLineTernary()
    {
        const string source = """
                              public class Sample
                              {
                                  private static string[] SetHelpArgumentIfNeeded(string[] args) =>
                                      args.Length == 0
                                          ? new[] { "help" }
                                          : args;
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       private static string[] SetHelpArgumentIfNeeded(string[] args)
                                           => args.Length == 0
                                               ? new[] { "help" }
                                               : args;
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 68, 3, 70),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    // ===== CONVERT BLOCK BODY - COMMENTS AND TRIVIA =====
    [Fact]
    public Task FixMethod_ConvertToExpressionBody_KeepsCommentBeforeReturn()
    {
        const string source = """
                              public class Sample
                              {
                                  public static string GetData()
                                  {
                                      // The value is fixed
                                      return "Sample Data";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static string GetData()
                                           // The value is fixed
                                           => "Sample Data";
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 26, 3, 33),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_ConvertToExpressionBody_KeepsTrailingComment()
    {
        const string source = """
                              public class Sample
                              {
                                  public static string GetData()
                                  {
                                      return "Sample Data"; // for now
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static string GetData() => "Sample Data"; // for now
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 26, 3, 33),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_ConvertToExpressionBody_KeepsCommentOnHeaderLine()
    {
        const string source = """
                              public class Sample
                              {
                                  public static string GetData() // fixed value
                                  {
                                      return "Sample Data";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static string GetData() // fixed value
                                           => "Sample Data";
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 26, 3, 33),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_ConvertToExpressionBody_KeepsMultiLineCommentOnHeaderLine()
    {
        const string source = """
                              public class Sample
                              {
                                  public static string GetData() /* fixed value */
                                  {
                                      return "Sample Data";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static string GetData() /* fixed value */ => "Sample Data";
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 26, 3, 33),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_ConvertToExpressionBody_KeepsCommentsAfterReturn()
    {
        const string source = """
                              public class Sample
                              {
                                  public static string GetData()
                                  {
                                      return "Sample Data";
                                      // TODO: configurable
                                      // when it is available
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static string GetData() => "Sample Data"; // TODO: configurable
                                       // when it is available
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 26, 3, 33),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixAccessor_ConvertToExpressionBody_KeepsCommentBeforeReturn()
    {
        const string source = """
                              public class Sample
                              {
                                  private string name = string.Empty;

                                  public string Name
                                  {
                                      get
                                      {
                                          // Cached value
                                          return name;
                                      }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       private string name = string.Empty;

                                       public string Name
                                       {
                                           get
                                               // Cached value
                                               => name;
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(7, 9, 7, 12),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_ConvertToExpressionBody_SingleLineBody_KeepsBlankLineBeforeNextMember()
    {
        const string source = """
                              public class Sample
                              {
                                  public static string GetData() { return "Sample Data"; }

                                  public static int GetNumber() => 42;
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static string GetData() => "Sample Data";

                                       public static int GetNumber() => 42;
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 26, 3, 33),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixAccessor_ConvertToExpressionBody_SingleLineProperty()
    {
        const string source = """
                              public class Sample
                              {
                                  private string name = string.Empty;

                                  public string Name { get { return name; } }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       private string name = string.Empty;

                                       public string Name { get => name; }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(5, 26, 5, 29),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    // ===== CONVERT BLOCK BODY - LAYOUT =====
    [Fact]
    public Task FixMethod_ConvertToExpressionBody_LongExpression_ArrowOnNewLine()
    {
        const string source = """
                              public class Sample
                              {
                                  public static string GetData()
                                  {
                                      return "Sample Dataaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static string GetData()
                                           => "Sample Dataaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 26, 3, 33),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_ConvertToExpressionBody_ExactlyAtMaxLineLength_StaysInline()
    {
        // The converted line is exactly 80 characters
        const string source = """
                              public class Sample
                              {
                                  public static string GetData()
                                  {
                                      return "bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static string GetData() => "bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb";
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 26, 3, 33),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_ConvertToExpressionBody_OneOverMaxLineLength_ArrowOnNewLine()
    {
        // The converted line would be 81 characters
        const string source = """
                              public class Sample
                              {
                                  public static string GetData()
                                  {
                                      return "bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static string GetData()
                                           => "bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb";
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 26, 3, 33),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_ConvertToExpressionBody_CustomMaxLineLength_StaysInline()
    {
        // The converted line is longer than 80 but within the configured 120 characters
        const string source = """
                              public class Sample
                              {
                                  public static string GetData()
                                  {
                                      return "Sample Dataaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static string GetData() => "Sample Dataaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 26, 3, 33),
        };

        return VerifyCodeFixWithEditorConfigAsync(source, expected, fixedSource, "dotnet_diagnostic.ATC210.max_line_length = 120");
    }

    [Fact]
    public Task FixMethod_ConvertToExpressionBody_MultiLineTernary_ArrowOnNewLine()
    {
        const string source = """
                              public class Sample
                              {
                                  private static string[] SetArgs(string[] args)
                                  {
                                      return args.Length == 0
                                          ? new[] { "help" }
                                          : args;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       private static string[] SetArgs(string[] args)
                                           => args.Length == 0
                                               ? new[] { "help" }
                                               : args;
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 29, 3, 36),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_ConvertToExpressionBody_WrappedParameters()
    {
        const string source = """
                              public class Sample
                              {
                                  public static int Calculate(
                                      int x,
                                      int y)
                                  {
                                      return x + y;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static int Calculate(
                                           int x,
                                           int y) => x + y;
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 23, 3, 32),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_ConvertToExpressionBody_ConstraintClauseOnOwnLine()
    {
        const string source = """
                              public class Sample
                              {
                                  public static T Create<T>()
                                      where T : new()
                                  {
                                      return new T();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static T Create<T>()
                                           where T : new() => new T();
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 21, 3, 27),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_ConvertToExpressionBody_RefReturn()
    {
        const string source = """
                              public class Sample
                              {
                                  private int value;

                                  public ref int GetValueRef()
                                  {
                                      return ref value;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       private int value;

                                       public ref int GetValueRef() => ref value;
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(5, 20, 5, 31),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_ConvertToExpressionBody_KeepsAttributes()
    {
        const string source = """
                              public class Sample
                              {
                                  [System.Obsolete("Use GetNewData instead")]
                                  public static string GetData()
                                  {
                                      return "Sample Data";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       [System.Obsolete("Use GetNewData instead")]
                                       public static string GetData() => "Sample Data";
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(4, 26, 4, 33),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_ConvertToExpressionBody_InterfaceDefaultMethod()
    {
        const string source = """
                              public interface ISample
                              {
                                  string GetData()
                                  {
                                      return "Sample Data";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public interface ISample
                                   {
                                       string GetData() => "Sample Data";
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 12, 3, 19),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixAccessor_ConvertToExpressionBody_IndexerGetter()
    {
        const string source = """
                              public class Sample
                              {
                                  private readonly int[] values = new int[10];

                                  public int this[int index]
                                  {
                                      get
                                      {
                                          return values[index];
                                      }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       private readonly int[] values = new int[10];

                                       public int this[int index]
                                       {
                                           get => values[index];
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(7, 9, 7, 12),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixAccessor_ConvertToExpressionBody_LongExpression_StaysInline()
    {
        // Property accessors are not checked for line length, so the arrow stays inline
        const string source = """
                              public class Sample
                              {
                                  private string? first;
                                  private string? second;

                                  public string Name
                                  {
                                      get
                                      {
                                          return first ?? second ?? "This is a very long default value for the property getter";
                                      }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       private string? first;
                                       private string? second;

                                       public string Name
                                       {
                                           get => first ?? second ?? "This is a very long default value for the property getter";
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(8, 9, 8, 12),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixAccessor_ConvertToExpressionBody_MultiLineTernary_ArrowOnNewLine()
    {
        const string source = """
                              public class Sample
                              {
                                  private bool flag;

                                  public int Value
                                  {
                                      get
                                      {
                                          return flag
                                              ? 1
                                              : 0;
                                      }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       private bool flag;

                                       public int Value
                                       {
                                           get
                                               => flag
                                                   ? 1
                                                   : 0;
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(7, 9, 7, 12),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    // ===== MOVE ARROW TO NEW LINE - HEADER LAYOUTS =====
    [Fact]
    public Task FixMethod_MoveArrowToNewLine_ConstraintClauseOnHeaderLine()
    {
        const string source = """
                              public class Sample
                              {
                                  public static T CreateInstanceOfTheGivenType<T>() where T : class, new() => new T();
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static T CreateInstanceOfTheGivenType<T>() where T : class, new()
                                           => new T();
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 78, 3, 80),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_MoveArrowToNewLine_ConstraintClauseOnOwnLine()
    {
        const string source = """
                              public class Sample
                              {
                                  public static string Describe<T>()
                                      where T : class => "Description of the type parameter that is quite long";
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static string Describe<T>()
                                           where T : class
                                           => "Description of the type parameter that is quite long";
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(4, 25, 4, 27),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_MoveArrowToNewLine_WrappedParameters()
    {
        const string source = """
                              public class Sample
                              {
                                  public static string GetData(
                                      int x,
                                      int y) => "Sample Dataaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static string GetData(
                                           int x,
                                           int y)
                                           => "Sample Dataaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(5, 16, 5, 18),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    // ===== MOVE ARROW TO NEW LINE - EXPRESSION LAYOUTS =====
    [Fact]
    public Task FixMethod_MoveArrowToNewLine_TernaryStartingOnArrowLine_IndentsContinuationLines()
    {
        const string source = """
                              public class Sample
                              {
                                  private static string[] SetArgs(string[] args) => args.Length == 0
                                      ? new[] { "help" }
                                      : args;
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       private static string[] SetArgs(string[] args)
                                           => args.Length == 0
                                               ? new[] { "help" }
                                               : args;
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 52, 3, 54),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_MoveArrowToNewLine_MethodChainStartingOnArrowLine_IndentsContinuationLines()
    {
        const string source = """
                              using System.Collections.Generic;
                              using System.Linq;

                              public class Sample
                              {
                                  public static IEnumerable<string> GetNames(IEnumerable<string> items) => items.Where(x => x.Length > 0)
                                      .Select(x => x.ToUpperInvariant());
                              }
                              """;

        const string fixedSource = """
                                   using System.Collections.Generic;
                                   using System.Linq;

                                   public class Sample
                                   {
                                       public static IEnumerable<string> GetNames(IEnumerable<string> items)
                                           => items.Where(x => x.Length > 0)
                                               .Select(x => x.ToUpperInvariant());
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(6, 75, 6, 77),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_MoveArrowToNewLine_KeepsCommentAfterArrow()
    {
        const string source = """
                              public class Sample
                              {
                                  private static string[] SetArgs(string[] args) => // fall back to help
                                      args.Length == 0
                                          ? new[] { "help" }
                                          : args;
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       private static string[] SetArgs(string[] args)
                                           // fall back to help
                                           => args.Length == 0
                                               ? new[] { "help" }
                                               : args;
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 52, 3, 54),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_MoveArrowToNewLine_KeepsCommentBeforeArrow()
    {
        const string source = """
                              public class Sample
                              {
                                  public static string GetData() /* fixed */ => "Sample Dataaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static string GetData() /* fixed */
                                           => "Sample Dataaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 48, 3, 50),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    // ===== MOVE ARROW TO NEW LINE - PROPERTIES AND ACCESSORS =====
    [Fact]
    public Task FixProperty_MoveArrowToNewLine_LineTooLong()
    {
        const string source = """
                              public class Sample
                              {
                                  public string Description => "Sample description that is way too long to fit on one line";
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public string Description
                                           => "Sample description that is way too long to fit on one line";
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 31, 3, 33),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixProperty_MoveArrowToNewLine_MultiLineTernary()
    {
        const string source = """
                              public class Sample
                              {
                                  private bool flag;

                                  public string Description => flag
                                      ? "On"
                                      : "Off";
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       private bool flag;

                                       public string Description
                                           => flag
                                               ? "On"
                                               : "Off";
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(5, 31, 5, 33),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixAccessor_MoveArrowToNewLine_MultiLineTernary()
    {
        const string source = """
                              public class Sample
                              {
                                  private bool flag;

                                  public int Value
                                  {
                                      get =>
                                          flag
                                              ? 1
                                              : 0;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       private bool flag;

                                       public int Value
                                       {
                                           get
                                               => flag
                                                   ? 1
                                                   : 0;
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(7, 13, 7, 15),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    // ===== FIX ALL =====
    [Fact]
    public Task FixAll_ConvertMultipleMembers()
    {
        const string source = """
                              public class Sample
                              {
                                  private string name = string.Empty;

                                  public string Name
                                  {
                                      get
                                      {
                                          return name;
                                      }
                                  }

                                  public static string GetFirst()
                                  {
                                      return "first";
                                  }

                                  public static string GetSecond()
                                  {
                                      return "second";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       private string name = string.Empty;

                                       public string Name
                                       {
                                           get => name;
                                       }

                                       public static string GetFirst() => "first";

                                       public static string GetSecond() => "second";
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(7, 9, 7, 12),
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(13, 26, 13, 34),
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(18, 26, 18, 35),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixAll_MoveArrowForMultipleMembers()
    {
        const string source = """
                              public class Sample
                              {
                                  public static string GetData() => "Sample Dataaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";

                                  public string Description => "Sample description that is way too long to fit on one line";
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static string GetData()
                                           => "Sample Dataaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";

                                       public string Description
                                           => "Sample description that is way too long to fit on one line";
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 36, 3, 38),
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(5, 31, 5, 33),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    // ===== INDENTATION AND LINE ENDINGS =====
    [Fact]
    public Task FixMethod_MoveArrowToNewLine_TabIndentation()
    {
        const string source = "public class Sample\n{\n\tpublic static string GetData() => \"Sample Dataaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa\";\n}";

        const string fixedSource = "public class Sample\n{\n\tpublic static string GetData()\n\t\t=> \"Sample Dataaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa\";\n}";

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 33, 3, 35),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_ConvertToExpressionBody_TabIndentation()
    {
        const string source = "public class Sample\n{\n\tpublic static string GetData()\n\t{\n\t\t// The value is fixed\n\t\treturn \"Sample Data\";\n\t}\n}";

        const string fixedSource = "public class Sample\n{\n\tpublic static string GetData()\n\t\t// The value is fixed\n\t\t=> \"Sample Data\";\n}";

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 23, 3, 30),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_ConvertToExpressionBody_CrLfLineEndings()
    {
        // Line breaks added by the fix follow the configured end_of_line
        var source = """
                     public class Sample
                     {
                         public static string GetData()
                         {
                             // The value is fixed
                             return "Sample Data";
                         }
                     }
                     """.NormalizeLineEndings().Replace("\n", "\r\n", StringComparison.Ordinal);

        var fixedSource = """
                          public class Sample
                          {
                              public static string GetData()
                                  // The value is fixed
                                  => "Sample Data";
                          }
                          """.NormalizeLineEndings().Replace("\n", "\r\n", StringComparison.Ordinal);

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC210",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 26, 3, 33),
        };

        return VerifyCodeFixWithEditorConfigAsync(source, expected, fixedSource, "end_of_line = crlf", normalizeLineEndings: false);
    }

    private static Task VerifyCodeFixWithEditorConfigAsync(
        string source,
        DiagnosticResult[] expected,
        string fixedSource,
        string editorConfigSettings,
        bool normalizeLineEndings = true)
    {
        var test = new CSharpCodeFixTest<ExpressionBodyAnalyzer, ExpressionBodyCodeFixProvider, DefaultVerifier>
        {
            ReferenceAssemblies = ReferenceAssemblies.Net.Net90,
            TestCode = normalizeLineEndings ? source.NormalizeLineEndings() : source,
            FixedCode = normalizeLineEndings ? fixedSource.NormalizeLineEndings() : fixedSource,
            CompilerDiagnostics = CompilerDiagnostics.None,
        };

        var editorConfig = normalizeLineEndings
            ? "root = true\n\n[*]\nend_of_line = lf\n" + editorConfigSettings + "\n"
            : "root = true\n\n[*]\n" + editorConfigSettings + "\n";

        test.TestState.AnalyzerConfigFiles.Add(("/.editorconfig", editorConfig));
        test.ExpectedDiagnostics.AddRange(expected);
        return test.RunAsync();
    }
}