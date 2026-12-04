namespace Atc.Analyzer.Tests.Rules.Style;

#pragma warning disable SA1135 // Using directives must be qualified
using AnalyzerVerifier = CSharpAnalyzerVerifier<BlankLineBetweenCodeBlocksAnalyzer>;
#pragma warning restore SA1135 // Using directives must be qualified

[SuppressMessage("", "AsyncFixer01:The method does not need to use async/await", Justification = "OK - Test code")]
[SuppressMessage("Naming", "MA0048:File name must match type name", Justification = "OK - Partial class")]
public sealed partial class BlankLineBetweenCodeBlocksAnalyzerTests
{
    [Fact]
    public async Task ReportsDiagnostic_TwoIfStatementsNoBlankLine()
    {
        const string code = """
                            public class Sample
                            {
                                public void Method()
                                {
                                    if (true)
                                    {
                                    }
                                    [|if (true)
                                    {
                                    }|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_TwoIfStatementsTwoBlankLines()
    {
        const string code = """
                            public class Sample
                            {
                                public void Method()
                                {
                                    if (true)
                                    {
                                    }


                                    [|if (true)
                                    {
                                    }|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_TwoIfStatementsThreeBlankLines()
    {
        const string code = """
                            public class Sample
                            {
                                public void Method()
                                {
                                    if (true)
                                    {
                                    }



                                    [|if (true)
                                    {
                                    }|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_ForAndWhileNoBlankLine()
    {
        const string code = """
                            public class Sample
                            {
                                public void Method()
                                {
                                    for (int i = 0; i < 10; i++)
                                    {
                                    }
                                    [|while (true)
                                    {
                                        break;
                                    }|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_ForeachAndIfNoBlankLine()
    {
        const string code = """
                            public class Sample
                            {
                                public void Method(int[] items)
                                {
                                    foreach (var item in items)
                                    {
                                    }
                                    [|if (true)
                                    {
                                    }|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_SwitchAndUsingNoBlankLine()
    {
        const string code = """
                            using System.IO;

                            public class Sample
                            {
                                public void Method(int x)
                                {
                                    switch (x)
                                    {
                                        default:
                                            break;
                                    }
                                    [|using (var stream = new MemoryStream())
                                    {
                                    }|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_NestedBlocksNoBlankLine()
    {
        const string code = """
                            public class Sample
                            {
                                public void Method()
                                {
                                    if (true)
                                    {
                                        if (true)
                                        {
                                        }
                                        [|if (true)
                                        {
                                        }|]
                                    }
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MultipleViolationsInSameMethod()
    {
        const string code = """
                            public class Sample
                            {
                                public void Method()
                                {
                                    if (true)
                                    {
                                    }
                                    [|if (true)
                                    {
                                    }|]
                                    [|for (int i = 0; i < 10; i++)
                                    {
                                    }|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_TryStatementsNoBlankLine()
    {
        const string code = """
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
                                    [|try
                                    {
                                    }
                                    catch
                                    {
                                    }|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_LockStatementsNoBlankLine()
    {
        const string code = """
                            public class Sample
                            {
                                private readonly object lockObj = new object();

                                public void Method()
                                {
                                    lock (lockObj)
                                    {
                                    }
                                    [|lock (lockObj)
                                    {
                                    }|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_DoWhileStatementsNoBlankLine()
    {
        const string code = """
                            public class Sample
                            {
                                public void Method()
                                {
                                    do
                                    {
                                    }
                                    while (false);
                                    [|do
                                    {
                                    }
                                    while (false);|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_AwaitForeachAndAwaitUsingNoBlankLine()
    {
        const string code = """
                            using System;
                            using System.Collections.Generic;
                            using System.Threading.Tasks;

                            public class Sample
                            {
                                public async Task Method(IAsyncEnumerable<int> items, IAsyncDisposable resource)
                                {
                                    await foreach (var item in items)
                                    {
                                    }
                                    [|await using (resource)
                                    {
                                    }|]
                                    [|await foreach (var item in items)
                                    {
                                    }|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_DeconstructionForeachNoBlankLine()
    {
        const string code = """
                            using System.Collections.Generic;

                            public class Sample
                            {
                                public void Method(Dictionary<string, int> items)
                                {
                                    foreach (var (key, value) in items)
                                    {
                                    }
                                    [|if (true)
                                    {
                                    }|]
                                    [|foreach (var (key, value) in items)
                                    {
                                    }|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_BlocksInLambdaAndLocalFunctionNoBlankLine()
    {
        const string code = """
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
                                        [|while (false)
                                        {
                                        }|]
                                    };

                                    void Local()
                                    {
                                        for (var i = 0; i < 3; i++)
                                        {
                                        }
                                        [|lock (this)
                                        {
                                        }|]
                                    }
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_ElseIfChainFollowedByBlockNoBlankLine()
    {
        const string code = """
                            public class Sample
                            {
                                public void Method(int x)
                                {
                                    if (x > 0)
                                    {
                                    }
                                    else if (x < 0)
                                    {
                                    }
                                    [|if (x == 0)
                                    {
                                    }|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_CommentDirectlyAfterBlock()
    {
        const string code = """
                            public class Sample
                            {
                                public void Method()
                                {
                                    if (true)
                                    {
                                    }
                                    // This comment belongs to the next block
                                    [|if (true)
                                    {
                                    }|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_PragmaDirectiveDirectlyAfterBlock()
    {
        const string code = """
                            public class Sample
                            {
                                public void Method()
                                {
                                    if (true)
                                    {
                                    }
                            #pragma warning disable CS0162
                                    [|if (true)
                                    {
                                    }|]
                            #pragma warning restore CS0162
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_PragmaDirectiveAfterTwoBlankLines()
    {
        const string code = """
                            public class Sample
                            {
                                public void Method()
                                {
                                    if (true)
                                    {
                                    }


                            #pragma warning disable CS0162
                                    [|if (true)
                                    {
                                    }|]
                            #pragma warning restore CS0162
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_TwoBlankLinesBeforeComment()
    {
        const string code = """
                            public class Sample
                            {
                                public void Method()
                                {
                                    if (true)
                                    {
                                    }


                                    // Comment
                                    [|if (true)
                                    {
                                    }|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_TwoBlankLinesContainingWhitespace()
    {
        var code = """
                   public class Sample
                   {
                       public void Method()
                       {
                           if (true)
                           {
                           }
                   {WS}
                   {WS}
                           [|if (true)
                           {
                           }|]
                       }
                   }
                   """.Replace("{WS}", "        ", StringComparison.Ordinal);

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MessageText()
    {
        const string code = """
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


                                    if (true)
                                    {
                                    }
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(
            code,
            new DiagnosticResult("ATC230", DiagnosticSeverity.Warning)
                .WithSpan(8, 9, 10, 10)
                .WithMessage("Add a blank line between consecutive code blocks for readability"),
            new DiagnosticResult("ATC230", DiagnosticSeverity.Warning)
                .WithSpan(13, 9, 15, 10)
                .WithMessage("Remove extra blank lines between code blocks (should have exactly one)"));
    }

    [Fact]
    public async Task ReportsDiagnostic_SwitchSectionBlocksNoBlankLine()
    {
        const string code = """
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
                                            [|while (value > 5)
                                            {
                                                value--;
                                            }|]

                                            break;
                                    }

                                    return value;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_IfWithBracedElseCountsAsCodeBlock()
    {
        const string code = """
                            public class Sample
                            {
                                public int Method(int value)
                                {
                                    if (value > 10) return 10;
                                    else
                                    {
                                        value++;
                                    }
                                    [|if (value < 0)
                                    {
                                        value = 0;
                                    }|]

                                    return value;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_StackedUsingWithBracesCountsAsCodeBlock()
    {
        const string code = """
                            using System.IO;

                            public class Sample
                            {
                                public void Method(bool flag)
                                {
                                    using (var first = new MemoryStream())
                                    using (var second = new MemoryStream())
                                    {
                                        flag = !flag;
                                    }
                                    [|if (flag)
                                    {
                                        flag = false;
                                    }|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_ClosingEndRegionDirectlyBetweenBlocks()
    {
        const string code = """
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
                                    [|if (b)
                                    {
                                        b = false;
                                    }|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }
}