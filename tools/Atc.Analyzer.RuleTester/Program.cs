namespace Atc.Analyzer.RuleTester;

internal static class Program
{
    public static Task<int> Main(string[] args)
    {
        ArgumentNullException.ThrowIfNull(args);

        // Before anything creates the console: it keeps the encoding it starts with, and the code page of the shell
        // (such as 850) would mangle box characters and source text in a redirected report
        System.Console.OutputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

        // Piped to a file or read by a tool: a wide, color-free report
        ConsoleOutputWidthHelper.ApplyRedirectedOutputWidth();
        args = ProgramCsHelper.SetHelpArgumentIfNeeded(args);

        var app = CommandAppFactory.CreateWithRootCommand<AnalyzeCommand>(new ServiceCollection());
        app.Configure(config =>
        {
            config.AddExample(@"D:\Code\some-repo", "--rule", "ATC240,ATC241", "--show-fixes");
        });

        return app.RunAsync(args);
    }
}