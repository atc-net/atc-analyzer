namespace Atc.Analyzer.RuleTester.Commands;

/// <summary>
/// The command line of the rule tester.
/// </summary>
internal sealed class AnalyzeCommandSettings : CommandSettings
{
    private static readonly Regex RuleIdPattern = new(
        "^[A-Z]+[0-9]+$",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    [CommandArgument(0, "<folder>")]
    [Description("The folder to test, such as a repository or a project folder")]
    public string Folder { get; set; } = string.Empty;

    [CommandOption("--rule <IDS>")]
    [Description("The rules to run, separated by commas, such as ATC240,ATC241. Default: every rule")]
    public string? Rules { get; set; }

    [CommandOption("--show-fixes")]
    [Description("Check the code fixes, and show the fix result and a preview for each example")]
    public bool ShowFixes { get; set; }

    [CommandOption("--examples <N>")]
    [Description("Examples shown per shape")]
    [DefaultValue(2)]
    public int Examples { get; set; } = 2;

    [CommandOption("--max-shapes <N>")]
    [Description("Shapes shown per rule; 0 shows all")]
    [DefaultValue(50)]
    public int MaxShapes { get; set; } = 50;

    [CommandOption("--max-fix-checks <N>")]
    [Description("Fixes checked per rule, besides the shown examples, which are always checked; 0 checks every hit")]
    [DefaultValue(200)]
    public int MaxFixChecks { get; set; } = 200;

    /// <summary>
    /// Gets the selected rule ids, trimmed and upper-cased.
    /// </summary>
    /// <returns>The rule ids; empty when no rule is selected.</returns>
    public ImmutableArray<string> GetRuleIds()
        => (Rules ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(ruleId => ruleId.ToUpperInvariant())
            .Distinct(StringComparer.Ordinal)
            .ToImmutableArray();

    public override ValidationResult Validate()
    {
        if (!Directory.Exists(Folder))
        {
            return ValidationResult.Error($"Folder not found: {Folder}");
        }

        if (Examples < 1)
        {
            return ValidationResult.Error("--examples must be at least 1");
        }

        if (MaxShapes < 0)
        {
            return ValidationResult.Error("--max-shapes must be 0 or more");
        }

        if (MaxFixChecks < 0)
        {
            return ValidationResult.Error("--max-fix-checks must be 0 or more");
        }

        var badRuleId = GetRuleIds().FirstOrDefault(ruleId => !RuleIdPattern.IsMatch(ruleId));
        return badRuleId is null
            ? ValidationResult.Success()
            : ValidationResult.Error($"Not a rule id: {badRuleId}");
    }
}