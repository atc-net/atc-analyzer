namespace Atc.Analyzer.Tests.Rules.Style;

#pragma warning disable SA1135 // Using directives must be qualified
using AnalyzerVerifier = CSharpAnalyzerVerifier<BlankLineAroundCodeBlockAnalyzer>;
#pragma warning restore SA1135 // Using directives must be qualified

[SuppressMessage("", "AsyncFixer01:The method does not need to use async/await", Justification = "OK - Test code")]
[SuppressMessage("Naming", "MA0048:File name must match type name", Justification = "OK - Partial class")]
public sealed partial class BlankLineAroundCodeBlockAnalyzerTests
{
    [Fact]
    public async Task NoDiagnostic_TryCatchWithBlankLines()
    {
        const string code = """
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

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_IfWithBlankLines()
    {
        const string code = """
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

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_BlockFirstAndLastInMethod()
    {
        const string code = """
                            public class Sample
                            {
                                public void Method(bool flag)
                                {
                                    if (flag)
                                    {
                                        flag = false;
                                    }
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_ConsecutiveStatements()
    {
        const string code = """
                            public class Sample
                            {
                                public int Method()
                                {
                                    var a = 1;
                                    var b = 2;
                                    return a + b;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_ConsecutiveBlocksAreHandledByAtc230()
    {
        const string code = """
                            public class Sample
                            {
                                public void Method(bool flag)
                                {
                                    if (flag)
                                    {
                                    }
                                    if (!flag)
                                    {
                                    }
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_MultipleBlankLines()
    {
        const string code = """
                            public class Sample
                            {
                                public int Method(int value)
                                {
                                    value++;


                                    if (value > 0)
                                    {
                                        value--;
                                    }


                                    return value;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_CommentAfterBlankLine()
    {
        const string code = """
                            public class Sample
                            {
                                public int Method(int value)
                                {
                                    value++;

                                    // Explain the if
                                    if (value > 0)
                                    {
                                        value--;
                                    }

                                    // Explain the return
                                    return value;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_StatementsOnSameLine()
    {
        const string code = """
                            public class Sample
                            {
                                public int Method(int value)
                                {
                                    value++; if (value > 0) { value--; } return value;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_SwitchSectionWithBlankLines()
    {
        const string code = """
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

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_AutoGeneratedFile()
    {
        const string code = """
                            // <auto-generated />
                            public class Sample
                            {
                                public int Method(int value)
                                {
                                    value++;
                                    if (value > 0)
                                    {
                                        value--;
                                    }
                                    return value;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_CommentBeforeTryAfterBlankLine()
    {
        const string code = """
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

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_MultipleCommentLinesBeforeIfAfterBlankLine()
    {
        const string code = """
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

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_BlockCommentBeforeWhileAfterBlankLine()
    {
        const string code = """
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

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_UsingDeclarationsAreStatements()
    {
        const string code = """
                            using System.IO;

                            public class Sample
                            {
                                public long Method()
                                {
                                    using var first = new MemoryStream();
                                    using var second = new MemoryStream();
                                    var length = first.Length + second.Length;

                                    if (length > 0)
                                    {
                                        length--;
                                    }

                                    return length;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_AwaitForeachAndAwaitUsingWithBlankLines()
    {
        const string code = """
                            using System;
                            using System.Collections.Generic;
                            using System.Threading.Tasks;

                            public class Sample
                            {
                                public async Task<int> Method(IAsyncEnumerable<int> items, IAsyncDisposable resource)
                                {
                                    var count = 0;

                                    await foreach (var item in items)
                                    {
                                        count++;
                                    }

                                    await using (resource)
                                    {
                                        count++;
                                    }

                                    return count;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_DeconstructionForeachNextToBlockIsHandledByAtc230()
    {
        const string code = """
                            using System.Collections.Generic;

                            public class Sample
                            {
                                public void Method(Dictionary<string, int> items)
                                {
                                    if (items.Count == 0)
                                    {
                                        return;
                                    }
                                    foreach (var (key, value) in items)
                                    {
                                    }
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_BlocksInLambdaAndLocalFunctionWithBlankLines()
    {
        const string code = """
                            using System;

                            public class Sample
                            {
                                public void Method()
                                {
                                    Func<int, int> func = value =>
                                    {
                                        value++;

                                        if (value > 10)
                                        {
                                            value--;
                                        }

                                        return value;
                                    };

                                    int Local(int value)
                                    {
                                        value++;

                                        while (value > 10)
                                        {
                                            value--;
                                        }

                                        return value;
                                    }
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_ElseIfChainWithBlankLines()
    {
        const string code = """
                            public class Sample
                            {
                                public int Method(int value)
                                {
                                    value++;

                                    if (value > 10)
                                    {
                                        value--;
                                    }
                                    else if (value < 0)
                                    {
                                        value++;
                                    }
                                    else
                                    {
                                        value = 0;
                                    }

                                    return value;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_TrailingCommentOnClosingBraceFollowedByBlankLine()
    {
        const string code = """
                            public class Sample
                            {
                                public int Method(int value)
                                {
                                    value++;

                                    if (value > 10)
                                    {
                                        value--;
                                    } // end if

                                    return value;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_BlankLineContainingWhitespace()
    {
        var code = """
                   public class Sample
                   {
                       public int Method(int value)
                       {
                           value++;
                   {WS}
                           if (value > 10)
                           {
                               value--;
                           }
                   {WS}
                           return value;
                       }
                   }
                   """.Replace("{WS}", "        ", StringComparison.Ordinal);

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_PragmaDirectiveAfterBlankLine()
    {
        const string code = """
                            public class Sample
                            {
                                public int Method(int value)
                                {
                                    value++;

                            #pragma warning disable CS0162
                                    if (value > 10)
                                    {
                                        value--;
                                    }

                            #pragma warning restore CS0162
                                    return value;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_GeneratedCodeAttribute()
    {
        const string code = """
                            using System.CodeDom.Compiler;

                            [GeneratedCode("Tool", "1.0")]
                            public class Sample
                            {
                                public int Method(int value)
                                {
                                    value++;
                                    if (value > 10)
                                    {
                                        value--;
                                    }
                                    return value;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_SwitchSectionWithBlockBody()
    {
        const string code = """
                            public class Sample
                            {
                                public int Method(int value)
                                {
                                    switch (value)
                                    {
                                        case 1:
                                        {
                                            value++;

                                            if (value > 10)
                                            {
                                                value--;
                                            }

                                            break;
                                        }

                                        default:
                                            break;
                                    }

                                    return value;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_GuardClauseWithoutBraces()
    {
        const string code = """
                            public class Sample
                            {
                                public int Method(string text)
                                {
                                    var length = text.Length;
                                    if (length == 0) return 0;
                                    return length * 2;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_LoopWithoutBracesBetweenStatements()
    {
        const string code = """
                            public class Sample
                            {
                                public int Method(int[] values)
                                {
                                    var sum = 0;
                                    foreach (var value in values) sum += value;
                                    return sum;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_BlankLineBeforeClosingEndIf()
    {
        const string code = """
                            public class Sample
                            {
                                public void Method(bool flag)
                                {
                                    flag = !flag;
                            #if !NEVER_DEFINED
                                    System.Console.WriteLine(flag);

                            #endif
                                    if (flag)
                                    {
                                        flag = false;
                                    }
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_BlankLineAfterClosingEndIf()
    {
        const string code = """
                            public class Sample
                            {
                                public void Method(bool flag)
                                {
                                    flag = !flag;
                            #if !NEVER_DEFINED
                                    System.Console.WriteLine(flag);
                            #endif

                                    if (flag)
                                    {
                                        flag = false;
                                    }
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task NoDiagnostic_VariableSetDirectlyAboveAndUsedInHeader()
    {
        // A variable set on the line just above and used in the block's header belongs with the block
        const string code = """
                            using System.Collections.Generic;
                            using System.IO;

                            public class Sample
                            {
                                private int counter;

                                public int Method(string? text, IEnumerable<int> values, object gate)
                                {
                                    var trimmed = text?.Trim();
                                    if (trimmed is null)
                                    {
                                        return 0;
                                    }

                                    int total = 0, count = 0;
                                    var items = values;
                                    foreach (var value in items)
                                    {
                                        total += value;
                                    }

                                    total = total * 2;
                                    while (total > 100)
                                    {
                                        total /= 2;
                                    }

                                    this.counter = total;
                                    for (var i = 0; i < counter; i++)
                                    {
                                        count++;
                                    }

                                    var (first, second) = (total, count);
                                    switch (first + second)
                                    {
                                        case 0:
                                            return 0;
                                    }

                                    var stream = new MemoryStream();
                                    using (stream)
                                    {
                                        stream.SetLength(0);
                                    }

                                    var lockObject = gate;
                                    lock (lockObject)
                                    {
                                        count++;
                                    }

                                    return count;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }
}