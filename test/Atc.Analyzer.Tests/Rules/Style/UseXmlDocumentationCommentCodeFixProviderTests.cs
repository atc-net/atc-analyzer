namespace Atc.Analyzer.Tests.Rules.Style;

#pragma warning disable SA1135 // Using directives must be qualified
using CodeFixVerifier = CSharpCodeFixVerifier<UseXmlDocumentationCommentAnalyzer, UseXmlDocumentationCommentCodeFixProvider>;
#pragma warning restore SA1135 // Using directives must be qualified

[SuppressMessage("", "AsyncFixer01:The method does not need to use async/await", Justification = "OK - Test code")]
public sealed class UseXmlDocumentationCommentCodeFixProviderTests
{
    [Fact]
    public async Task Fix_SingleLineComment()
    {
        const string source = """
                              public class Sample
                              {
                                  [|// Calculates the total price including tax.|]
                                  public decimal Calculate(decimal price, decimal taxRate) => price * taxRate;
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       /// <summary>
                                       /// Calculates the total price including tax.
                                       /// </summary>
                                       public decimal Calculate(decimal price, decimal taxRate) => price * taxRate;
                                   }
                                   """;

        await CodeFixVerifier.VerifyCodeFixAsync(source, fixedSource);
    }

    [Fact]
    public async Task Fix_MultiLineBlock()
    {
        const string source = """
                              public class Sample
                              {
                                  [|// Line one.
                                  // Line two.|]
                                  public int GetTotal() => 0;
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       /// <summary>
                                       /// Line one.
                                       /// Line two.
                                       /// </summary>
                                       public int GetTotal() => 0;
                                   }
                                   """;

        await CodeFixVerifier.VerifyCodeFixAsync(source, fixedSource);
    }

    [Fact]
    public async Task Fix_EscapesXmlCharacters()
    {
        const string source = """
                              public class Sample
                              {
                                  [|// Returns a List<int> & more|]
                                  public int GetTotal() => 0;
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       /// <summary>
                                       /// Returns a List&lt;int&gt; &amp; more
                                       /// </summary>
                                       public int GetTotal() => 0;
                                   }
                                   """;

        await CodeFixVerifier.VerifyCodeFixAsync(source, fixedSource);
    }

    [Fact]
    public async Task Fix_EmptyCommentLine()
    {
        const string source = """
                              public class Sample
                              {
                                  [|// First.
                                  //
                                  // Second.|]
                                  public int GetTotal() => 0;
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       /// <summary>
                                       /// First.
                                       ///
                                       /// Second.
                                       /// </summary>
                                       public int GetTotal() => 0;
                                   }
                                   """;

        await CodeFixVerifier.VerifyCodeFixAsync(source, fixedSource);
    }

    [Fact]
    public async Task Fix_StripsOneSpaceOnly()
    {
        const string source = """
                              public class Sample
                              {
                                  [|//Gets the name
                                  //   Indented|]
                                  public string Name { get; set; } = string.Empty;
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       /// <summary>
                                       /// Gets the name
                                       ///   Indented
                                       /// </summary>
                                       public string Name { get; set; } = string.Empty;
                                   }
                                   """;

        await CodeFixVerifier.VerifyCodeFixAsync(source, fixedSource);
    }

    [Fact]
    public async Task Fix_FourSlashLine()
    {
        const string source = """
                              public class Sample
                              {
                                  [|//// Gets the name.|]
                                  public string Name { get; set; } = string.Empty;
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       /// <summary>
                                       /// Gets the name.
                                       /// </summary>
                                       public string Name { get; set; } = string.Empty;
                                   }
                                   """;

        await CodeFixVerifier.VerifyCodeFixAsync(source, fixedSource);
    }

    [Fact]
    public async Task Fix_PlainCommentHoldingDocXml()
    {
        const string source = """
                              public class Sample
                              {
                                  [|// <summary>
                                  // Gets x.
                                  // </summary>|]
                                  public int GetX() => 0;
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       /// <summary>
                                       /// Gets x.
                                       /// </summary>
                                       public int GetX() => 0;
                                   }
                                   """;

        await CodeFixVerifier.VerifyCodeFixAsync(source, fixedSource);
    }

    [Fact]
    public async Task Fix_PlainCommentHoldingPartialTypeContent()
    {
        const string source = """
                              namespace Shop;
                              [|// <content>
                              // Sample - Orders operations.
                              // </content>|]
                              public partial class Sample
                              {
                              }
                              """;

        const string fixedSource = """
                                   namespace Shop;
                                   /// <content>
                                   /// Sample - Orders operations.
                                   /// </content>
                                   public partial class Sample
                                   {
                                   }
                                   """;

        await CodeFixVerifier.VerifyCodeFixAsync(source, fixedSource);
    }

    [Fact]
    public async Task Fix_KeepsWellFormedXml()
    {
        const string source = """
                              public class Sample
                              {
                                  [|// Returns <c>true</c> when the <see cref="Sample"/> has fish &amp; chips.|]
                                  public bool IsReady() => true;
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       /// <summary>
                                       /// Returns <c>true</c> when the <see cref="Sample"/> has fish &amp; chips.
                                       /// </summary>
                                       public bool IsReady() => true;
                                   }
                                   """;

        await CodeFixVerifier.VerifyCodeFixAsync(source, fixedSource);
    }

    [Fact]
    public async Task Fix_WrapsTextAboveBlockLevelTag()
    {
        const string source = """
                              public class Sample
                              {
                                  [|// Gets the sum of a and b.
                                  // <returns>The sum.</returns>|]
                                  public int Sum(int a, int b) => a + b;
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       /// <summary>
                                       /// Gets the sum of a and b.
                                       /// </summary>
                                       /// <returns>The sum.</returns>
                                       public int Sum(int a, int b) => a + b;
                                   }
                                   """;

        await CodeFixVerifier.VerifyCodeFixAsync(source, fixedSource);
    }

    [Fact]
    public async Task Fix_CommentedOutDocumentation()
    {
        const string source = """
                              public class Sample
                              {
                                  [|// /// <summary>
                                  // /// Gets x.
                                  // /// </summary>|]
                                  public int GetX() => 0;

                              [|//    /// <summary>
                              //    /// Gets y.
                              //    /// </summary>|]
                                  public int GetY() => 0;
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       /// <summary>
                                       /// Gets x.
                                       /// </summary>
                                       public int GetX() => 0;

                                       /// <summary>
                                       /// Gets y.
                                       /// </summary>
                                       public int GetY() => 0;
                                   }
                                   """;

        await CodeFixVerifier.VerifyCodeFixAsync(source, fixedSource);
    }

    [Fact]
    public async Task Fix_CommentAboveAttributes()
    {
        const string source = """
                              using System;

                              public class Sample
                              {
                                  [|// Runs.|]
                                  [Obsolete]
                                  public void Run()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System;

                                   public class Sample
                                   {
                                       /// <summary>
                                       /// Runs.
                                       /// </summary>
                                       [Obsolete]
                                       public void Run()
                                       {
                                       }
                                   }
                                   """;

        await CodeFixVerifier.VerifyCodeFixAsync(source, fixedSource);
    }

    [Fact]
    public async Task Fix_NestedTypeIndentation()
    {
        const string source = """
                              public class Outer
                              {
                                  public class Inner
                                  {
                                      [|// Runs.|]
                                      public void Run()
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
                                           /// <summary>
                                           /// Runs.
                                           /// </summary>
                                           public void Run()
                                           {
                                           }
                                       }
                                   }
                                   """;

        await CodeFixVerifier.VerifyCodeFixAsync(source, fixedSource);
    }

    [Fact]
    public async Task Fix_KeepsTriviaAboveBlock()
    {
        const string source = """
                              public class Sample
                              {
                                  // Section

                                  [|// Gets x.|]
                                  public int GetX() => 0;
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       // Section

                                       /// <summary>
                                       /// Gets x.
                                       /// </summary>
                                       public int GetX() => 0;
                                   }
                                   """;

        await CodeFixVerifier.VerifyCodeFixAsync(source, fixedSource);
    }

    [Fact]
    public async Task Fix_CommentLessIndentedThanMember()
    {
        const string source = """
                              public class Sample
                              {
                              [|// Gets x.
                                // More about x.|]
                                  public int GetX() => 0;
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       /// <summary>
                                       /// Gets x.
                                       /// More about x.
                                       /// </summary>
                                       public int GetX() => 0;
                                   }
                                   """;

        await CodeFixVerifier.VerifyCodeFixAsync(source, fixedSource);
    }

    [Fact]
    public async Task Fix_TabIndentedMember()
    {
        var source = """
                     public class Sample
                     {
                         [|// Gets x.|]
                         public int GetX() => 0;
                     }
                     """.Replace("    ", "\t", StringComparison.Ordinal);

        var fixedSource = """
                          public class Sample
                          {
                              /// <summary>
                              /// Gets x.
                              /// </summary>
                              public int GetX() => 0;
                          }
                          """.Replace("    ", "\t", StringComparison.Ordinal);

        await CodeFixVerifier.VerifyCodeFixAsync(source, fixedSource);
    }

    [Fact]
    public async Task Fix_CrlfDocument()
    {
        var source = """
                     public class Sample
                     {
                         [|// Line one.
                         // Line two.|]
                         public int GetX() => 0;
                     }
                     """.ReplaceLineEndings("\r\n");

        var fixedSource = """
                          public class Sample
                          {
                              /// <summary>
                              /// Line one.
                              /// Line two.
                              /// </summary>
                              public int GetX() => 0;
                          }
                          """.ReplaceLineEndings("\r\n");

        await VerifyCodeFixWithoutLineEndingNormalizationAsync(source, fixedSource);
    }

    [Fact]
    public async Task Fix_FixAllInDocument()
    {
        const string source = """
                              public class Sample
                              {
                                  [|// The first.|]
                                  public int First() => 1;

                                  [|// The second.|]
                                  public int Second() => 2;

                                  [|// The third.|]
                                  public int Third() => 3;
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       /// <summary>
                                       /// The first.
                                       /// </summary>
                                       public int First() => 1;

                                       /// <summary>
                                       /// The second.
                                       /// </summary>
                                       public int Second() => 2;

                                       /// <summary>
                                       /// The third.
                                       /// </summary>
                                       public int Third() => 3;
                                   }
                                   """;

        await CodeFixVerifier.VerifyCodeFixAsync(source, fixedSource);
    }

    private static Task VerifyCodeFixWithoutLineEndingNormalizationAsync(
        string source,
        string fixedSource)
    {
        var test = new CSharpCodeFixTest<UseXmlDocumentationCommentAnalyzer, UseXmlDocumentationCommentCodeFixProvider, DefaultVerifier>
        {
            ReferenceAssemblies = ReferenceAssemblies.Net.Net90,
            TestCode = source,
            FixedCode = fixedSource,
            CompilerDiagnostics = CompilerDiagnostics.None,
        };

        return test.RunAsync();
    }
}