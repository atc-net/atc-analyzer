namespace Atc.Analyzer.Rules.Style;

/// <summary>
/// Code fix provider that wraps a <c>///</c> documentation comment without XML tags in <c>&lt;summary&gt;</c>.
/// </summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(DocumentationCommentWithoutTagsCodeFixProvider))]
[Shared]
public sealed class DocumentationCommentWithoutTagsCodeFixProvider : CodeFixProvider
{
    private const string Title = "Wrap documentation in <summary>";

    public override ImmutableArray<string> FixableDiagnosticIds
        => [RuleIdentifierConstants.Style.DocumentationCommentWithoutTags];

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

        // The diagnostic is reported on the documentation comment in the leading trivia of the member
        var member = DocumentableMember.FindByCommentPosition(root, diagnosticSpan.Start);
        if (member is null)
        {
            return;
        }

        var blocks = MemberCommentScanner.FindDocumentationCommentBlocks(member.GetLeadingTrivia());
        if (blocks.IsEmpty ||
            MemberCommentScanner.GetSpan(blocks) != diagnosticSpan)
        {
            return;
        }

        var text = await context.Document
            .GetTextAsync(context.CancellationToken)
            .ConfigureAwait(false);

        // Not offered when the content is not well-formed XML, such as "List<int>" or a bare "&"
        var newText = DocumentationCommentText.BuildFromDocumentationComment(
            blocks,
            text,
            root.SyntaxTree.GetEndOfLineTrivia().ToFullString());

        if (newText is null)
        {
            return;
        }

        context.RegisterCodeFix(
            CodeAction.Create(
                title: Title,
                createChangedDocument: c => DocumentationCommentText.ReplaceSpanAsync(
                    context.Document,
                    diagnosticSpan,
                    newText,
                    c),
                equivalenceKey: nameof(DocumentationCommentWithoutTagsCodeFixProvider)),
            diagnostic);
    }
}