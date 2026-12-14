namespace Atc.Analyzer.RuleTester.Tests.Fakes;

/// <summary>
/// Renames "Bad..." to "Good..." and documents the class with a param tag for a parameter it does not have (CS1572,
/// which only the semantic model reports).
/// </summary>
internal sealed class WrongParamTagFix : FakeFixProvider
{
    protected override CodeAction CreateAction(
        Document document,
        SyntaxToken identifier)
        => DocumentAction(async cancellationToken =>
        {
            var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
            var lineStart = text.Lines.GetLineFromPosition(identifier.SpanStart).Start;
            return await ChangeTextAsync(
                    document,
                    cancellationToken,
                    new TextChange(new TextSpan(lineStart, 0), "/// <summary>Text.</summary>\n/// <param name=\"nope\">Text.</param>\n"),
                    new TextChange(identifier.Span, GoodName(identifier)))
                .ConfigureAwait(false);
        });
}