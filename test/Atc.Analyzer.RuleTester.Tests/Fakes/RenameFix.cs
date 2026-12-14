namespace Atc.Analyzer.RuleTester.Tests.Fakes;

/// <summary>
/// Renames "Bad..." to "Good...".
/// </summary>
internal sealed class RenameFix : FakeFixProvider
{
    protected override CodeAction CreateAction(
        Document document,
        SyntaxToken identifier)
        => DocumentAction(async cancellationToken =>
        {
            var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
            var renamed = SyntaxFactory.Identifier(identifier.LeadingTrivia, GoodName(identifier), identifier.TrailingTrivia);
            return root is null
                ? document
                : document.WithSyntaxRoot(root.ReplaceToken(identifier, renamed));
        });
}