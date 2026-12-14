namespace Atc.Analyzer.RuleTester.Tests.Fakes;

/// <summary>
/// TST002: throws on every class.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
internal sealed class ThrowingAnalyzer : DiagnosticAnalyzer
{
    public const string RuleId = "TST002";

    private static readonly DiagnosticDescriptor Rule = new(
        RuleId,
        "Throwing rule",
        "Never reported",
        "Test",
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(
            _ => throw new InvalidOperationException("Broken rule"),
            SyntaxKind.ClassDeclaration);
    }
}