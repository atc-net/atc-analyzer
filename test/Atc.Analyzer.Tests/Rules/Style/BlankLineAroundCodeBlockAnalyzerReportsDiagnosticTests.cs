namespace Atc.Analyzer.Tests.Rules.Style;

#pragma warning disable SA1135 // Using directives must be qualified
using AnalyzerVerifier = CSharpAnalyzerVerifier<BlankLineAroundCodeBlockAnalyzer>;
#pragma warning restore SA1135 // Using directives must be qualified

[SuppressMessage("", "AsyncFixer01:The method does not need to use async/await", Justification = "OK - Test code")]
[SuppressMessage("Naming", "MA0048:File name must match type name", Justification = "OK - Partial class")]
public sealed partial class BlankLineAroundCodeBlockAnalyzerTests
{
    [Fact]
    public async Task ReportsDiagnostic_StatementBeforeTryAndAfterCatch()
    {
        const string code = """
                            using System.Threading.Tasks;

                            public class Sample
                            {
                                public bool IsBusy { get; set; }

                                public async Task MyMethod1()
                                {
                                    IsBusy = true;
                                    [|try
                                    {
                                        await Task.Delay(100);
                                    }
                                    catch
                                    {
                                    }|]
                                    [|IsBusy = false;|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_StatementBeforeAndAfterIf()
    {
        const string code = """
                            using System.Threading.Tasks;

                            public class Sample
                            {
                                public bool IsBusy { get; set; }

                                public async Task MyMethod2()
                                {
                                    IsBusy = true;
                                    [|if (true)
                                    {
                                        await Task.Delay(100);
                                    }|]
                                    [|IsBusy = false;|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_StatementBeforeWhile()
    {
        const string code = """
                            public class Sample
                            {
                                public void Method()
                                {
                                    var i = 0;
                                    var total = 0;
                                    [|while (i < 3)
                                    {
                                        total += i;
                                        i++;
                                    }|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_ReturnAfterForEach()
    {
        const string code = """
                            public class Sample
                            {
                                public int Method(int[] values)
                                {
                                    var sum = 0;

                                    foreach (var value in values)
                                    {
                                        sum += value;
                                    }
                                    [|return sum;|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_StatementAfterIfElse()
    {
        const string code = """
                            public class Sample
                            {
                                public int Method(int value)
                                {
                                    if (value > 0)
                                    {
                                        value--;
                                    }
                                    else
                                    {
                                        value++;
                                    }
                                    [|return value;|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_StatementBeforeUsingLockAndSwitch()
    {
        const string code = """
                            using System.IO;

                            public class Sample
                            {
                                private readonly object gate = new();

                                public void Method(int value)
                                {
                                    var a = 1;
                                    [|using (var stream = new MemoryStream())
                                    {
                                        a++;
                                    }|]

                                    var b = 2;
                                    [|lock (gate)
                                    {
                                        b++;
                                    }|]

                                    var c = 3;
                                    [|switch (value)
                                    {
                                        default:
                                            break;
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
                                public int Method(int value)
                                {
                                    if (value > 0)
                                    {
                                        value--;
                                    }
                                    // Comment belongs to the next statement
                                    [|return value;|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_InsideSwitchSection()
    {
        const string code = """
                            public class Sample
                            {
                                public int Method(int value)
                                {
                                    switch (value)
                                    {
                                        case 1:
                                            System.Console.WriteLine(value);
                                            [|if (value > 1)
                                            {
                                                value = 3;
                                            }|]
                                            [|break;|]
                                    }

                                    return value;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_DoWhileFollowedByStatement()
    {
        const string code = """
                            public class Sample
                            {
                                public int Method()
                                {
                                    var i = 0;

                                    do
                                    {
                                        i++;
                                    }
                                    while (i < 3);
                                    [|return i;|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MessageText()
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

        await AnalyzerVerifier.VerifyAnalyzerAsync(
            code,
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(6, 9, 9, 10)
                .WithArguments("Add a blank line before the 'if' block"),
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(10, 9, 10, 22)
                .WithArguments("Add a blank line after the 'if' block"));
    }

    [Fact]
    public async Task ReportsDiagnostic_CommentDirectlyBeforeTry()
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
                                    [|try
                                    {
                                        await Task.Delay(100);
                                    }
                                    catch
                                    {
                                    }|]

                                    IsBusy = false;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_CommentDirectlyBeforeTryAndAfterCatch()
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
                                    [|try
                                    {
                                        await Task.Delay(100);
                                    }
                                    catch
                                    {
                                    }|]
                                    // Reset the busy flag
                                    [|IsBusy = false;|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_MultipleCommentLinesDirectlyBeforeIf()
    {
        const string code = """
                            public class Sample
                            {
                                public int Method(int value)
                                {
                                    value++;
                                    // First comment line
                                    // Second comment line
                                    [|if (value > 10)
                                    {
                                        value--;
                                    }|]

                                    return value;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_BlockCommentDirectlyBeforeWhile()
    {
        const string code = """
                            public class Sample
                            {
                                public int Method(int value)
                                {
                                    value++;
                                    /* Count down
                                       to ten */
                                    [|while (value > 10)
                                    {
                                        value--;
                                    }|]

                                    return value;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_UsingDeclarationBeforeIf()
    {
        const string code = """
                            using System.IO;

                            public class Sample
                            {
                                public void Method()
                                {
                                    using var stream = new MemoryStream();
                                    [|if (System.DateTime.Now.Hour > 12)
                                    {
                                        stream.SetLength(0);
                                    }|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_AwaitForeachAndAwaitUsingMessageText()
    {
        const string code = """
                            using System;
                            using System.Collections.Generic;
                            using System.Threading.Tasks;

                            public class Sample
                            {
                                public async Task Method(IAsyncEnumerable<int> items, IAsyncDisposable resource)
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
                                    count--;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(
            code,
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(10, 9, 13, 10)
                .WithArguments("Add a blank line before the 'foreach' block"),
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(19, 9, 19, 17)
                .WithArguments("Add a blank line after the 'using' block"));
    }

    [Fact]
    public async Task ReportsDiagnostic_DeconstructionForeachMessageText()
    {
        const string code = """
                            using System.Collections.Generic;

                            public class Sample
                            {
                                public int Method(Dictionary<string, int> items)
                                {
                                    var total = 0;
                                    foreach (var (key, value) in items)
                                    {
                                        total += value;
                                    }
                                    return total;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(
            code,
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(8, 9, 11, 10)
                .WithArguments("Add a blank line before the 'foreach' block"),
            new DiagnosticResult("ATC231", DiagnosticSeverity.Warning)
                .WithSpan(12, 9, 12, 22)
                .WithArguments("Add a blank line after the 'foreach' block"));
    }

    [Fact]
    public async Task ReportsDiagnostic_InLambdaAndLocalFunction()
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
                                        [|if (value > 10)
                                        {
                                            value--;
                                        }|]

                                        return value;
                                    };

                                    int Local(int value)
                                    {
                                        while (value > 10)
                                        {
                                            value--;
                                        }
                                        [|return value;|]
                                    }
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_LocalFunctionDirectlyAfterBlock()
    {
        const string code = """
                            public class Sample
                            {
                                public int Method(int value)
                                {
                                    if (value > 10)
                                    {
                                        value--;
                                    }
                                    [|int Local(int x)
                                    {
                                        return x + 1;
                                    }|]

                                    return Local(value);
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_PragmaDirectiveDirectlyBeforeBlock()
    {
        const string code = """
                            public class Sample
                            {
                                public int Method(int value)
                                {
                                    value++;
                            #pragma warning disable CS0162
                                    [|if (value > 10)
                                    {
                                        value--;
                                    }|]

                            #pragma warning restore CS0162
                                    return value;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_StatementAfterElseIfChain()
    {
        const string code = """
                            public class Sample
                            {
                                public int Method(int value)
                                {
                                    if (value > 10)
                                    {
                                        value--;
                                    }
                                    else if (value < 0)
                                    {
                                        value++;
                                    }
                                    [|return value;|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_NestedBlocks()
    {
        const string code = """
                            public class Sample
                            {
                                public int Method(int[] values)
                                {
                                    var total = 0;

                                    foreach (var value in values)
                                    {
                                        total++;
                                        [|if (value > 10)
                                        {
                                            total += value;
                                        }|]
                                    }

                                    return total;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_GuardClauseWithoutBracesBeforeBlock()
    {
        const string code = """
                            public class Sample
                            {
                                public int Method(string text)
                                {
                                    if (text is null) return 0;
                                    [|if (text.Length > 10)
                                    {
                                        text = text.Substring(0, 10);
                                    }|]

                                    return text.Length;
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
                                    value++;
                                    [|if (value > 10) return 10;
                                    else
                                    {
                                        value--;
                                    }|]

                                    return value;
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_ClosingEndIfDirectlyBeforeBlock()
    {
        // The #endif closes the region above, so the blank line belongs below it
        const string code = """
                            public class Sample
                            {
                                public void Method(bool flag)
                                {
                                    flag = !flag;
                            #if !NEVER_DEFINED
                                    System.Console.WriteLine(flag);
                            #endif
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
    public async Task ReportsDiagnostic_ClosingEndRegionDirectlyBeforeBlock()
    {
        const string code = """
                            public class Sample
                            {
                                public void Method(int count)
                                {
                                    #region Setup
                                    count++;
                                    #endregion
                                    [|if (count > 0)
                                    {
                                        count--;
                                    }|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_VariableOnlyUsedInsideBlockBody()
    {
        // The variable is used in the body, not in the header, so it is not setup for the block
        const string code = """
                            public class Sample
                            {
                                public void Method(bool flag)
                                {
                                    var message = "Hello";
                                    [|if (flag)
                                    {
                                        System.Console.WriteLine(message);
                                    }|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_CommentBetweenSetupAndBlock()
    {
        // A comment above the block belongs to the block, so the blank line goes above the comment
        const string code = """
                            public class Sample
                            {
                                public void Method(string? text)
                                {
                                    var trimmed = text?.Trim();
                                    // Nothing to do for empty text
                                    [|if (string.IsNullOrEmpty(trimmed))
                                    {
                                        return;
                                    }|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_SameNameAsMemberOfOtherObject()
    {
        // "other.Count" is the member of another object, not the local variable Count
        const string code = """
                            using System.Collections.Generic;

                            public class Sample
                            {
                                public void Method(List<int> other)
                                {
                                    var Count = 0;
                                    [|if (other.Count > 0)
                                    {
                                        Count++;
                                    }|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task ReportsDiagnostic_SetupBeforeDoWhileAndTry()
    {
        // A do-while condition comes after the body, and a try block has no header
        const string code = """
                            public class Sample
                            {
                                public void Method()
                                {
                                    var i = 0;
                                    [|do
                                    {
                                        i++;
                                    }
                                    while (i < 3);|]

                                    var value = i * 2;
                                    [|try
                                    {
                                        System.Console.WriteLine(value);
                                    }
                                    finally
                                    {
                                        i = 0;
                                    }|]
                                }
                            }
                            """;

        await AnalyzerVerifier.VerifyAnalyzerAsync(code);
    }
}