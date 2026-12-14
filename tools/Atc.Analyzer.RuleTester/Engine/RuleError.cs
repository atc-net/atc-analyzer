namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// An exception thrown by a rule while it analyzed the code.
/// </summary>
/// <param name="RuleId">The ids of the rules of the analyzer that threw, separated by ", ".</param>
/// <param name="Message">The analyzer, the exception type and the exception message.</param>
/// <param name="Detail">Where in the analyzer it threw, such as the first frame of the stack trace; or <c>null</c>.</param>
internal sealed record RuleError(
    string RuleId,
    string Message,
    string? Detail = null);