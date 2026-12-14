namespace Atc.Analyzer.RuleTester.Tests.Engine;

public sealed class RuleCatalogTests
{
    [Fact]
    public void FromAssembly_FindsAtcRulesAndFixes()
    {
        var catalog = RuleTestHelper.AtcCatalog;

        catalog.Rules.Select(rule => rule.Id).Should().Contain(["ATC240", "ATC241"]);
        catalog.Rules.Select(rule => rule.Id).Should().BeInAscendingOrder(StringComparer.Ordinal);
        catalog.GetFixProvider("ATC240").Should().BeOfType<UseXmlDocumentationCommentCodeFixProvider>();
        catalog.GetFixProvider("ATC241").Should().BeOfType<DocumentationCommentWithoutTagsCodeFixProvider>();
    }

    [Fact]
    public void GetFixProvider_RuleWithoutFix_ReturnsNull()
    {
        var catalog = new RuleCatalog([new BadClassAnalyzer()], []);

        catalog.GetFixProvider(BadClassAnalyzer.RuleId).Should().BeNull();
    }

    [Fact]
    public void Filter_KeepsSelected()
    {
        var catalog = RuleTestHelper.AtcCatalog.Filter(["ATC240"]);

        catalog.Rules.Select(rule => rule.Id).Should().Equal("ATC240");
        catalog.Analyzers.Should().ContainSingle().Which.Should().BeOfType<UseXmlDocumentationCommentAnalyzer>();
        catalog.GetFixProvider("ATC240").Should().NotBeNull();
        catalog.GetFixProvider("ATC241").Should().BeNull();
    }

    [Fact]
    public void DescribeUnknownRuleIds_NamesUnknownAndKnown()
    {
        RuleTestHelper.AtcCatalog.DescribeUnknownRuleIds(["ATC240"]).Should().BeNull();
        RuleTestHelper.AtcCatalog.DescribeUnknownRuleIds(["ATC240", "ATC999"])
            .Should().StartWith("Unknown rule id: ATC999. Known rules: ATC2").And.EndWith("ATC301.");
    }

    [Fact]
    public void Filter_UnknownId_Throws()
    {
        var act = () => RuleTestHelper.AtcCatalog.Filter(["ATC240", "ATC999"]);

        act.Should().Throw<ArgumentException>()
            .Which.Message.Should().Contain("ATC999").And.Contain("ATC241");
    }
}