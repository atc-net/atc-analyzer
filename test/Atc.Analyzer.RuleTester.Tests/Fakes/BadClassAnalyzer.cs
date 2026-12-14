namespace Atc.Analyzer.RuleTester.Tests.Fakes;

/// <summary>
/// TST001: reports the identifier of every class whose name starts with "Bad",
/// unless the option <c>dotnet_diagnostic.TST001.report</c> is <c>false</c>.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
internal sealed class BadClassAnalyzer : DiagnosticAnalyzer
{
    public const string RuleId = "TST001";

    public static readonly DiagnosticDescriptor Rule = new(
        RuleId,
        "Bad class",
        "Class '{0}' is bad",
        "Test",
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(AnalyzeClass, SyntaxKind.ClassDeclaration);
    }

    private static void AnalyzeClass(SyntaxNodeAnalysisContext context)
    {
        var options = context.Options.AnalyzerConfigOptionsProvider.GetOptions(context.Node.SyntaxTree);
        if (options.TryGetValue("dotnet_diagnostic.TST001.report", out var report) &&
            string.Equals(report, "false", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var identifier = ((ClassDeclarationSyntax)context.Node).Identifier;
        if (identifier.ValueText.StartsWith("Bad", StringComparison.Ordinal))
        {
            context.ReportDiagnostic(Diagnostic.Create(Rule, identifier.GetLocation(), identifier.ValueText));
        }
    }
}