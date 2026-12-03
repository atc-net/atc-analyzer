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
}