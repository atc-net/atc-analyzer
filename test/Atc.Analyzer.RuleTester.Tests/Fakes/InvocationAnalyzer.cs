namespace Atc.Analyzer.RuleTester.Tests.Fakes;

/// <summary>
/// TST003: reports every invocation.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
internal sealed class InvocationAnalyzer : DiagnosticAnalyzer
{
    public const string RuleId = "TST003";

    private static readonly DiagnosticDescriptor Rule = new(
        RuleId,
        "Invocation",
        "Invocation found",
        "Test",
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(
            nodeContext => nodeContext.ReportDiagnostic(Diagnostic.Create(Rule, nodeContext.Node.GetLocation())),
            SyntaxKind.InvocationExpression);
    }
}