namespace Atc.Analyzer.RuleTester.Tests.Fakes;

/// <summary>
/// TST006: reports every invocation of a method named "Call", so <c>Call(Call(1))</c> gives two nested hits.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
internal sealed class CallAnalyzer : DiagnosticAnalyzer
{
    public const string RuleId = "TST006";

    private static readonly DiagnosticDescriptor Rule = new(
        RuleId,
        "Call",
        "Call found",
        "Test",
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(
            nodeContext =>
            {
                if (nodeContext.Node is InvocationExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.ValueText: "Call" } })
                {
                    nodeContext.ReportDiagnostic(Diagnostic.Create(Rule, nodeContext.Node.GetLocation()));
                }
            },
            SyntaxKind.InvocationExpression);
    }
}