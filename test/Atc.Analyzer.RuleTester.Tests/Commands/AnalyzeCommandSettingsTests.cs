namespace Atc.Analyzer.RuleTester.Tests.Commands;

public sealed class AnalyzeCommandSettingsTests
{
    [Fact]
    public void Validate_ExistingFolderAndDefaults_Succeeds()
    {
        using var folder = new TempFolder();

        var result = new AnalyzeCommandSettings { Folder = folder.Path }.Validate();

        result.Successful.Should().BeTrue();
    }

    [Fact]
    public void Defaults()
    {
        var settings = new AnalyzeCommandSettings { Folder = "x" };

        settings.Examples.Should().Be(2);
        settings.MaxShapes.Should().Be(50);
        settings.MaxFixChecks.Should().Be(200);
        settings.ShowFixes.Should().BeFalse();
    }

    [Fact]
    public void Validate_MissingFolder_Fails()
    {
        using var folder = new TempFolder();
        var missing = Path.Combine(folder.Path, "missing");

        var result = new AnalyzeCommandSettings { Folder = missing }.Validate();

        result.Successful.Should().BeFalse();
        result.Message.Should().Be($"Folder not found: {missing}");
    }

    [Fact]
    public void Validate_ExamplesZero_Fails()
    {
        using var folder = new TempFolder();

        var result = new AnalyzeCommandSettings { Folder = folder.Path, Examples = 0 }.Validate();

        result.Successful.Should().BeFalse();
        result.Message.Should().Be("--examples must be at least 1");
    }

    [Theory]
    [InlineData(-1, 0, "--max-shapes must be 0 or more")]
    [InlineData(0, -1, "--max-fix-checks must be 0 or more")]
    public void Validate_NegativeLimits_Fail(
        int maxShapes,
        int maxFixChecks,
        string expected)
    {
        using var folder = new TempFolder();

        var result = new AnalyzeCommandSettings { Folder = folder.Path, MaxShapes = maxShapes, MaxFixChecks = maxFixChecks }.Validate();

        result.Successful.Should().BeFalse();
        result.Message.Should().Be(expected);
    }

    [Fact]
    public void Validate_BadRuleId_Fails()
    {
        using var folder = new TempFolder();

        var result = new AnalyzeCommandSettings { Folder = folder.Path, Rules = "ATC240,240" }.Validate();

        result.Successful.Should().BeFalse();
        result.Message.Should().Be("Not a rule id: 240");
    }

    [Fact]
    public void GetRuleIds_SplitsTrimsAndUpperCases()
        => new AnalyzeCommandSettings { Folder = "x", Rules = " atc240, ATC241 ,," }.GetRuleIds()
            .Should().Equal("ATC240", "ATC241");

    [Fact]
    public void GetRuleIds_NoRules_IsEmpty()
        => new AnalyzeCommandSettings { Folder = "x" }.GetRuleIds().Should().BeEmpty();
}