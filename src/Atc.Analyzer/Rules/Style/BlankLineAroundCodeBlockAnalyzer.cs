namespace Atc.Analyzer.Rules.Style;

/// <summary>
/// Analyzer that enforces a blank line between a code block (if, try, while, ...) and
/// an adjacent non-block statement.
/// </summary>
/// <remarks>
/// Pairs where both statements are code blocks are handled by ATC230
/// (<see cref="BlankLineBetweenCodeBlocksAnalyzer"/>), so this analyzer only checks mixed pairs.
/// </remarks>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class BlankLineAroundCodeBlockAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = new(
        RuleIdentifierConstants.Style.BlankLineAroundCodeBlock,
        title: "Require a blank line before and after a code block",
        messageFormat: "{0}",
        RuleCategoryConstants.Style,
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "A code block (if, for, foreach, while, do, switch, try, using, lock, fixed, checked) should be separated from a preceding or following statement by a blank line.",
        helpLinkUri: RuleIdentifierHelper.GetHelpUri(RuleIdentifierConstants.Style.BlankLineAroundCodeBlock));

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics
        => [Rule];

    public override void Initialize(AnalysisContext context)
    {
        if (context is null)
        {
            throw new ArgumentNullException(nameof(context));
        }

        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();

        context.RegisterSyntaxNodeAction(AnalyzeBlock, SyntaxKind.Block);
        context.RegisterSyntaxNodeAction(AnalyzeSwitchSection, SyntaxKind.SwitchSection);
    }

    /// <summary>
    /// Determines whether the statement is a code block: a control statement with braces.
    /// A control statement without braces, such as the guard clause <c>if (x) return;</c>,
    /// is an ordinary statement. Shared with ATC230
    /// (<see cref="BlankLineBetweenCodeBlocksAnalyzer"/>) so the two rules never report the same pair.
    /// </summary>
    /// <param name="statement">The statement to check.</param>
    /// <returns><c>true</c> if the statement is a code block; otherwise, <c>false</c>.</returns>
    internal static bool IsCodeBlockStatement(StatementSyntax statement)
        => statement switch
        {
            SwitchStatementSyntax or TryStatementSyntax or CheckedStatementSyntax => true,
            IfStatementSyntax ifStatement => HasBracedBody(ifStatement.Statement) ||
                                             (ifStatement.Else is not null && HasBracedBody(ifStatement.Else.Statement)),
            ForStatementSyntax forStatement => HasBracedBody(forStatement.Statement),
            CommonForEachStatementSyntax forEachStatement => HasBracedBody(forEachStatement.Statement),
            WhileStatementSyntax whileStatement => HasBracedBody(whileStatement.Statement),
            DoStatementSyntax doStatement => HasBracedBody(doStatement.Statement),
            UsingStatementSyntax usingStatement => HasBracedBody(usingStatement.Statement),
            LockStatementSyntax lockStatement => HasBracedBody(lockStatement.Statement),
            FixedStatementSyntax fixedStatement => HasBracedBody(fixedStatement.Statement),
            _ => false,
        };

    /// <summary>
    /// Gets the line where the statement effectively starts: the line of the first comment,
    /// directive or other non-whitespace trivia directly above it, or else the statement itself.
    /// Closing directives (<c>#endif</c>, <c>#endregion</c>, ...) belong to the code above,
    /// so only the trivia after the last of them is considered.
    /// Shared with ATC230 (<see cref="BlankLineBetweenCodeBlocksAnalyzer"/>).
    /// </summary>
    /// <param name="statement">The statement to check.</param>
    /// <returns>The zero-based line number.</returns>
    internal static int GetEffectiveStartLine(StatementSyntax statement)
    {
        // A comment or opening directive directly above the statement belongs to it,
        // so the blank line must come before that trivia.
        var leadingTrivia = statement.GetLeadingTrivia();
        var contentStart = GetOwnContentStart(leadingTrivia);
        if (contentStart < leadingTrivia.Count)
        {
            return leadingTrivia[contentStart]
                .GetLocation()
                .GetLineSpan()
                .StartLinePosition
                .Line;
        }

        return statement
            .GetLocation()
            .GetLineSpan()
            .StartLinePosition
            .Line;
    }

    /// <summary>
    /// Counts the blank lines above the statement: between the code above and the statement's own
    /// comments and opening directives. Blank lines before or between closing directives
    /// (<c>#endif</c>, <c>#endregion</c>, ...) count; blank lines inside inactive code, or between
    /// the statement's own comments and the statement, do not.
    /// Shared with ATC230 (<see cref="BlankLineBetweenCodeBlocksAnalyzer"/>).
    /// </summary>
    /// <param name="statement">The statement to check.</param>
    /// <returns>The number of blank lines.</returns>
    internal static int CountBlankLinesAbove(StatementSyntax statement)
    {
        var leadingTrivia = statement.GetLeadingTrivia();
        var contentStart = GetOwnContentStart(leadingTrivia);
        var count = 0;
        var atLineStart = true;

        for (var i = 0; i < contentStart; i++)
        {
            var trivia = leadingTrivia[i];
            if (trivia.IsKind(SyntaxKind.EndOfLineTrivia))
            {
                if (atLineStart)
                {
                    count++;
                }

                atLineStart = true;
            }
            else if (!trivia.IsKind(SyntaxKind.WhitespaceTrivia))
            {
                atLineStart = EndsLine(trivia);
            }
        }

        return count;
    }

    /// <summary>
    /// Rewrites the statement's leading trivia so there is exactly one blank line above it.
    /// The blank line goes after any closing directives (<c>#endif</c>, <c>#endregion</c>, ...), which belong
    /// to the code above, and before the statement's own comments and opening directives.
    /// Other blank lines in that range are removed; comments, directives and inactive code are kept as written.
    /// Shared with the ATC230 and ATC231 code fixes.
    /// </summary>
    /// <param name="leadingTrivia">The leading trivia of the statement.</param>
    /// <param name="endOfLine">The end-of-line trivia to use.</param>
    /// <returns>The new leading trivia.</returns>
    internal static SyntaxTriviaList WithSingleBlankLineAbove(
        SyntaxTriviaList leadingTrivia,
        SyntaxTrivia endOfLine)
    {
        var ownStart = GetOwnLeadingTriviaStart(leadingTrivia);
        var contentStart = GetOwnContentStart(leadingTrivia);
        var result = new List<SyntaxTrivia>(leadingTrivia.Count + 1);
        var pendingWhitespace = new List<SyntaxTrivia>();
        var atLineStart = true;

        for (var i = 0; i < leadingTrivia.Count; i++)
        {
            if (i == ownStart)
            {
                result.Add(endOfLine);
            }

            var trivia = leadingTrivia[i];
            if (i >= contentStart)
            {
                result.AddRange(pendingWhitespace);
                pendingWhitespace.Clear();
                result.Add(trivia);
            }
            else if (trivia.IsKind(SyntaxKind.WhitespaceTrivia))
            {
                pendingWhitespace.Add(trivia);
            }
            else if (trivia.IsKind(SyntaxKind.EndOfLineTrivia) && atLineStart)
            {
                // A blank line: drop it together with its whitespace
                pendingWhitespace.Clear();
            }
            else
            {
                result.AddRange(pendingWhitespace);
                pendingWhitespace.Clear();
                result.Add(trivia);
                atLineStart = trivia.IsKind(SyntaxKind.EndOfLineTrivia) || EndsLine(trivia);
            }
        }

        if (ownStart == leadingTrivia.Count)
        {
            result.Add(endOfLine);
        }

        result.AddRange(pendingWhitespace);
        return SyntaxFactory.TriviaList(result);
    }

    /// <summary>
    /// Gets the index in the leading trivia where the statement's own trivia starts: just after the last
    /// closing directive (<c>#endif</c>, <c>#else</c>, <c>#elif</c>, <c>#endregion</c>,
    /// <c>#pragma warning restore</c>, <c>#nullable restore</c>) whose opening directive is above the previous
    /// statement, so it belongs to the code above. A directive pair that is entirely between the two statements,
    /// such as an inactive <c>#if</c> ... <c>#endif</c> group, belongs to the statement below.
    /// </summary>
    /// <param name="leadingTrivia">The leading trivia of the statement.</param>
    /// <returns>The index, or 0 when there is no such closing directive.</returns>
    private static int GetOwnLeadingTriviaStart(SyntaxTriviaList leadingTrivia)
    {
        var start = 0;
        var openDirectives = new Stack<SyntaxKind>();

        for (var i = 0; i < leadingTrivia.Count; i++)
        {
            var trivia = leadingTrivia[i];
            var opening = GetOpeningDirectiveKind(trivia);
            if (opening is not null)
            {
                openDirectives.Push(opening.Value);
                continue;
            }

            var closing = GetClosingDirectiveKind(trivia);
            if (closing is null)
            {
                continue;
            }

            if (openDirectives.Count > 0 && openDirectives.Peek() == closing.Value)
            {
                // Closes a directive opened between the two statements (#else/#elif keep the #if open)
                if (!trivia.IsKind(SyntaxKind.ElseDirectiveTrivia) &&
                    !trivia.IsKind(SyntaxKind.ElifDirectiveTrivia))
                {
                    openDirectives.Pop();
                }

                continue;
            }

            // Closes a directive opened above the previous statement
            start = i + 1;
            openDirectives.Clear();
        }

        return start;
    }

    /// <summary>
    /// Gets the kind of the opening directive (<c>#if</c>, <c>#region</c>, <c>#pragma warning disable</c>,
    /// <c>#nullable</c> other than restore), or <c>null</c>.
    /// </summary>
    private static SyntaxKind? GetOpeningDirectiveKind(SyntaxTrivia trivia)
        => trivia.Kind() switch
        {
            SyntaxKind.IfDirectiveTrivia => SyntaxKind.IfDirectiveTrivia,
            SyntaxKind.RegionDirectiveTrivia => SyntaxKind.RegionDirectiveTrivia,
            SyntaxKind.PragmaWarningDirectiveTrivia when !IsRestore(trivia) => SyntaxKind.PragmaWarningDirectiveTrivia,
            SyntaxKind.NullableDirectiveTrivia when !IsRestore(trivia) => SyntaxKind.NullableDirectiveTrivia,
            _ => null,
        };

    /// <summary>
    /// Gets the kind of the opening directive that the closing directive (<c>#endif</c>, <c>#else</c>, <c>#elif</c>,
    /// <c>#endregion</c>, <c>#pragma warning restore</c>, <c>#nullable restore</c>) belongs to, or <c>null</c>.
    /// </summary>
    private static SyntaxKind? GetClosingDirectiveKind(SyntaxTrivia trivia)
        => trivia.Kind() switch
        {
            SyntaxKind.EndIfDirectiveTrivia or
                SyntaxKind.ElseDirectiveTrivia or
                SyntaxKind.ElifDirectiveTrivia => SyntaxKind.IfDirectiveTrivia,
            SyntaxKind.EndRegionDirectiveTrivia => SyntaxKind.RegionDirectiveTrivia,
            SyntaxKind.PragmaWarningDirectiveTrivia when IsRestore(trivia) => SyntaxKind.PragmaWarningDirectiveTrivia,
            SyntaxKind.NullableDirectiveTrivia when IsRestore(trivia) => SyntaxKind.NullableDirectiveTrivia,
            _ => null,
        };

    private static bool IsRestore(SyntaxTrivia trivia)
        => trivia.GetStructure() switch
        {
            PragmaWarningDirectiveTriviaSyntax pragma => pragma.DisableOrRestoreKeyword.IsKind(SyntaxKind.RestoreKeyword),
            NullableDirectiveTriviaSyntax nullable => nullable.SettingToken.IsKind(SyntaxKind.RestoreKeyword),
            _ => false,
        };

    /// <summary>
    /// Gets the index of the statement's first own comment or directive, or the count when there is none.
    /// </summary>
    private static int GetOwnContentStart(SyntaxTriviaList leadingTrivia)
    {
        var index = GetOwnLeadingTriviaStart(leadingTrivia);
        while (index < leadingTrivia.Count &&
               (leadingTrivia[index].IsKind(SyntaxKind.WhitespaceTrivia) ||
                leadingTrivia[index].IsKind(SyntaxKind.EndOfLineTrivia)))
        {
            index++;
        }

        return index;
    }

    /// <summary>
    /// Directives and inactive code include their line break, so the next trivia starts a new line.
    /// </summary>
    private static bool EndsLine(SyntaxTrivia trivia)
        => trivia
            .ToFullString()
            .EndsWith("\n", StringComparison.Ordinal);

    /// <summary>
    /// A body has braces when it is a { } block, or a nested code block with braces,
    /// such as stacked <c>using (a) using (b) { }</c> or <c>else if (x) { }</c>.
    /// </summary>
    private static bool HasBracedBody(StatementSyntax body)
        => body is BlockSyntax || IsCodeBlockStatement(body);

    private static void AnalyzeBlock(SyntaxNodeAnalysisContext context)
        => AnalyzeStatements(context, ((BlockSyntax)context.Node).Statements);

    private static void AnalyzeSwitchSection(SyntaxNodeAnalysisContext context)
        => AnalyzeStatements(context, ((SwitchSectionSyntax)context.Node).Statements);

    private static void AnalyzeStatements(
        SyntaxNodeAnalysisContext context,
        SyntaxList<StatementSyntax> statements)
    {
        if (statements.Count < 2 ||
            context.Node.SyntaxTree.IsAutoGeneratedFile())
        {
            return;
        }

        for (var i = 0; i < statements.Count - 1; i++)
        {
            var first = statements[i];
            var second = statements[i + 1];

            var isFirstCodeBlock = IsCodeBlockStatement(first);
            var isSecondCodeBlock = IsCodeBlockStatement(second);

            // Block -> block is ATC230; statement -> statement is not relevant.
            if (isFirstCodeBlock == isSecondCodeBlock)
            {
                continue;
            }

            var firstEndLine = first
                .GetLocation()
                .GetLineSpan()
                .EndLinePosition
                .Line;

            // Same line (e.g. "x = 1; if (a) { }") is a different formatting concern and is ignored.
            if (GetEffectiveStartLine(second) <= firstEndLine)
            {
                continue;
            }

            if (CountBlankLinesAbove(second) > 0)
            {
                continue;
            }

            // A variable set on the line just above and used in the block's header belongs with the block,
            // e.g. "var user = GetUser();" followed by "if (user is null)"
            if (isSecondCodeBlock && IsSetupForBlock(first, second))
            {
                continue;
            }

            var message = isSecondCodeBlock
                ? $"Add a blank line before the '{GetKeyword(second)}' block"
                : $"Add a blank line after the '{GetKeyword(first)}' block";

            context.ReportDiagnostic(
                Diagnostic.Create(
                    Rule,
                    second.GetLocation(),
                    message));
        }
    }

    /// <summary>
    /// Determines whether the statement sets a variable (declaration, assignment or deconstruction)
    /// that the header of the code block uses, with no comment or directive between them.
    /// </summary>
    private static bool IsSetupForBlock(
        StatementSyntax statement,
        StatementSyntax codeBlock)
    {
        if (codeBlock.GetLeadingTrivia().Any(t => !t.IsKind(SyntaxKind.WhitespaceTrivia) && !t.IsKind(SyntaxKind.EndOfLineTrivia)))
        {
            return false;
        }

        var names = GetAssignedNames(statement);
        if (names.Count == 0)
        {
            return false;
        }

        return GetHeaderNodes(codeBlock)
            .SelectMany(node => node.DescendantNodesAndSelf())
            .OfType<IdentifierNameSyntax>()
            .Any(identifier => names.Contains(identifier.Identifier.ValueText) && IsVariableReference(identifier));
    }

    private static HashSet<string> GetAssignedNames(StatementSyntax statement)
    {
        var names = new HashSet<string>(StringComparer.Ordinal);
        switch (statement)
        {
            case LocalDeclarationStatementSyntax localDeclaration:
                foreach (var variable in localDeclaration.Declaration.Variables)
                {
                    names.Add(variable.Identifier.ValueText);
                }

                break;

            case ExpressionStatementSyntax { Expression: AssignmentExpressionSyntax assignment }:
                AddAssignedNames(assignment.Left, names);
                break;
        }

        return names;
    }

    private static void AddAssignedNames(
        ExpressionSyntax target,
        HashSet<string> names)
    {
        switch (target)
        {
            case IdentifierNameSyntax identifier:
                names.Add(identifier.Identifier.ValueText);
                break;

            case MemberAccessExpressionSyntax { Expression: ThisExpressionSyntax } memberAccess:
                names.Add(memberAccess.Name.Identifier.ValueText);
                break;

            // Deconstruction: "var (a, b) = ..." or "(a, b) = ..."
            case DeclarationExpressionSyntax or TupleExpressionSyntax:
                foreach (var designation in target.DescendantNodes().OfType<SingleVariableDesignationSyntax>())
                {
                    names.Add(designation.Identifier.ValueText);
                }

                foreach (var argument in target.DescendantNodes().OfType<ArgumentSyntax>())
                {
                    AddAssignedNames(argument.Expression, names);
                }

                break;
        }
    }

    /// <summary>
    /// The parts of a code block that come before its body: the condition, the loop header, the switch expression, ...
    /// A do-while condition comes after the body, and try and checked blocks have no header.
    /// </summary>
    private static IEnumerable<SyntaxNode> GetHeaderNodes(StatementSyntax codeBlock)
        => codeBlock switch
        {
            IfStatementSyntax ifStatement => [ifStatement.Condition],
            WhileStatementSyntax whileStatement => [whileStatement.Condition],
            ForStatementSyntax forStatement => new SyntaxNode?[] { forStatement.Declaration, forStatement.Condition }
                .Concat(forStatement.Initializers)
                .Concat(forStatement.Incrementors)
                .OfType<SyntaxNode>(),
            CommonForEachStatementSyntax forEachStatement => [forEachStatement.Expression],
            SwitchStatementSyntax switchStatement => [switchStatement.Expression],
            UsingStatementSyntax usingStatement => new SyntaxNode?[] { usingStatement.Declaration, usingStatement.Expression }.OfType<SyntaxNode>(),
            LockStatementSyntax lockStatement => [lockStatement.Expression],
            FixedStatementSyntax fixedStatement => [fixedStatement.Declaration],
            _ => [],
        };

    /// <summary>
    /// An identifier refers to a variable unless it is the member name in "other.Name" (but "this.Name" counts).
    /// </summary>
    private static bool IsVariableReference(IdentifierNameSyntax identifier)
        => identifier.Parent is not MemberAccessExpressionSyntax memberAccess ||
           memberAccess.Name != identifier ||
           memberAccess.Expression is ThisExpressionSyntax;

    private static string GetKeyword(StatementSyntax statement)
        => statement switch
        {
            CommonForEachStatementSyntax => "foreach",
            UsingStatementSyntax => "using",
            _ => statement.GetFirstToken().ValueText,
        };
}