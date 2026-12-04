namespace Atc.Analyzer.Rules.Style;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(MethodChainSeparationCodeFixProvider))]
[Shared]
public sealed class MethodChainSeparationCodeFixProvider : CodeFixProvider
{
    private const string SpaceIndentation = "    ";

    private sealed class MethodChainRewriter : CSharpSyntaxRewriter
    {
        private readonly SyntaxTrivia endOfLine;
        private readonly SyntaxTrivia indentation;
        private readonly HashSet<MemberAccessExpressionSyntax> lineBreakMemberAccesses;
        private readonly HashSet<MemberAccessExpressionSyntax> joinedMemberAccesses;

        public MethodChainRewriter(
            string methodIndentation,
            MethodChainLayout layout,
            SyntaxTrivia endOfLine)
        {
            lineBreakMemberAccesses = layout.LineBreakMemberAccesses;
            joinedMemberAccesses = layout.JoinedMemberAccesses;
            this.endOfLine = endOfLine;
            indentation = SyntaxFactory.Whitespace(methodIndentation);
        }

        public override SyntaxNode? VisitMemberAccessExpression(MemberAccessExpressionSyntax node)
        {
            // Visit the expression first (to handle nested member accesses)
            var newExpression = (ExpressionSyntax?)Visit(node.Expression);
            if (newExpression is null)
            {
                return node;
            }

            // Keep the dot on the line of the expression before it,
            // e.g. "Task.Run(work)" or the "NotBeNull()" in ".And.NotBeNull()"
            if (joinedMemberAccesses.Contains(node))
            {
                return node
                    .WithExpression(newExpression.WithoutTrailingTrivia())
                    .WithOperatorToken(node.OperatorToken.WithoutTrivia());
            }

            // Only format member accesses that are directly part of the method chain
            if (!lineBreakMemberAccesses.Contains(node))
            {
                return node.WithExpression(newExpression);
            }

            // Strip the whitespace and line breaks trailing the expression to avoid double line breaks
            // when reformatting partially-formatted chains, but keep any comments
            newExpression = newExpression.WithTrailingTrivia(GetTrailingComments(newExpression.GetTrailingTrivia()));

            // Add line break before the dot operator, keeping any comments placed on the lines before it
            return node
                .WithExpression(newExpression)
                .WithOperatorToken(node.OperatorToken
                    .WithLeadingTrivia(GetOperatorLeadingTrivia(node.OperatorToken.LeadingTrivia))
                    .WithTrailingTrivia(node.OperatorToken.TrailingTrivia.Where(IsComment)));
        }

        private static SyntaxTriviaList GetTrailingComments(SyntaxTriviaList trivia)
        {
            var result = new List<SyntaxTrivia>();
            foreach (var comment in trivia.Where(IsComment))
            {
                result.Add(SyntaxFactory.Space);
                result.Add(comment);
            }

            return SyntaxFactory.TriviaList(result);
        }

        private static bool IsComment(SyntaxTrivia trivia)
            => trivia.IsKind(SyntaxKind.SingleLineCommentTrivia) ||
               trivia.IsKind(SyntaxKind.MultiLineCommentTrivia);

        private SyntaxTriviaList GetOperatorLeadingTrivia(SyntaxTriviaList trivia)
        {
            var result = new List<SyntaxTrivia> { endOfLine, indentation };

            // Comments placed before the dot operator are kept, each on its own line
            foreach (var comment in trivia.Where(IsComment))
            {
                result.Add(comment);
                result.Add(endOfLine);
                result.Add(indentation);
            }

            return SyntaxFactory.TriviaList(result);
        }
    }

    // The member accesses of a method chain that get a line break before the dot,
    // and those whose dot is kept on the line of the expression before it.
    private sealed class MethodChainLayout
    {
        public HashSet<MemberAccessExpressionSyntax> LineBreakMemberAccesses { get; } = [];

        public HashSet<MemberAccessExpressionSyntax> JoinedMemberAccesses { get; } = [];
    }

    public override ImmutableArray<string> FixableDiagnosticIds
        => [RuleIdentifierConstants.Style.MethodChainSeparation];

    public override FixAllProvider GetFixAllProvider()
        => FixAllProvider.Create(FixAllInDocumentAsync);

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        if (root is null)
        {
            return;
        }

        var diagnostic = context.Diagnostics.First();
        var invocationExpression = FindInvocationExpression(root, diagnostic.Location.SourceSpan);
        if (invocationExpression is null)
        {
            return;
        }

        var semanticModel = await context.Document.GetSemanticModelAsync(context.CancellationToken).ConfigureAwait(false);
        if (semanticModel is null ||
            GetMethodChainLayout(invocationExpression, semanticModel, context.CancellationToken) is null)
        {
            return;
        }

        context.RegisterCodeFix(
            CodeAction.Create(
                title: "Place method chain on separate lines",
                createChangedDocument: c => FormatMethodChainAsync(context.Document, invocationExpression, c),
                equivalenceKey: nameof(MethodChainSeparationCodeFixProvider)),
            context.Diagnostics);
    }

    // Places the method chains inside the annotated node that ATC203 reports on separate lines, the same way as this code fix.
    // Used by code fixes that create method chains, so the code they produce is not reported by ATC203.
    internal static async Task<Document> FormatReportedMethodChainsAsync(
        Document document,
        SyntaxAnnotation annotation,
        CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        var semanticModel = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
        var node = root?
            .GetAnnotatedNodes(annotation)
            .FirstOrDefault();

        if (root is null ||
            semanticModel is null ||
            node is null)
        {
            return document;
        }

        var options = document.Project.AnalyzerOptions.AnalyzerConfigOptionsProvider.GetOptions(root.SyntaxTree);
        var invocations = node
            .DescendantNodesAndSelf()
            .OfType<InvocationExpressionSyntax>()
            .Where(invocation => MethodChainSeparationAnalyzer.IsSeparationRequired(invocation, semanticModel, options, cancellationToken))
            .ToList();

        return await FormatMethodChainsAsync(document, root, invocations, cancellationToken).ConfigureAwait(false);
    }

    private static async Task<Document?> FixAllInDocumentAsync(
        FixAllContext fixAllContext,
        Document document,
        ImmutableArray<Diagnostic> diagnostics)
    {
        var cancellationToken = fixAllContext.CancellationToken;
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        if (root is null)
        {
            return document;
        }

        var invocations = new List<InvocationExpressionSyntax>();
        foreach (var diagnostic in diagnostics.OrderBy(d => d.Location.SourceSpan.Start))
        {
            var invocation = FindInvocationExpression(root, diagnostic.Location.SourceSpan);
            if (invocation is not null &&
                !invocations.Contains(invocation))
            {
                invocations.Add(invocation);
            }
        }

        return await FormatMethodChainsAsync(document, root, invocations, cancellationToken).ConfigureAwait(false);
    }

    private static async Task<Document> FormatMethodChainsAsync(
        Document document,
        SyntaxNode root,
        List<InvocationExpressionSyntax> invocations,
        CancellationToken cancellationToken)
    {
        if (invocations.Count == 0)
        {
            return document;
        }

        // Annotate all method chains up front, so they can be found again after the earlier fixes changed the document.
        // The chains are formatted one at a time in document order, so a chain nested inside another chain
        // (e.g. in a lambda argument) is indented relative to the already formatted outer chain.
        var annotatedInvocations = invocations
            .Select(invocation => (Invocation: invocation, Annotation: new SyntaxAnnotation()))
            .ToList();

        root = root.ReplaceNodes(
            annotatedInvocations.Select(x => x.Invocation),
            (original, rewritten) => rewritten.WithAdditionalAnnotations(
                annotatedInvocations.First(x => x.Invocation == original).Annotation));
        document = document.WithSyntaxRoot(root);

        foreach (var (_, annotation) in annotatedInvocations)
        {
            var currentRoot = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
            var invocation = currentRoot?
                .GetAnnotatedNodes(annotation)
                .OfType<InvocationExpressionSyntax>()
                .FirstOrDefault();

            if (invocation is not null)
            {
                document = await FormatMethodChainAsync(document, invocation, cancellationToken).ConfigureAwait(false);
            }
        }

        return document;
    }

    private static InvocationExpressionSyntax? FindInvocationExpression(
        SyntaxNode root,
        TextSpan diagnosticSpan)
    {
        // Find the innermost node at the diagnostic location
        var node = root.FindNode(diagnosticSpan, getInnermostNodeForTie: true);

        // The diagnostic could be on an InvocationExpression or AwaitExpression
        return node switch
        {
            InvocationExpressionSyntax invocation => invocation,
            AwaitExpressionSyntax { Expression: InvocationExpressionSyntax awaitedInvocation } => awaitedInvocation,

            // If the node is part of an invocation (e.g., member access), get the invocation
            _ => node.Parent as InvocationExpressionSyntax,
        };
    }

    private static MethodChainLayout? GetMethodChainLayout(
        InvocationExpressionSyntax invocationExpression,
        SemanticModel semanticModel,
        CancellationToken cancellationToken)
    {
        var invocationNodes = MethodChainSeparationAnalyzer.GetChainInvocations(invocationExpression, semanticModel, cancellationToken);
        if (invocationNodes.Count < 2)
        {
            return null;
        }

        var layout = new MethodChainLayout();

        // The call that starts the chain keeps its receiver on the same line, e.g. "Task.Run(work)" or "this.GetData()"
        var allInvocationNodes = invocationExpression.GetInvocationNodes();
        var firstInvocation = allInvocationNodes[allInvocationNodes.Count - 1];

        var startsWithReceiverCall = MethodChainSeparationAnalyzer.IsChainStartInvocation(firstInvocation, semanticModel, cancellationToken);
        if (startsWithReceiverCall &&
            firstInvocation.Expression is MemberAccessExpressionSyntax startMemberAccess &&
            HasOnlyWhitespaceAroundOperator(startMemberAccess))
        {
            layout.JoinedMemberAccesses.Add(startMemberAccess);
        }

        foreach (var invocation in invocationNodes)
        {
            if ((startsWithReceiverCall && invocation == firstInvocation) ||
                invocation.Expression is not MemberAccessExpressionSyntax memberAccess)
            {
                continue;
            }

            // A property accessed between two calls moves down together with the call after it,
            // e.g. ".And.NotBeNull()" instead of ".Be(expected).And" followed by ".NotBeNull()"
            var propertyAccess = GetPropertyAccessBeforeCall(memberAccess);
            if (propertyAccess is not null &&
                HasOnlyWhitespaceAroundOperator(memberAccess))
            {
                layout.LineBreakMemberAccesses.Add(propertyAccess);
                layout.JoinedMemberAccesses.Add(memberAccess);
            }
            else
            {
                layout.LineBreakMemberAccesses.Add(memberAccess);
            }
        }

        // The trivia before the dot of each method is replaced by a line break and indentation.
        // If that trivia holds preprocessor directives (e.g. #if DEBUG), removing them would change the code,
        // so the fix is not offered.
        return layout.LineBreakMemberAccesses.Any(memberAccess => memberAccess.OperatorToken.LeadingTrivia.Any(t => t.IsDirective || t.IsKind(SyntaxKind.DisabledTextTrivia)))
            ? null
            : layout;
    }

    private static MemberAccessExpressionSyntax? GetPropertyAccessBeforeCall(MemberAccessExpressionSyntax memberAccess)
    {
        // Walk down the properties accessed directly before the call, e.g. ".And" in ".Be(expected).And.NotBeNull()".
        // They only belong to the call when they follow another call of the chain, including the call the chain starts
        // from (e.g. ".Result" in "Task.Run(work).Result.Trim()"). Properties the chain starts from,
        // e.g. "person.Address.City" in "person.Address.City.Trim().ToLower()", stay where they are.
        MemberAccessExpressionSyntax? propertyAccess = null;
        var expression = memberAccess.Expression;
        while (expression is MemberAccessExpressionSyntax property)
        {
            propertyAccess = property;
            expression = property.Expression;
        }

        return expression is InvocationExpressionSyntax
            ? propertyAccess
            : null;
    }

    private static bool HasOnlyWhitespaceAroundOperator(MemberAccessExpressionSyntax memberAccess)
        => memberAccess.Expression
            .GetTrailingTrivia()
            .Concat(memberAccess.OperatorToken.LeadingTrivia)
            .Concat(memberAccess.OperatorToken.TrailingTrivia)
            .All(t => t.IsKind(SyntaxKind.WhitespaceTrivia) || t.IsKind(SyntaxKind.EndOfLineTrivia));

    private static async Task<Document> FormatMethodChainAsync(
        Document document,
        InvocationExpressionSyntax invocationExpression,
        CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        var semanticModel = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
        if (root is null ||
            semanticModel is null)
        {
            return document;
        }

        var layout = GetMethodChainLayout(invocationExpression, semanticModel, cancellationToken);
        if (layout is null)
        {
            return document;
        }

        // Indent the methods one level deeper than the line the method chain starts on.
        // Tab-indented code is indented with a tab, otherwise with 4 spaces.
        var sourceText = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var baseIndentation = GetLineIndentation(sourceText, invocationExpression.SpanStart);
        var methodIndentation = baseIndentation.IndexOf('\t') >= 0
            ? baseIndentation + "\t"
            : baseIndentation + SpaceIndentation;

        // Get the line ending trivia
        var endOfLine = await GetEndOfLineTriviaFromDocumentAsync(document, root, cancellationToken).ConfigureAwait(false);

        // Use a syntax rewriter to transform the method chain
        var rewriter = new MethodChainRewriter(methodIndentation, layout, endOfLine);
        var newInvocationExpression = (InvocationExpressionSyntax?)rewriter.Visit(invocationExpression) ?? invocationExpression;

        // Replace the original invocation with the formatted one
        var newRoot = root.ReplaceNode(invocationExpression, newInvocationExpression);
        return document.WithSyntaxRoot(newRoot);
    }

    private static string GetLineIndentation(
        SourceText sourceText,
        int position)
    {
        // The leading whitespace of the line containing the position, e.g. the line where the method chain starts
        var lineText = sourceText.Lines.GetLineFromPosition(position).ToString();

        var length = 0;
        while (length < lineText.Length &&
               (lineText[length] == ' ' || lineText[length] == '\t'))
        {
            length++;
        }

        return lineText.Substring(0, length);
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