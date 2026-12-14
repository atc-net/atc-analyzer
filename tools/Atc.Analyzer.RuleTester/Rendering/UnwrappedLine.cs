namespace Atc.Analyzer.RuleTester.Rendering;

/// <summary>
/// Renders its content as one line of any length, never wrapped at the console width: a source line keeps its caret
/// line under it, and a preview line keeps its <c>-</c> or <c>+</c> in front of all of its text.
/// </summary>
/// <param name="content">The content, such as a <see cref="Markup"/> without line breaks.</param>
internal sealed class UnwrappedLine(IRenderable content) : IRenderable
{
    private const int UnlimitedWidth = 1_000_000;

    public Measurement Measure(
        RenderOptions options,
        int maxWidth)
        => content.Measure(options, UnlimitedWidth);

    public IEnumerable<Segment> Render(
        RenderOptions options,
        int maxWidth)
        => content.Render(options, UnlimitedWidth);
}