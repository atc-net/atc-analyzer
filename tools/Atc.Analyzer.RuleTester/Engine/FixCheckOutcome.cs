namespace Atc.Analyzer.RuleTester.Engine;

/// <summary>
/// The result of checking a code fix.
/// </summary>
internal enum FixCheckOutcome
{
    /// <summary>
    /// The fix applied and passed the checks.
    /// </summary>
    Ok,

    /// <summary>
    /// The rule has no code fix, or the code fix offered nothing.
    /// </summary>
    NoFixOffered,

    /// <summary>
    /// The code fix provider or its code action threw.
    /// </summary>
    Exception,

    /// <summary>
    /// A changed document has syntax or documentation XML errors that it did not have before.
    /// </summary>
    BrokenCode,

    /// <summary>
    /// The rule still reports inside the changed text.
    /// </summary>
    NotResolved,
}