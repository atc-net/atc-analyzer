namespace Atc.Analyzer.Rules.Style;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(ParameterInlineCodeFixProvider))]
[Shared]
public sealed class ParameterInlineCodeFixProvider : CodeFixProvider
{
    public override ImmutableArray<string> FixableDiagnosticIds
        => [RuleIdentifierConstants.Style.ParameterInline];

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
            // Determine which fix to offer based on the diagnostic message
            var message = diagnostic.GetMessage(CultureInfo.InvariantCulture);
            var moveToNewLine = message.IndexOf("should be on a new line", StringComparison.Ordinal) >= 0;

            var newParameterList = moveToNewLine
                ? await CreateNewLineLayoutAsync(context.Document, root, parameterList, context.CancellationToken).ConfigureAwait(false)
                : ParameterListLayout.CreateInlineLayout(parameterList);

            // No fix is offered when comments or directives in the list cannot be kept in the new layout
            if (newParameterList is null)
            {
                return;
            }

            var title = moveToNewLine
                ? "Move parameter to new line"
                : "Move parameter inline";

            RegisterCodeFix(context, root, parameterList, newParameterList, title);
        }
    }

    private static void RegisterCodeFix(
        CodeFixContext context,
        SyntaxNode root,
        ParameterListSyntax parameterList,
        ParameterListSyntax newParameterList,
        string title)
    {
        context.RegisterCodeFix(
            CodeAction.Create(
                title: title,
                createChangedDocument: _ => Task.FromResult(
                    context.Document.WithSyntaxRoot(root.ReplaceNode(parameterList, newParameterList))),
                equivalenceKey: nameof(ParameterInlineCodeFixProvider)),
            context.Diagnostics);
    }

    private static async Task<ParameterListSyntax?> CreateNewLineLayoutAsync(
        Document document,
        SyntaxNode root,
        ParameterListSyntax parameterList,
        CancellationToken cancellationToken)
    {
        var sourceText = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var options = document.Project.AnalyzerOptions.AnalyzerConfigOptionsProvider.GetOptions(parameterList.SyntaxTree);
        var endOfLine = await GetEndOfLineTriviaFromDocumentAsync(document, root, cancellationToken).ConfigureAwait(false);

        // Indent the parameter one level deeper than the line that is broken
        var lineIndentation = ParameterListLayout.GetLineIndentation(sourceText, parameterList.OpenParenToken.SpanStart);

        return ParameterListLayout.CreateSeparatedLayout(
            parameterList,
            lineIndentation,
            ParameterListLayout.GetIndentationUnit(lineIndentation, options),
            endOfLine);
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