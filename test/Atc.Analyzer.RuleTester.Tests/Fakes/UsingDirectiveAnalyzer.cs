namespace Atc.Analyzer.RuleTester.Tests.Fakes;

/// <summary>
/// TST004: reports every using directive, also in generated code.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
internal sealed class UsingDirectiveAnalyzer : DiagnosticAnalyzer
{
    public const string RuleId = "TST004";

    private static readonly DiagnosticDescriptor Rule = new(
        RuleId,
        "Using directive",
        "Using directive found",
        "Test",
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(
            nodeContext => nodeContext.ReportDiagnostic(Diagnostic.Create(Rule, nodeContext.Node.GetLocation())),
            SyntaxKind.UsingDirective);
    }
}