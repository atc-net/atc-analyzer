namespace Atc.Analyzer.Rules.Style.Internal;

/// <summary>
/// Checks and builds the text of XML documentation comments.
/// </summary>
internal static class DocumentationCommentText
{
    /// <summary>
    /// The top-level XML documentation tags that make a comment count as documentation,
    /// including the tags that documentation tools such as Sandcastle and DocFX read.
    /// <c>content</c> is the summary of a part of a partial type, as StyleCop reads it (SA1605).
    /// Inline tags such as <c>see</c>, <c>c</c> or <c>paramref</c> are not included.
    /// </summary>
    internal static readonly ImmutableHashSet<string> BlockLevelTags = ImmutableHashSet.Create(
        StringComparer.Ordinal,
        "summary",
        "content",
        "remarks",
        "returns",
        "value",
        "param",
        "typeparam",
        "exception",
        "example",
        "inheritdoc",
        "include",
        "seealso",
        "permission",
        "overloads",
        "exclude",
        "threadsafety",
        "preliminary",
        "event");

    private const string DocumentationCommentPrefix = "///";

    private static readonly CSharpParseOptions DocumentationParseOptions = new(documentationMode: DocumentationMode.Parse);

    // The top-level tags that hold or replace the summary of a member
    private static readonly ImmutableHashSet<string> SummaryTags = ImmutableHashSet.Create(
        StringComparer.Ordinal,
        "summary",
        "content",
        "inheritdoc",
        "include");

    /// <summary>
    /// Determines whether documentation comment lines contain a top-level block-level tag.
    /// </summary>
    /// <param name="documentationLines">The text of each line after its <c>///</c>.</param>
    /// <returns><c>true</c> if a top-level element is one of <see cref="BlockLevelTags"/>; otherwise, <c>false</c>.</returns>
    /// <remarks>
    /// The lines are parsed as a documentation comment, the same way the compiler parses them, so text such as
    /// <c>List&lt;int&gt;</c> is read as an unknown element and does not count.
    /// </remarks>
    internal static bool HasBlockLevelTag(IEnumerable<string> documentationLines)
        => ParseTopLevelNodes(documentationLines).Any(IsBlockLevelElement);

    /// <summary>
    /// Determines whether documentation content is well-formed XML.
    /// </summary>
    /// <param name="content">The documentation content, without the <c>///</c> prefixes.</param>
    /// <returns><c>true</c> if the content parses as the content of an XML element; otherwise, <c>false</c>.</returns>
    internal static bool IsWellFormedXml(string content)
    {
        try
        {
            _ = XElement.Parse("<doc>" + content + "</doc>");
            return true;
        }
        catch (XmlException)
        {
            return false;
        }
    }

    /// <summary>
    /// Escapes the characters that are not allowed as text in XML.
    /// </summary>
    /// <param name="text">The text to escape.</param>
    /// <returns>The text with <c>&amp;</c>, <c>&lt;</c> and <c>&gt;</c> escaped.</returns>
    internal static string EscapeXml(string text)
    {
        var builder = new StringBuilder(text.Length);
        foreach (var character in text)
        {
            switch (character)
            {
                case '&':
                    builder.Append("&amp;");
                    break;
                case '<':
                    builder.Append("&lt;");
                    break;
                case '>':
                    builder.Append("&gt;");
                    break;
                default:
                    builder.Append(character);
                    break;
            }
        }

        return builder.ToString();
    }

    /// <summary>
    /// Builds the XML documentation comment that replaces a block of plain <c>//</c> comment lines.
    /// </summary>
    /// <param name="block">The plain comment block.</param>
    /// <param name="endOfLine">The end-of-line of the document.</param>
    /// <returns>
    /// The text that replaces <see cref="CommentBlock.SpanWithIndentation"/>, indented like the member.
    /// Text that is not well-formed XML is escaped and wrapped in <c>&lt;summary&gt;</c>.
    /// Well-formed XML is kept: lines that already have a summary only get a <c>///</c> prefix,
    /// otherwise the text above the first block-level tag, such as <c>&lt;returns&gt;</c>, is wrapped in <c>&lt;summary&gt;</c>.
    /// </returns>
    internal static string BuildFromPlainComment(
        CommentBlock block,
        string endOfLine)
        => block.MemberIndentation + string.Join(
            endOfLine + block.MemberIndentation,
            BuildDocumentationLines(block.Lines));

    /// <summary>
    /// Builds the XML documentation comment that replaces <c>///</c> comments without XML tags.
    /// </summary>
    /// <param name="blocks">The documentation comment blocks of the member, in source order.</param>
    /// <param name="text">The source text of the document.</param>
    /// <param name="endOfLine">The end-of-line of the document.</param>
    /// <returns>
    /// The text that replaces the span from the first block to the last: the lines of every block unchanged,
    /// without the blank lines between the blocks, wrapped in one <c>&lt;summary&gt;</c>;
    /// or <c>null</c> when the content is not well-formed XML, because wrapping it would not give valid documentation.
    /// </returns>
    internal static string? BuildFromDocumentationComment(
        ImmutableArray<CommentBlock> blocks,
        SourceText text,
        string endOfLine)
    {
        if (!IsWellFormedXml(string.Join("\n", blocks.SelectMany(block => block.Lines))))
        {
            return null;
        }

        var separator = endOfLine + blocks[0].Indentation;
        var blockTexts = blocks.Select(block => text.ToString(block.Span));

        return "/// <summary>" + separator + string.Join(separator, blockTexts) + separator + "/// </summary>";
    }

    /// <summary>
    /// Replaces a span of a document with new text.
    /// </summary>
    /// <param name="document">The document.</param>
    /// <param name="span">The span to replace.</param>
    /// <param name="newText">The new text.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed document.</returns>
    internal static async Task<Document> ReplaceSpanAsync(
        Document document,
        TextSpan span,
        string newText,
        CancellationToken cancellationToken)
    {
        var text = await document
            .GetTextAsync(cancellationToken)
            .ConfigureAwait(false);

        return document.WithText(text.WithChanges(new TextChange(span, newText)));
    }

    // The top-level XML nodes of documentation comment lines, parsed the same way the compiler parses them
    private static ImmutableArray<XmlNodeSyntax> ParseTopLevelNodes(IEnumerable<string> documentationLines)
    {
        var builder = new StringBuilder();
        foreach (var line in documentationLines)
        {
            builder
                .Append(DocumentationCommentPrefix)
                .Append(line)
                .Append('\n');
        }

        builder.Append("class C { }");

        var root = CSharpSyntaxTree
            .ParseText(builder.ToString(), DocumentationParseOptions)
            .GetRoot();

        return root
            .GetFirstToken()
            .LeadingTrivia
            .Select(trivia => trivia.GetStructure())
            .OfType<DocumentationCommentTriviaSyntax>()
            .SelectMany(documentation => documentation.Content)
            .ToImmutableArray();
    }

    private static IEnumerable<string> BuildDocumentationLines(ImmutableArray<string> lines)
    {
        // Text such as "List<int>" or a bare "&" is not XML, so it is escaped
        if (!IsWellFormedXml(string.Join("\n", lines)))
        {
            return WrapInSummary(lines.Select(line => ToSummaryLine(line, escape: true)));
        }

        var blockLevelElements = ParseTopLevelNodes(lines)
            .Where(IsBlockLevelElement)
            .ToList();

        // The line of the first block-level tag; each line was parsed as one line of the documentation comment
        var firstTagLine = blockLevelElements.Count == 0
            ? lines.Length
            : blockLevelElements[0].SyntaxTree.GetLineSpan(blockLevelElements[0].Span).StartLinePosition.Line;

        var summaryLines = lines
            .Take(firstTagLine)
            .ToList();

        if (blockLevelElements.Any(element => GetElementName(element) is { } name && SummaryTags.Contains(name)) ||
            summaryLines.All(string.IsNullOrWhiteSpace))
        {
            return lines.Select(line => DocumentationCommentPrefix + line);
        }

        return WrapInSummary(summaryLines.Select(line => ToSummaryLine(line, escape: false)))
            .Concat(lines
                .Skip(firstTagLine)
                .Select(line => DocumentationCommentPrefix + line));
    }

    private static string? GetElementName(XmlNodeSyntax node)
        => node switch
        {
            XmlElementSyntax element => element.StartTag.Name.LocalName.ValueText,
            XmlEmptyElementSyntax emptyElement => emptyElement.Name.LocalName.ValueText,
            _ => null,
        };

    private static bool IsBlockLevelElement(XmlNodeSyntax node)
        => GetElementName(node) is { } name &&
           BlockLevelTags.Contains(name);

    private static string ToSummaryLine(
        string line,
        bool escape)
    {
        var text = line.StartsWith(" ", StringComparison.Ordinal)
            ? line.Substring(1)
            : line;

        text = text.TrimEnd();
        if (escape)
        {
            text = EscapeXml(text);
        }

        return text.Length == 0
            ? DocumentationCommentPrefix
            : DocumentationCommentPrefix + " " + text;
    }

    private static IEnumerable<string> WrapInSummary(IEnumerable<string> lines)
    {
        yield return "/// <summary>";

        foreach (var line in lines)
        {
            yield return line;
        }

        yield return "/// </summary>";
    }
}