namespace Atc.Analyzer.RuleTester.Tests.Engine;

public sealed class ShapeBuilderTests
{
    [Theory]
    [InlineData("// Gets the total.", "// w.")]
    [InlineData("// Returns the name.", "// w.")]
    [InlineData("// Copyright (c) Contoso", "// w (w) w")]
    [InlineData("// /// <summary>", "// /// <w>")]
    [InlineData("// Returns <c>true</c>.", "// w <w>w</w>.")]
    [InlineData("// === Properties ===", "// === w ===")]
    [InlineData("// Æble_2 er grøn", "// w")]
    [InlineData("    // Line one.\n    // Line two.", "// w.")]
    [InlineData("    // Line one.\r\n    // Line two.", "// w.")]
    [InlineData("// Gets x.\n// TODO: y", "// w.\n// w: w")]
    public void GetShape(
        string text,
        string expected)
        => ShapeBuilder.GetShape(text).Should().Be(expected);
}