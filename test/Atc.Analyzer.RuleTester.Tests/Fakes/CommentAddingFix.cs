namespace Atc.Analyzer.RuleTester.Tests.Fakes;

/// <summary>
/// Renames the class and inserts the comment "// Gets the name." above it, which ATC240 reports.
/// </summary>
internal sealed class CommentAddingFix : FakeFixProvider
{
    protected override CodeAction CreateAction(
        Document document,
        SyntaxToken identifier)
        => DocumentAction(async cancellationToken =>
        {
            var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
            var classStart = identifier.Parent?.SpanStart ?? identifier.SpanStart;
            var lineStart = text.Lines.GetLineFromPosition(classStart).Start;

            return await ChangeTextAsync(
                    document,
                    cancellationToken,
                    new TextChange(new TextSpan(lineStart, 0), "// Gets the name.\n"),
                    new TextChange(identifier.Span, GoodName(identifier)))
                .ConfigureAwait(false);
        });
}