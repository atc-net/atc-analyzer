namespace Atc.Analyzer.Rules.Usage;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(GeneratedRegexCompiledFlagCodeFixProvider))]
[Shared]
public sealed class GeneratedRegexCompiledFlagCodeFixProvider : CodeFixProvider
{
    public override ImmutableArray<string> FixableDiagnosticIds
        => [RuleIdentifierConstants.Usage.GeneratedRegexCompiledFlag];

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

        // The diagnostic is reported on the RegexOptions.Compiled flag itself
        if (root.FindNode(diagnosticSpan, getInnermostNodeForTie: true) is not ExpressionSyntax compiledFlag ||
            compiledFlag.FirstAncestorOrSelf<AttributeSyntax>() is null)
        {
            return;
        }

        context.RegisterCodeFix(
            CodeAction.Create(
                title: "Remove redundant RegexOptions.Compiled flag",
                createChangedDocument: c => RemoveCompiledFlagAsync(context.Document, compiledFlag, c),
                equivalenceKey: nameof(GeneratedRegexCompiledFlagCodeFixProvider)),
            context.Diagnostics);
    }

    private static async Task<Document> RemoveCompiledFlagAsync(
        Document document,
        ExpressionSyntax compiledFlag,
        CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        if (root is null)
        {
            return document;
        }

        // Parentheses and casts around the flag alone are removed together with it
        ExpressionSyntax operand = compiledFlag;
        while (operand.Parent is ParenthesizedExpressionSyntax or CastExpressionSyntax)
        {
            operand = (ExpressionSyntax)operand.Parent;
        }

        SyntaxNode newRoot;
        if (operand.Parent is BinaryExpressionSyntax binaryExpression &&
            binaryExpression.IsKind(SyntaxKind.BitwiseOrExpression))
        {
            // Combined with other flags: remove the flag and its | operator
            var (oldNode, newNode) = RemoveOperand(binaryExpression, operand);
            newRoot = root.ReplaceNode(oldNode, newNode);
        }
        else if (operand.Parent is AttributeArgumentSyntax optionsArgument &&
                 optionsArgument.Parent is AttributeArgumentListSyntax argumentList)
        {
            // Compiled is the only flag
            newRoot = argumentList.Arguments.Count > 2
                ? root.ReplaceNode(compiledFlag, CreateNoneFlag(compiledFlag))
                : root.ReplaceNode(argumentList, RemoveArgument(argumentList, optionsArgument));
        }
        else
        {
            return document;
        }

        return document.WithSyntaxRoot(newRoot);
    }

    private static (SyntaxNode OldNode, SyntaxNode NewNode) RemoveOperand(
        BinaryExpressionSyntax binaryExpression,
        ExpressionSyntax operand)
    {
        // Keep the trivia around the whole expression (e.g. the line break before a leading | operator)
        var remaining = binaryExpression.Left == operand
            ? binaryExpression.Right.WithLeadingTrivia(binaryExpression.GetLeadingTrivia())
            : binaryExpression.Left.WithTrailingTrivia(binaryExpression.GetTrailingTrivia());

        // Parentheses around a single remaining flag are no longer needed
        if (binaryExpression.Parent is ParenthesizedExpressionSyntax parenthesizedExpression &&
            remaining is not BinaryExpressionSyntax)
        {
            return (parenthesizedExpression, remaining.WithTriviaFrom(parenthesizedExpression));
        }

        return (binaryExpression, remaining);
    }

    private static ExpressionSyntax CreateNoneFlag(ExpressionSyntax compiledFlag)
    {
        // Keep the way RegexOptions is written (RegexOptions.X, fully qualified, alias or using static)
        if (compiledFlag is MemberAccessExpressionSyntax memberAccess)
        {
            return memberAccess.WithName(
                SyntaxFactory
                    .IdentifierName("None")
                    .WithTriviaFrom(memberAccess.Name));
        }

        return SyntaxFactory
            .IdentifierName("None")
            .WithTriviaFrom(compiledFlag);
    }

    private static AttributeArgumentListSyntax RemoveArgument(
        AttributeArgumentListSyntax argumentList,
        AttributeArgumentSyntax optionsArgument)
    {
        // Only the pattern is left, so the options argument can be removed
        var newArguments = argumentList.Arguments.Remove(optionsArgument);

        // If we removed the last argument and there's trailing trivia, clean it up
        if (newArguments.Count > 0 &&
            argumentList.Arguments.IndexOf(optionsArgument) == argumentList.Arguments.Count - 1)
        {
            var lastArg = newArguments[newArguments.Count - 1];
            newArguments = newArguments.Replace(lastArg, lastArg.WithTrailingTrivia());
        }

        return argumentList.WithArguments(newArguments);
    }
}