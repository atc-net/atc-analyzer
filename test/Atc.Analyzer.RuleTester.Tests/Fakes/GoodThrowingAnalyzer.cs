namespace Atc.Analyzer.RuleTester.Tests.Fakes;

/// <summary>
/// TST007: reports nothing, and throws on classes named "Good...": it crashes only on code that a fix renamed.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
internal sealed class GoodThrowingAnalyzer : DiagnosticAnalyzer
{
    public const string RuleId = "TST007";

    private static readonly DiagnosticDescriptor Rule = new(
        RuleId,
        "Throws on fixed code",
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
            nodeContext =>
            {
                if (((ClassDeclarationSyntax)nodeContext.Node).Identifier.ValueText.StartsWith("Good", StringComparison.Ordinal))
                {
                    throw new InvalidOperationException("Broken on fixed code");
                }
            },
            SyntaxKind.ClassDeclaration);
    }
}