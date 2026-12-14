namespace Atc.Analyzer.Tests.Rules.Style;

#pragma warning disable SA1135 // Using directives must be qualified
using CodeFixVerifier = CSharpCodeFixVerifier<DocumentationCommentWithoutTagsAnalyzer, DocumentationCommentWithoutTagsCodeFixProvider>;
#pragma warning restore SA1135 // Using directives must be qualified

[SuppressMessage("", "AsyncFixer01:The method does not need to use async/await", Justification = "OK - Test code")]
public sealed class DocumentationCommentWithoutTagsCodeFixProviderTests
{
    private const string SingleLineSource = """
                                            public class Sample
                                            {
                                                [|/// Gets the name|]
                                                public string Name { get; set; } = string.Empty;
                                            }
                                            """;

    private const string SingleLineFixedSource = """
                                                 public class Sample
                                                 {
                                                     /// <summary>
                                                     /// Gets the name
                                                     /// </summary>
                                                     public string Name { get; set; } = string.Empty;
                                                 }
                                                 """;

    [Fact]
    public async Task Fix_SingleLine()
        => await CodeFixVerifier.VerifyCodeFixAsync(SingleLineSource, SingleLineFixedSource);

    [Fact]
    public async Task Fix_NoneMode()
        => await CodeFixVerifier.VerifyCodeFixAsync(SingleLineSource, SingleLineFixedSource, DocumentationMode.None);

    [Fact]
    public async Task Fix_MultiLine()
    {
        const string source = """
                              public class Sample
                              {
                                  [|/// Line one.
                                  ///   Line two.|]
                                  public int GetTotal() => 0;
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       /// <summary>
                                       /// Line one.
                                       ///   Line two.
                                       /// </summary>
                                       public int GetTotal() => 0;
                                   }
                                   """;

        await CodeFixVerifier.VerifyCodeFixAsync(source, fixedSource);
    }

    [Fact]
    public async Task Fix_KeepsInlineTags()
    {
        const string source = """
                              public class Sample
                              {
                                  [|/// Gets the <see cref="Sample"/>.|]
                                  public Sample GetSample() => this;
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       /// <summary>
                                       /// Gets the <see cref="Sample"/>.
                                       /// </summary>
                                       public Sample GetSample() => this;
                                   }
                                   """;

        await CodeFixVerifier.VerifyCodeFixAsync(source, fixedSource);
    }

    [Fact]
    public async Task Fix_NotOfferedForGenericTypeText()
    {
        const string source = """
                              public class Sample
                              {
                                  [|/// Returns a List<int> of ids|]
                                  public int[] GetIds() => [];
                              }
                              """;

        await CodeFixVerifier.VerifyCodeFixAsync(source, source);
    }

    [Fact]
    public async Task Fix_NotOfferedForBareAmpersand()
    {
        const string source = """
                              public class Sample
                              {
                                  [|/// Fish & chips|]
                                  public int GetTotal() => 0;
                              }
                              """;

        await CodeFixVerifier.VerifyCodeFixAsync(source, source);
    }

    [Fact]
    public async Task Fix_NestedTypeIndentation()
    {
        const string source = """
                              public class Outer
                              {
                                  public class Inner
                                  {
                                      [|/// Runs the job|]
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
                                           /// Runs the job
                                           /// </summary>
                                           public void Run()
                                           {
                                           }
                                       }
                                   }
                                   """;

        await CodeFixVerifier.VerifyCodeFixAsync(source, fixedSource);
    }

    [Theory]
    [InlineData(DocumentationMode.Diagnose)]
    [InlineData(DocumentationMode.None)]
    public async Task Fix_MergesBlocksSeparatedByBlankLine(DocumentationMode mode)
    {
        const string source = """
                              public class Sample
                              {
                                  [|/// Gets the first part.

                                  /// Gets the second part.|]
                                  public string Name { get; set; } = string.Empty;
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       /// <summary>
                                       /// Gets the first part.
                                       /// Gets the second part.
                                       /// </summary>
                                       public string Name { get; set; } = string.Empty;
                                   }
                                   """;

        await CodeFixVerifier.VerifyCodeFixAsync(source, fixedSource, mode);
    }

    [Fact]
    public async Task Fix_WrapsOnlyAttachedBlock()
    {
        const string source = """
                              public class Sample
                              {
                                  /// <summary>Old.</summary>
                                  // public int Old;
                                  [|/// Gets the name|]
                                  public string Name { get; set; } = string.Empty;
                              }
                              """;

        const string fixedSource = """
                                   public class Sample
                                   {
                                       /// <summary>Old.</summary>
                                       // public int Old;
                                       /// <summary>
                                       /// Gets the name
                                       /// </summary>
                                       public string Name { get; set; } = string.Empty;
                                   }
                                   """;

        await CodeFixVerifier.VerifyCodeFixAsync(source, fixedSource);
    }

    [Fact]
    public async Task Fix_FixAllInDocument()
    {
        const string source = """
                              public class Sample
                              {
                                  [|/// The first.|]
                                  public int First() => 1;

                                  [|/// The second.|]
                                  public int Second() => 2;

                                  [|/// The third.|]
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
}