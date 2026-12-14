namespace Atc.Analyzer.RuleTester.Tests.Engine;

public sealed class TextDiffTests
{
    [Fact]
    public void Build_OneChangedLine_WithTwoContextLines()
    {
        var lines = Build("a\nb\nc\nd\ne\nf\ng", "a\nb\nc\nX\ne\nf\ng");

        lines.Should().Equal(
            Context("b"),
            Context("c"),
            Removed("d"),
            Added("X"),
            Context("e"),
            Context("f"));
    }

    [Fact]
    public void GetChangedSpans_SameText_IsEmpty()
        => TextDiff.GetChangedSpans(SourceText.From("a\nb\n"), SourceText.From("a\nb\n")).Should().BeEmpty();

    [Fact]
    public void GetChangedSpans_TrimsToTheChangedCharacters_AndSkipsRepeatedLines()
    {
        var oldText = SourceText.From("a\nb.Should().Be(1);\nc\nb.Should().Be(1);\n");
        var newText = SourceText.From("a\nb\n    .Should()\n    .Be(1);\nc\nb.Should().Be(1);\n");

        var changes = TextDiff.GetChangedSpans(oldText, newText);

        var (oldSpan, newSpan) = changes.Should().ContainSingle().Subject;
        oldSpan.Start.Should().Be(3);
        oldText.ToString(oldSpan).Should().Be(".Should()");
        newSpan.Start.Should().Be(3);
        newText.ToString(newSpan).Should().Be("\n    .Should()\n    ");
    }

    [Fact]
    public void GetChangedSpans_DeletedLine_IsEmptyNewSpan()
    {
        var changes = TextDiff.GetChangedSpans(SourceText.From("x;\ny;\n"), SourceText.From("y;\n"));

        changes.Should().Equal((new TextSpan(0, 3), new TextSpan(0, 0)));
    }

    [Fact]
    public void GetChangedSpans_TwoInsertedLines_AreTwoChanges()
    {
        var oldText = SourceText.From("{\n    /// Gets it.\n    int P;\n}");
        var newText = SourceText.From("{\n    /// <summary>\n    /// Gets it.\n    /// </summary>\n    int P;\n}");

        var changes = TextDiff.GetChangedSpans(oldText, newText);

        changes.Should().HaveCount(2);
        changes.Select(change => change.OldSpan.IsEmpty).Should().AllBeEquivalentTo(true);
        changes.Select(change => newText.ToString(change.NewSpan))
            .Should().Equal("    /// <summary>\n", "    /// </summary>\n");
    }

    [Fact]
    public void Build_InsertedLine()
    {
        var lines = Build("a\nb", "a\nNEW\nb");

        lines.Should().Equal(Context("a"), Added("NEW"), Context("b"));
    }

    [Fact]
    public void Build_ChangedLines_RemovedBeforeAdded()
    {
        var lines = Build("a\nb\nc\nd", "a\nB\nC\nd");

        lines.Should().Equal(Context("a"), Removed("b"), Removed("c"), Added("B"), Added("C"), Context("d"));
    }

    [Fact]
    public void Build_FarApartChanges_HaveSeparator()
    {
        var oldText = string.Join('\n', Enumerable.Range(0, 20).Select(index => $"L{index}"));
        var newText = oldText.Replace("L1\n", "X1\n", StringComparison.Ordinal).Replace("L18\n", "X18\n", StringComparison.Ordinal);

        var lines = Build(oldText, newText);

        lines.Should().Equal(
            Context("L0"),
            Removed("L1"),
            Added("X1"),
            Context("L2"),
            Context("L3"),
            new FixPreviewLine(FixPreviewLineKind.Separator, "..."),
            Context("L16"),
            Context("L17"),
            Removed("L18"),
            Added("X18"),
            Context("L19"));
    }

    [Fact]
    public void Build_CloseChanges_ShareHunk()
    {
        var lines = Build("L0\nL1\nL2\nL3\nL4\nL5\nL6", "L0\nX1\nL2\nL3\nL4\nL5\nX6");

        lines.Should().NotContain(line => line.Kind == FixPreviewLineKind.Separator);
        lines.Select(line => line.Text).Should().Equal("L0", "L1", "X1", "L2", "L3", "L4", "L5", "L6", "X6");
    }

    [Fact]
    public void Build_CrlfText_LinesHaveNoCarriageReturn()
    {
        var lines = Build("a\r\nb\r\nc", "a\r\nB\r\nc");

        lines.Should().Equal(Context("a"), Removed("b"), Added("B"), Context("c"));
    }

    [Fact]
    public void Build_SameText_IsEmpty()
        => Build("a\nb", "a\nb").Should().BeEmpty();

    private static ImmutableArray<FixPreviewLine> Build(
        string oldText,
        string newText)
        => TextDiff.Build(SourceText.From(oldText), SourceText.From(newText), contextLines: 2);

    private static FixPreviewLine Context(string text)
        => new(FixPreviewLineKind.Context, text);

    private static FixPreviewLine Removed(string text)
        => new(FixPreviewLineKind.Removed, text);

    private static FixPreviewLine Added(string text)
        => new(FixPreviewLineKind.Added, text);
}