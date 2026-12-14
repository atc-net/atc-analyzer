namespace Atc.Analyzer.Rules.Style;

/// <summary>
/// Code fix provider that converts a plain <c>//</c> comment above a member into an XML documentation comment.
/// </summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(UseXmlDocumentationCommentCodeFixProvider))]
[Shared]
public sealed class UseXmlDocumentationCommentCodeFixProvider : CodeFixProvider
{
    private const string Title = "Convert to XML documentation comment";

    public override ImmutableArray<string> FixableDiagnosticIds
        => [RuleIdentifierConstants.Style.UseXmlDocumentationComment];

    public override FixAllProvider GetFixAllProvider()
        => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var root = await context.Document
            .GetSyntaxRootAsync(context.CancellationToken)
            .ConfigureAwait(false);

        if (root is null)
        {
            return;
        }

        var diagnostic = context.Diagnostics.First();
        var diagnosticSpan = diagnostic.Location.SourceSpan;

        // The diagnostic is reported on the comment block in the leading trivia of the member
        var member = DocumentableMember.FindByCommentPosition(root, diagnosticSpan.Start);
        if (member is null)
        {
            return;
        }

        var block = MemberCommentScanner.FindPlainCommentBlock(member.GetLeadingTrivia());
        if (block is null ||
            block.Span != diagnosticSpan)
        {
            return;
        }

        var newText = DocumentationCommentText.BuildFromPlainComment(
            block,
            root.SyntaxTree.GetEndOfLineTrivia().ToFullString());

        context.RegisterCodeFix(
            CodeAction.Create(
                title: Title,
                createChangedDocument: c => DocumentationCommentText.ReplaceSpanAsync(
                    context.Document,
                    block.SpanWithIndentation,
                    newText,
                    c),
                equivalenceKey: nameof(UseXmlDocumentationCommentCodeFixProvider)),
            diagnostic);
    }
}