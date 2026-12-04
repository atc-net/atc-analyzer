namespace Atc.Analyzer.Tests.Rules.Style;

#pragma warning disable SA1135 // Using directives must be qualified
using CodeFixVerifier = CSharpCodeFixVerifier<ParameterInlineAnalyzer, ParameterInlineCodeFixProvider>;
#pragma warning restore SA1135 // Using directives must be qualified

[SuppressMessage("", "AsyncFixer01:The method does not need to use async/await", Justification = "OK - Test code")]
public sealed class ParameterInlineCodeFixProviderTests
{
    // ===== INLINE FIXES (move parameter to same line) =====
    [Fact]
    public Task FixMethod_MoveParameterInline_ShortMethod()
    {
        const string source = """
                              public class Sample
                              {
                                  public void ShortMethod(
                                      int parameter1)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void ShortMethod(int parameter1)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 28, 4, 24),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_MoveParameterInline_WithModifiers()
    {
        const string source = """
                              public class Sample
                              {
                                  public static void MyMethod(
                                      int parameter1)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static void MyMethod(int parameter1)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 32, 4, 24),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_MoveParameterInline_AsyncMethod()
    {
        const string source = """
                              using System.Threading.Tasks;

                              public class Sample
                              {
                                  public async Task MyMethodAsync(
                                      int parameter1)
                                  {
                                      await Task.CompletedTask;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.Threading.Tasks;

                                   public class Sample
                                   {
                                       public async Task MyMethodAsync(int parameter1)
                                       {
                                           await Task.CompletedTask;
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(5, 36, 6, 24),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixConstructor_MoveParameterInline()
    {
        const string source = """
                              public class MyClass
                              {
                                  public MyClass(
                                      string name)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class MyClass
                                   {
                                       public MyClass(string name)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 19, 4, 21),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixLocalFunction_MoveParameterInline()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Process()
                                  {
                                      int Calculate(
                                          int x)
                                      {
                                          return x * 2;
                                      }

                                      var result = Calculate(5);
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Process()
                                       {
                                           int Calculate(int x)
                                           {
                                               return x * 2;
                                           }

                                           var result = Calculate(5);
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(5, 22, 6, 19),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixDelegate_MoveParameterInline()
    {
        const string source = """
                              using System;

                              public delegate void Handler(
                                  object sender);
                              """;

        const string fixedSource = """
                                   using System;

                                   public delegate void Handler(object sender);
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 29, 4, 19),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_MoveParameterInline_WithDefaultValue()
    {
        const string source = """
                              public class Sample
                              {
                                  public void MyMethod(
                                      int count = 10)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void MyMethod(int count = 10)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 25, 4, 24),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_MoveParameterInline_RefParameter()
    {
        const string source = """
                              public class Sample
                              {
                                  public void MyMethod(
                                      ref int value)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void MyMethod(ref int value)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 25, 4, 23),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    // ===== SEPARATE LINE FIXES (move parameter to new line) =====
    [Fact]
    public Task FixMethod_MoveParameterToNewLine_LongDeclaration()
    {
        const string source = """
                              public class Sample
                              {
                                  public void MyLooooooooooooooooooooooooooooooooooooooooooonMethod(int parameter1)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void MyLooooooooooooooooooooooooooooooooooooooooooonMethod(
                                           int parameter1)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 70, 3, 86),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_MoveParameterToNewLine_LongWithModifiers()
    {
        const string source = """
                              public class Sample
                              {
                                  public static async System.Threading.Tasks.Task MyLoooooooooooonMethod(int x)
                                  {
                                      await System.Threading.Tasks.Task.CompletedTask;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public static async System.Threading.Tasks.Task MyLoooooooooooonMethod(
                                           int x)
                                       {
                                           await System.Threading.Tasks.Task.CompletedTask;
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 75, 3, 82),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixConstructor_MoveParameterToNewLine_LongDeclaration()
    {
        const string source = """
                              public class MyVeryLongClassNameThatExceedsTheMaximumAllowedLineLength
                              {
                                  public MyVeryLongClassNameThatExceedsTheMaximumAllowedLineLength(string name)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class MyVeryLongClassNameThatExceedsTheMaximumAllowedLineLength
                                   {
                                       public MyVeryLongClassNameThatExceedsTheMaximumAllowedLineLength(
                                           string name)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 69, 3, 82),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixDelegate_MoveParameterToNewLine_LongDeclaration()
    {
        const string source = """
                              using System;

                              public delegate void MyVeryLongDelegateNameThatExceedsTheMaximumAllowedLength(int x);
                              """;

        const string fixedSource = """
                                   using System;

                                   public delegate void MyVeryLongDelegateNameThatExceedsTheMaximumAllowedLength(
                                       int x);
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 78, 3, 85),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixInterfaceMethod_MoveParameterToNewLine_DeclarationEndsWithSemicolonOverLimit()
    {
        // Up to ")" the line is exactly 80 characters; the trailing ";" makes it 81.
        // The fixed code must not report the opposite diagnostic.
        const string source = """
                              public interface IExample
                              {
                                  Task<XBusVersion?> GetVersion(CancellationToken cancellationToken = default);
                              }
                              """;

        const string fixedSource = """
                                   public interface IExample
                                   {
                                       Task<XBusVersion?> GetVersion(
                                           CancellationToken cancellationToken = default);
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 34, 3, 81),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    // ===== COMMENTS AND TRIVIA =====
    [Fact]
    public Task FixMethod_MoveParameterInline_KeepsBlockCommentBeforeParameter()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Process(
                                      /* the id */ int id)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Process(/* the id */ int id)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 24, 4, 29),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_MoveParameterInline_KeepsCommentAfterCloseParen()
    {
        const string source = """
                              public class Sample
                              {
                                  public void Process(
                                      int id) // the identifier
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Process(int id) // the identifier
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 24, 4, 16),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_MoveParameterInline_ParameterWithAttributeOnOwnLine()
    {
        // The line break between the attribute and the type collapses to a single space
        const string source = """
                              using System.Diagnostics.CodeAnalysis;

                              public class Sample
                              {
                                  public void Process(
                                      [NotNull]
                                      object? value)
                                  {
                                      value = new object();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.Diagnostics.CodeAnalysis;

                                   public class Sample
                                   {
                                       public void Process([NotNull] object? value)
                                       {
                                           value = new object();
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(5, 24, 7, 23),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_MoveParameterToNewLine_KeepsBlockCommentBeforeParameter()
    {
        // The comment stays in front of the parameter and still counts, so the fixed code is not reported again
        const string source = """
                              public class Sample
                              {
                                  public void MyLooooooooooooooooooooooooooooooooooooonMethod(/* x */ int parameter1)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void MyLooooooooooooooooooooooooooooooooooooonMethod(
                                           /* x */ int parameter1)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 64, 3, 88),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    // ===== INDENTATION =====
    [Fact]
    public Task FixMethod_MoveParameterToNewLine_TabIndentation()
    {
        // Built with escapes so the tabs are explicit
        const string source =
            "public class Sample\n" +
            "{\n" +
            "\tpublic void MyLooooooooooooooooooooooooooooooooooooooooooooooonMethod(int parameter1)\n" +
            "\t{\n" +
            "\t}\n" +
            "}";

        const string fixedSource =
            "public class Sample\n" +
            "{\n" +
            "\tpublic void MyLooooooooooooooooooooooooooooooooooooooooooooooonMethod(\n" +
            "\t\tint parameter1)\n" +
            "\t{\n" +
            "\t}\n" +
            "}";

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 71, 3, 87),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixDelegate_MoveParameterToNewLine_WhitespaceOnlyLineAboveDeclaration()
    {
        // The blank line above the delegate contains spaces; the indentation must come from the delegate's own line.
        // Built with concatenation so editors cannot strip the whitespace-only line.
        const string source =
            "namespace MyCompany.Events;\n" +
            "    \n" +
            "public delegate void MyVeryLongDelegateNameThatExceedsTheMaximumAllowedLength(int x);";

        const string fixedSource =
            "namespace MyCompany.Events;\n" +
            "    \n" +
            "public delegate void MyVeryLongDelegateNameThatExceedsTheMaximumAllowedLength(\n" +
            "    int x);";

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 78, 3, 85),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixMethod_MoveParameterToNewLine_BlockCommentBeforeDeclarationOnSameLine()
    {
        // The parameter is indented one level deeper than the line, not relative to the comment
        const string source = """
                              public class Sample
                              {
                                  /* legacy */ public void MyLoooooooooooooooooooooooooooooooooooooonMethod(int value)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       /* legacy */ public void MyLoooooooooooooooooooooooooooooooooooooonMethod(
                                           int value)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 78, 3, 89),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    // ===== OTHER DECLARATIONS =====
    [Fact]
    public Task FixMethod_MoveParameterToNewLine_ConstraintStaysAfterCloseParen()
    {
        const string source = """
                              public class Sample
                              {
                                  public void MyLooooooooooooooooooooonMethod<T>(T value) where T : class, new()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void MyLooooooooooooooooooooonMethod<T>(
                                           T value) where T : class, new()
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 51, 3, 60),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixTopLevelLocalFunction_MoveParameterToNewLine()
    {
        const string source = """
                              int MyLoooooooooooooooooooooooooooooooooooooooooooooooooooooooooonFunction(int parameter1) => parameter1;

                              System.Console.WriteLine(MyLoooooooooooooooooooooooooooooooooooooooooooooooooooooooooonFunction(1));
                              """;

        const string fixedSource = """
                                   int MyLoooooooooooooooooooooooooooooooooooooooooooooooooooooooooonFunction(
                                       int parameter1) => parameter1;

                                   System.Console.WriteLine(MyLoooooooooooooooooooooooooooooooooooooooooooooooooooooooooonFunction(1));
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(1, 75, 1, 91),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixAll_MixedDirections_MethodWithLocalFunction()
    {
        // Both directions share one equivalence key, and the local function is fixed inside the fixed method
        const string source = """
                              public class Sample
                              {
                                  public void Process(
                                      int id)
                                  {
                                      int Double(
                                          int value) => value * 2;
                                  }

                                  public void MyLooooooooooooooooooooooooooooooooooooooonMethod(int parameter1)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       public void Process(int id)
                                       {
                                           int Double(int value) => value * 2;
                                       }

                                       public void MyLooooooooooooooooooooooooooooooooooooooonMethod(
                                           int parameter1)
                                       {
                                       }
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 24, 4, 16),
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(6, 19, 7, 23),
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(10, 66, 10, 82),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    // ===== OPERATORS =====
    [Fact]
    public Task FixOperator_MoveParameterInline()
    {
        const string source = """
                              public readonly struct Money
                              {
                                  public static Money operator -(
                                      Money value) => value;
                              }
                              """;

        const string fixedSource = """
                                   public readonly struct Money
                                   {
                                       public static Money operator -(Money value) => value;
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 35, 4, 21),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixConversionOperator_MoveParameterInline()
    {
        const string source = """
                              public readonly struct Money
                              {
                                  public static implicit operator decimal(
                                      Money value) => 0m;

                                  public static explicit operator Money(
                                      decimal amount) => default;
                              }
                              """;

        const string fixedSource = """
                                   public readonly struct Money
                                   {
                                       public static implicit operator decimal(Money value) => 0m;

                                       public static explicit operator Money(decimal amount) => default;
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 44, 4, 21),
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(6, 42, 7, 24),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixOperator_MoveParameterToNewLine_LongDeclaration()
    {
        const string source = """
                              public readonly struct MonetaryAmountWithCurrency
                              {
                                  public static MonetaryAmountWithCurrency operator -(MonetaryAmountWithCurrency value) => value;
                              }
                              """;

        const string fixedSource = """
                                   public readonly struct MonetaryAmountWithCurrency
                                   {
                                       public static MonetaryAmountWithCurrency operator -(
                                           MonetaryAmountWithCurrency value) => value;
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 56, 3, 90),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }

    [Fact]
    public Task FixConversionOperator_MoveParameterToNewLine_LongDeclaration()
    {
        const string source = """
                              public readonly struct MonetaryAmountWithCurrency
                              {
                                  public static implicit operator decimal(MonetaryAmountWithCurrency monetaryAmountWithCurrency) => 0m;

                                  public static explicit operator MonetaryAmountWithCurrency(decimal amountInDefaultCurrency) => default;
                              }
                              """;

        const string fixedSource = """
                                   public readonly struct MonetaryAmountWithCurrency
                                   {
                                       public static implicit operator decimal(
                                           MonetaryAmountWithCurrency monetaryAmountWithCurrency) => 0m;

                                       public static explicit operator MonetaryAmountWithCurrency(
                                           decimal amountInDefaultCurrency) => default;
                                   }
                                   """;

        var expected = new[]
        {
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(3, 44, 3, 99),
            new DiagnosticResult(
                "ATC201",
                DiagnosticSeverity.Warning)
                .WithSpan(5, 63, 5, 96),
        };

        return CodeFixVerifier.VerifyCodeFixAsync(source, expected, fixedSource);
    }
}