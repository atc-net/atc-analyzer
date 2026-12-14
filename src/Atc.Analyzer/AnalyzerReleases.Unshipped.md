; Unshipped analyzer release
; https://github.com/dotnet/roslyn-analyzers/blob/main/src/Microsoft.CodeAnalysis.Analyzers/ReleaseTrackingAnalyzers.Help.md

### New Rules

Rule ID | Category | Severity | Notes
--------|----------|----------|-------
ATC204 | Style | Info | Chained method calls in interpolated strings should be simplified
ATC231 | Style | Warning | Require a blank line before and after a code block
ATC240 | Style | Warning | Use an XML documentation comment instead of a plain comment
ATC241 | Style | Warning | Documentation comment should use XML tags

### Changed Rules

Rule ID | New Category | New Severity | Old Category | Old Severity | Notes
--------|--------------|--------------|--------------|--------------|-------
ATC203 | Style | Info | Style | Warning | Changed severity from Warning to Info (Suggestion)
