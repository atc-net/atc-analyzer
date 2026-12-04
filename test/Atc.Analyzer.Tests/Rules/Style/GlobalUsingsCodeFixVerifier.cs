namespace Atc.Analyzer.Tests.Rules.Style;

/// <summary>
/// Verifier for the GlobalUsings code fixes (ATC220 and ATC221).
/// The code fixes change two documents: the source file and GlobalUsings.cs (which is created when missing).
/// </summary>
/// <typeparam name="TAnalyzer">The analyzer type.</typeparam>
/// <typeparam name="TCodeFix">The code fix provider type.</typeparam>
internal static class GlobalUsingsCodeFixVerifier<TAnalyzer, TCodeFix>
    where TAnalyzer : DiagnosticAnalyzer, new()
    where TCodeFix : CodeFixProvider, new()
{
    public const string GlobalUsingsFileName = "GlobalUsings.cs";

    /// <summary>
    /// Verifies the code fix for a project with one source file and an optional GlobalUsings.cs.
    /// </summary>
    /// <param name="source">The source file.</param>
    /// <param name="expected">The expected diagnostics.</param>
    /// <param name="fixedSource">The expected source file after the fix.</param>
    /// <param name="globalUsingsSource">The existing GlobalUsings.cs, or <c>null</c> when the project has none.</param>
    /// <param name="fixedGlobalUsingsSource">The expected GlobalUsings.cs after the fix.</param>
    /// <param name="editorConfigOptions">Extra .editorconfig lines for the [*] section.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public static Task VerifyCodeFixAsync(
        string source,
        DiagnosticResult[] expected,
        string fixedSource,
        string? globalUsingsSource,
        string fixedGlobalUsingsSource,
        string? editorConfigOptions = null)
    {
        var test = CreateTest(editorConfigOptions);

        test.TestState.Sources.Add(source.NormalizeLineEndings());
        if (globalUsingsSource is not null)
        {
            test.TestState.Sources.Add((GlobalUsingsFileName, globalUsingsSource.NormalizeLineEndings()));
        }

        test.FixedState.Sources.Add(fixedSource.NormalizeLineEndings());
        test.FixedState.Sources.Add((GlobalUsingsFileName, fixedGlobalUsingsSource.NormalizeLineEndings()));

        test.ExpectedDiagnostics.AddRange(expected);

        return test.RunAsync();
    }

    /// <summary>
    /// Creates a code fix test with LF line endings and the given extra .editorconfig lines.
    /// </summary>
    /// <param name="editorConfigOptions">Extra .editorconfig lines for the [*] section.</param>
    /// <returns>The code fix test.</returns>
    public static CSharpCodeFixTest<TAnalyzer, TCodeFix, DefaultVerifier> CreateTest(
        string? editorConfigOptions = null)
    {
        var test = new CSharpCodeFixTest<TAnalyzer, TCodeFix, DefaultVerifier>
        {
            ReferenceAssemblies = ReferenceAssemblies.Net.Net90,
            CompilerDiagnostics = CompilerDiagnostics.None,
        };

        test.TestState.AnalyzerConfigFiles.Add((
            "/.editorconfig",
            "root = true\n\n[*]\nend_of_line = lf\n" + editorConfigOptions?.NormalizeLineEndings()));

        return test;
    }
}