namespace Atc.Analyzer.Rules.Style;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(InterpolationMethodChainCodeFixProvider))]
[Shared]
public sealed class InterpolationMethodChainCodeFixProvider : CodeFixProvider
{
    public override ImmutableArray<string> FixableDiagnosticIds
        => [RuleIdentifierConstants.Style.InterpolationMethodChain];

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

        // Find the method chain (invocation or null-conditional access) at the diagnostic location
        var expression = FindChainExpression(root, diagnostic.Location.SourceSpan);
        if (expression is null)
        {
            return;
        }

        var semanticModel = await context.Document.GetSemanticModelAsync(context.CancellationToken).ConfigureAwait(false);
        if (semanticModel is null ||
            !CanExtractToVariable(expression, semanticModel, context.CancellationToken))
        {
            return;
        }

        context.RegisterCodeFix(
            CodeAction.Create(
                title: "Extract to local variable",
                createChangedDocument: c => ExtractToVariableAsync(context.Document, expression, c),
                equivalenceKey: nameof(InterpolationMethodChainCodeFixProvider)),
            context.Diagnostics);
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

        // Annotate all method chains up front, so they can be found again after the earlier fixes changed the document.
        // The chains are extracted one at a time in document order, so each new variable gets a unique name.
        var annotatedExpressions = new List<(ExpressionSyntax Expression, SyntaxAnnotation Annotation)>();
        foreach (var diagnostic in diagnostics.OrderBy(d => d.Location.SourceSpan.Start))
        {
            var expression = FindChainExpression(root, diagnostic.Location.SourceSpan);
            if (expression is not null &&
                annotatedExpressions.TrueForAll(x => x.Expression != expression))
            {
                annotatedExpressions.Add((expression, new SyntaxAnnotation()));
            }
        }

        root = root.ReplaceNodes(
            annotatedExpressions.Select(x => x.Expression),
            (original, rewritten) => rewritten.WithAdditionalAnnotations(
                annotatedExpressions.First(x => x.Expression == original).Annotation));
        document = document.WithSyntaxRoot(root);

        foreach (var (_, annotation) in annotatedExpressions)
        {
            var currentRoot = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
            var expression = currentRoot?
                .GetAnnotatedNodes(annotation)
                .OfType<ExpressionSyntax>()
                .FirstOrDefault();

            if (expression is null)
            {
                continue;
            }

            var semanticModel = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
            if (semanticModel is not null &&
                CanExtractToVariable(expression, semanticModel, cancellationToken))
            {
                document = await ExtractToVariableAsync(document, expression, cancellationToken).ConfigureAwait(false);
            }
        }

        return document;
    }

    private static ExpressionSyntax? FindChainExpression(
        SyntaxNode root,
        TextSpan diagnosticSpan)
    {
        var node = root.FindNode(diagnosticSpan, getInnermostNodeForTie: true);
        if (node is InvocationExpressionSyntax or ConditionalAccessExpressionSyntax)
        {
            return (ExpressionSyntax)node;
        }

        // Try to find the invocation in descendants
        return node
            .DescendantNodesAndSelf()
            .OfType<InvocationExpressionSyntax>()
            .FirstOrDefault();
    }

    private static bool CanExtractToVariable(
        ExpressionSyntax expression,
        SemanticModel semanticModel,
        CancellationToken cancellationToken)
    {
        // The variable is declared in front of the statement containing the interpolated string, so that statement
        // must be in a block. This is not the case for e.g. expression-bodied members, field initializers,
        // expression-bodied local functions or embedded statements (an if-statement body without braces, else if).
        var containingStatement = expression.FirstAncestorOrSelf<StatementSyntax>();
        if (containingStatement is null or LocalFunctionStatementSyntax ||
            containingStatement.Parent is not (BlockSyntax or SwitchSectionSyntax or GlobalStatementSyntax))
        {
            return false;
        }

        // Moving the expression in front of the statement must not change when or how often it is evaluated:
        // lambdas and query clauses are evaluated later (and may use their own parameters),
        // loop conditions are evaluated on every iteration,
        // and e.g. a branch of "?:" or the right side of "&&" is only evaluated in some cases.
        if (expression
                .Ancestors()
                .TakeWhile(node => node != containingStatement)
                .Any(node => node is AnonymousFunctionExpressionSyntax or QueryBodySyntax) ||
            IsInLoopCondition(expression, containingStatement) ||
            IsConditionallyEvaluated(expression, containingStatement) ||
            HasSideEffectsEvaluatedBefore(expression, containingStatement))
        {
            return false;
        }

        // The expression may not use variables declared by the statement itself (e.g. out var, pattern or catch variables)
        return !UsesVariableDeclaredInStatement(expression, containingStatement, semanticModel, cancellationToken);
    }

    private static bool IsInLoopCondition(
        ExpressionSyntax expression,
        StatementSyntax containingStatement)
        => containingStatement switch
        {
            WhileStatementSyntax whileStatement => whileStatement.Condition.Span.Contains(expression.Span),
            DoStatementSyntax doStatement => doStatement.Condition.Span.Contains(expression.Span),
            ForStatementSyntax forStatement => (forStatement.Condition is not null && forStatement.Condition.Span.Contains(expression.Span)) ||
                                               forStatement.Incrementors.Any(incrementor => incrementor.Span.Contains(expression.Span)),
            _ => false,
        };

    private static bool IsConditionallyEvaluated(
        ExpressionSyntax expression,
        StatementSyntax containingStatement)
    {
        SyntaxNode child = expression;
        foreach (var parent in expression.Ancestors().TakeWhile(node => node != containingStatement))
        {
            if (IsConditionallyEvaluatedPart(parent, child))
            {
                return true;
            }

            child = parent;
        }

        return false;
    }

    private static bool IsConditionallyEvaluatedPart(
        SyntaxNode parent,
        SyntaxNode child)
        => parent switch
        {
            // The branches of "condition ? whenTrue : whenFalse"
            ConditionalExpressionSyntax conditional => child != conditional.Condition,

            // The right side of "&&", "||" and "??"
            BinaryExpressionSyntax binary when binary.IsKind(SyntaxKind.LogicalAndExpression) ||
                                               binary.IsKind(SyntaxKind.LogicalOrExpression) ||
                                               binary.IsKind(SyntaxKind.CoalesceExpression)
                => child == binary.Right,

            // The right side of "??="
            AssignmentExpressionSyntax assignment when assignment.IsKind(SyntaxKind.CoalesceAssignmentExpression)
                => child == assignment.Right,

            // The part after "?." or "?["
            ConditionalAccessExpressionSyntax conditionalAccess => child == conditionalAccess.WhenNotNull,

            // A switch expression arm, a "case ... when" guard and a "catch ... when" filter
            SwitchExpressionArmSyntax or WhenClauseSyntax or CatchFilterClauseSyntax => true,

            _ => false,
        };

    /// <summary>
    /// Moving the expression in front of the statement would run it before code that comes earlier in the
    /// same statement. If that code may have side effects, the result can change, e.g.
    /// <c>sb.Append(x).Append($"{sb.ToString().Trim().ToUpper()}")</c> or
    /// <c>$"{queue.Dequeue()} {queue.Peek().Trim().ToUpper()}"</c>.
    /// Calls, object creation, assignments, increments, decrements and await count as side effects.
    /// <c>nameof(...)</c> and the body of a lambda (which does not run there) do not.
    /// </summary>
    private static bool HasSideEffectsEvaluatedBefore(
        ExpressionSyntax expression,
        StatementSyntax containingStatement)
        => containingStatement
            .DescendantNodes(node => node.SpanStart < expression.SpanStart &&
                                     node is not AnonymousFunctionExpressionSyntax)
            .Any(node => node.Span.End <= expression.SpanStart && MayHaveSideEffects(node));

    private static bool MayHaveSideEffects(SyntaxNode node)
        => node switch
        {
            // nameof(...) is evaluated at compile time
            InvocationExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.ValueText: "nameof" } } => false,
            InvocationExpressionSyntax or
                BaseObjectCreationExpressionSyntax or
                AssignmentExpressionSyntax or
                AwaitExpressionSyntax => true,
            _ => node.IsKind(SyntaxKind.PreIncrementExpression) ||
                 node.IsKind(SyntaxKind.PreDecrementExpression) ||
                 node.IsKind(SyntaxKind.PostIncrementExpression) ||
                 node.IsKind(SyntaxKind.PostDecrementExpression),
        };

    private static bool UsesVariableDeclaredInStatement(
        ExpressionSyntax expression,
        StatementSyntax containingStatement,
        SemanticModel semanticModel,
        CancellationToken cancellationToken)
    {
        foreach (var identifier in expression.DescendantNodesAndSelf().OfType<IdentifierNameSyntax>())
        {
            var symbol = semanticModel.GetSymbolInfo(identifier, cancellationToken).Symbol;
            if (symbol is not (ILocalSymbol or IParameterSymbol or IRangeVariableSymbol))
            {
                continue;
            }

            if (symbol.DeclaringSyntaxReferences.Any(reference =>
                    reference.SyntaxTree == containingStatement.SyntaxTree &&
                    containingStatement.Span.Contains(reference.Span) &&
                    !expression.Span.Contains(reference.Span)))
            {
                return true;
            }
        }

        return false;
    }

    private static async Task<Document> ExtractToVariableAsync(
        Document document,
        ExpressionSyntax expression,
        CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        if (root is null)
        {
            return document;
        }

        // Find the containing statement where we'll insert the variable declaration
        var containingStatement = expression.FirstAncestorOrSelf<StatementSyntax>();
        if (containingStatement is null)
        {
            return document;
        }

        // Get semantic model to generate unique variable name
        var semanticModel = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);

        // Generate a unique variable name
        var variableName = GenerateUniqueVariableName(expression, containingStatement, root, semanticModel);

        // Detect line ending from document
        var endOfLine = DetectEndOfLine(root);

        // The declaration takes over the leading trivia of the statement (blank lines, comments and indentation),
        // and the statement keeps only its indentation, so the declaration and the statement stay together
        var leadingTrivia = containingStatement.GetLeadingTrivia();
        var indentation = GetIndentation(containingStatement, leadingTrivia);

        // Create the variable declaration: var variableName = <expression>;
        var valueAnnotation = new SyntaxAnnotation();
        var variableDeclaration = CreateVariableDeclaration(variableName, expression, valueAnnotation)
            .WithLeadingTrivia(leadingTrivia)
            .WithTrailingTrivia(endOfLine);

        // Create the identifier to replace the method chain
        var identifierReplacement = SyntaxFactory.IdentifierName(variableName)
            .WithTriviaFrom(expression);

        var newStatement = containingStatement
            .ReplaceNode(expression, identifierReplacement)
            .WithLeadingTrivia(indentation.Length > 0 ? SyntaxFactory.TriviaList(SyntaxFactory.Whitespace(indentation)) : SyntaxFactory.TriviaList());

        // Insert the variable declaration before the containing statement
        var newRoot = containingStatement.Parent is GlobalStatementSyntax globalStatement
            ? root.ReplaceNode(globalStatement, [SyntaxFactory.GlobalStatement(variableDeclaration), globalStatement.WithStatement(newStatement)])
            : root.ReplaceNode(containingStatement, [variableDeclaration, newStatement]);

        // Place the extracted method chain on separate lines when ATC203 requires it,
        // so the new variable declaration is not reported by ATC203
        return await MethodChainSeparationCodeFixProvider
            .FormatReportedMethodChainsAsync(document.WithSyntaxRoot(newRoot), valueAnnotation, cancellationToken)
            .ConfigureAwait(false);
    }

    private static LocalDeclarationStatementSyntax CreateVariableDeclaration(
        string variableName,
        ExpressionSyntax expression,
        SyntaxAnnotation valueAnnotation)
        => SyntaxFactory.LocalDeclarationStatement(
                SyntaxFactory.VariableDeclaration(
                        SyntaxFactory.IdentifierName(
                            SyntaxFactory.Identifier(SyntaxFactory.TriviaList(), "var", SyntaxFactory.TriviaList(SyntaxFactory.Space))))
                    .WithVariables(
                        SyntaxFactory.SingletonSeparatedList(
                            SyntaxFactory.VariableDeclarator(
                                    SyntaxFactory.Identifier(SyntaxFactory.TriviaList(), variableName, SyntaxFactory.TriviaList(SyntaxFactory.Space)))
                                .WithInitializer(
                                    SyntaxFactory.EqualsValueClause(
                                        SyntaxFactory.Token(SyntaxFactory.TriviaList(), SyntaxKind.EqualsToken, SyntaxFactory.TriviaList(SyntaxFactory.Space)),
                                        expression.WithoutTrivia().WithAdditionalAnnotations(valueAnnotation))))))
            .WithSemicolonToken(SyntaxFactory.Token(SyntaxFactory.TriviaList(), SyntaxKind.SemicolonToken, SyntaxFactory.TriviaList()));

    private static string GenerateUniqueVariableName(
        ExpressionSyntax expression,
        StatementSyntax containingStatement,
        SyntaxNode root,
        SemanticModel? semanticModel)
    {
        // Try to derive a meaningful name from the expression
        var baseName = DeriveVariableName(expression);

        // Avoid all names used in the containing member (or the whole file for top-level statements),
        // so the new local neither conflicts with nor shadows a local, parameter, or member
        var member = containingStatement.FirstAncestorOrSelf<MemberDeclarationSyntax>();
        var scope = member is null or GlobalStatementSyntax
            ? root
            : member;

        var existingNames = new HashSet<string>(
            scope
                .DescendantTokens()
                .Where(token => token.IsKind(SyntaxKind.IdentifierToken))
                .Select(token => token.ValueText),
            StringComparer.Ordinal);

        // Make sure the name is unique
        var uniqueName = baseName;
        var counter = 1;
        while (existingNames.Contains(uniqueName) ||
               IsNameInScope(semanticModel, containingStatement.SpanStart, uniqueName))
        {
            uniqueName = $"{baseName}{counter}";
            counter++;
        }

        return uniqueName;
    }

    private static bool IsNameInScope(
        SemanticModel? semanticModel,
        int position,
        string name)
        => semanticModel is not null &&
           !semanticModel.LookupSymbols(position, name: name).IsEmpty;

    private static string DeriveVariableName(ExpressionSyntax expression)
    {
        // Try to get a meaningful name from the last method in the chain
        var methodName = GetLastMethodName(expression);

        // Common transformations for readable names
        return methodName switch
        {
            "ToString" => "stringValue",
            "ToLower" or "ToLowerInvariant" => "lowerCaseValue",
            "ToUpper" or "ToUpperInvariant" => "upperCaseValue",
            "Trim" or "TrimStart" or "TrimEnd" => "trimmedValue",
            "Replace" => "replacedValue",
            "Substring" => "substringValue",
            "Format" => "formattedValue",
            "First" or "FirstOrDefault" => "firstItem",
            "Last" or "LastOrDefault" => "lastItem",
            "Single" or "SingleOrDefault" => "singleItem",
            "Count" => "itemCount",
            "Sum" => "totalSum",
            "Average" => "averageValue",
            "Max" => "maxValue",
            "Min" => "minValue",
            _ => "formattedValue",
        };
    }

    private static string? GetLastMethodName(ExpressionSyntax expression)
        => expression switch
        {
            InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax memberAccess } => memberAccess.Name.Identifier.Text,
            InvocationExpressionSyntax { Expression: MemberBindingExpressionSyntax memberBinding } => memberBinding.Name.Identifier.Text,
            ConditionalAccessExpressionSyntax conditionalAccess => GetLastMethodName(conditionalAccess.WhenNotNull),
            _ => null,
        };

    private static string GetIndentation(
        SyntaxNode node,
        SyntaxTriviaList leadingTrivia)
    {
        // The whitespace directly in front of the node
        var indentation = string.Concat(
            leadingTrivia
                .Reverse()
                .TakeWhile(t => t.IsKind(SyntaxKind.WhitespaceTrivia))
                .Select(t => t.ToString())
                .Reverse());

        if (indentation.Length > 0)
        {
            return indentation;
        }

        // If no whitespace found in leading trivia, use the leading whitespace of the line
        var lineText = node.SyntaxTree.GetText().Lines.GetLineFromPosition(node.SpanStart).ToString();
        var length = 0;
        while (length < lineText.Length &&
               (lineText[length] == ' ' || lineText[length] == '\t'))
        {
            length++;
        }

        return lineText.Substring(0, length);
    }

    private static SyntaxTrivia DetectEndOfLine(SyntaxNode root)
    {
        var sourceText = root.SyntaxTree.GetText();
        foreach (var line in sourceText.Lines)
        {
            if (line.EndIncludingLineBreak > line.End)
            {
                var lineBreakText = sourceText.ToString(
                    new Microsoft.CodeAnalysis.Text.TextSpan(
                        line.End,
                        line.EndIncludingLineBreak - line.End));
                return lineBreakText == "\r\n"
                    ? SyntaxFactory.CarriageReturnLineFeed
                    : SyntaxFactory.LineFeed;
            }
        }

        return SyntaxFactory.LineFeed;
    }
}