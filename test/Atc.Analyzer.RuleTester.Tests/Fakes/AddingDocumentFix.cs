namespace Atc.Analyzer.RuleTester.Tests.Fakes;

/// <summary>
/// Renames the class and adds the document "Added.cs" next to it.
/// </summary>
internal sealed class AddingDocumentFix : FakeFixProvider
{
    public const string AddedText = "namespace N;\n\npublic class Added\n{\n}";

    protected override CodeAction CreateAction(
        Document document,
        SyntaxToken identifier)
        => CodeAction.Create(
            "Fake fix",
            async cancellationToken =>
            {
                var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
                var renamed = document.WithText(text.WithChanges(new TextChange(identifier.Span, GoodName(identifier))));
                var folder = Path.GetDirectoryName(document.FilePath) ?? string.Empty;

                return renamed.Project.Solution.AddDocument(
                    DocumentId.CreateNewId(document.Project.Id),
                    "Added.cs",
                    SourceText.From(AddedText),
                    filePath: Path.Combine(folder, "Added.cs"));
            },
            equivalenceKey: "FakeFix");
}