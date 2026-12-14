namespace Atc.Analyzer.RuleTester.Tests.Fakes;

/// <summary>
/// TST005: reports every class identifier twice, at the same place.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
internal sealed class DuplicateAnalyzer : DiagnosticAnalyzer
{
    public const string RuleId = "TST005";

    private static readonly DiagnosticDescriptor Rule = new(
        RuleId,
        "Duplicate",
        "Class found",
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
                var location = ((ClassDeclarationSyntax)nodeContext.Node).Identifier.GetLocation();
                nodeContext.ReportDiagnostic(Diagnostic.Create(Rule, location));
                nodeContext.ReportDiagnostic(Diagnostic.Create(Rule, location));
            },
            SyntaxKind.ClassDeclaration);
    }
}