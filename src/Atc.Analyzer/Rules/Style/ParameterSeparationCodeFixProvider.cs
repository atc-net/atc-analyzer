// ReSharper disable ConvertIfStatementToSwitchStatement
// ReSharper disable LoopCanBeConvertedToQuery
// ReSharper disable ForCanBeConvertedToForeach
namespace Atc.Analyzer.Rules.Style;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(ParameterSeparationCodeFixProvider))]
[Shared]
public sealed class ParameterSeparationCodeFixProvider : CodeFixProvider
{
    public override ImmutableArray<string> FixableDiagnosticIds
        => [RuleIdentifierConstants.Style.ParameterSeparation];

    public override FixAllProvider GetFixAllProvider()
        => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        if (root is null)
        {
            return;
        }

        var diagnostic = context.Diagnostics.First();
        var diagnosticSpan = diagnostic.Location.SourceSpan;

        // Find the node identified by the diagnostic
        var node = root.FindNode(diagnosticSpan);

        // The diagnostic points to the parameter list, find the declaration
        ParameterListSyntax? parameterList = null;
        SyntaxNode? declaration = null;

        // Check if the node is the parameter list itself
        if (node is ParameterListSyntax paramList)
        {
            parameterList = paramList;

            // Find the parent declaration
            declaration = node.Parent;
        }

        // If we have a declaration, register the code fix
        if (declaration is not null &&
            parameterList is not null &&
            declaration
                is MethodDeclarationSyntax
                or ConstructorDeclarationSyntax
                or LocalFunctionStatementSyntax
                or DelegateDeclarationSyntax
                or OperatorDeclarationSyntax
                or ConversionOperatorDeclarationSyntax)
        {
            var sourceText = await context.Document.GetTextAsync(context.CancellationToken).ConfigureAwait(false);
            var options = context.Document.Project.AnalyzerOptions.AnalyzerConfigOptionsProvider.GetOptions(parameterList.SyntaxTree);
            var endOfLine = await GetEndOfLineTriviaFromDocumentAsync(context.Document, root, context.CancellationToken).ConfigureAwait(false);

            // Indent the parameters one level deeper than the line that is broken
            var lineIndentation = ParameterListLayout.GetLineIndentation(sourceText, parameterList.OpenParenToken.SpanStart);

            var newParameterList = ParameterListLayout.CreateSeparatedLayout(
                parameterList,
                lineIndentation,
                ParameterListLayout.GetIndentationUnit(lineIndentation, options),
                endOfLine);

            // No fix is offered when comments or directives in the list cannot be kept in the new layout
            if (newParameterList is null)
            {
                return;
            }

            RegisterCodeFix(context, root, parameterList, newParameterList);
        }
    }

    private static void RegisterCodeFix(
        CodeFixContext context,
        SyntaxNode root,
        ParameterListSyntax parameterList,
        ParameterListSyntax newParameterList)
    {
        context.RegisterCodeFix(
            CodeAction.Create(
                title: "Separate multi parameters on individual lines",
                createChangedDocument: _ => Task.FromResult(
                    context.Document.WithSyntaxRoot(root.ReplaceNode(parameterList, newParameterList))),
                equivalenceKey: nameof(ParameterSeparationCodeFixProvider)),
            context.Diagnostics);
    }

    private static async Task<SyntaxTrivia> GetEndOfLineTriviaFromDocumentAsync(
        Document document,
        SyntaxNode root,
        CancellationToken cancellationToken)
    {
        // Try to read the end_of_line setting from EditorConfig
        var syntaxTree = await document.GetSyntaxTreeAsync(cancellationToken).ConfigureAwait(false);
        if (syntaxTree is not null)
        {
            var options = document.Project.AnalyzerOptions.AnalyzerConfigOptionsProvider.GetOptions(syntaxTree);
            if (options.TryGetValue("end_of_line", out var endOfLineValue))
            {
                return endOfLineValue switch
                {
                    "crlf" => SyntaxFactory.CarriageReturnLineFeed,
                    "lf" => SyntaxFactory.LineFeed,
                    "cr" => SyntaxFactory.CarriageReturn,
                    _ => SyntaxFactory.LineFeed,
                };
            }
        }

        // Fallback: check the source text for line endings
        var sourceText = await root.SyntaxTree.GetTextAsync(cancellationToken).ConfigureAwait(false);
        foreach (var line in sourceText.Lines)
        {
            if (line.EndIncludingLineBreak > line.End)
            {
                var lineBreakText = sourceText.ToString(new Microsoft.CodeAnalysis.Text.TextSpan(line.End, line.EndIncludingLineBreak - line.End));
                return lineBreakText == "\r\n"
                    ? SyntaxFactory.CarriageReturnLineFeed
                    : SyntaxFactory.LineFeed;
            }
        }

        // Default to LF if we can't detect
        return SyntaxFactory.LineFeed;
    }
}