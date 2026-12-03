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
                                    [|while (i < 3)
                                    {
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
                                            value = 2;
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
}