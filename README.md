# Atc.Analyzer

A Roslyn analyzer to enforce some good practices in C# in terms of design, usage, security, performance, and style.

## Installation

```bash
dotnet add package Atc.Analyzer
```

## Compatibility

| Requirement | Minimum Version |
| --- | --- |
| .NET SDK | 9.0.300+ |
| Visual Studio | 2022 (17.14+) |
| Roslyn | 4.14.0+ |

The analyzer is built against Roslyn 4.14.0, the compiler in .NET SDK 9.0.300 and Visual Studio 2022 17.14. A project can
target any .NET version, such as .NET 6, 8 or 10, as long as it is built with that SDK or a newer one. With an older
compiler, the build shows warning CS8032 and the rules do not run.

## Usage

Once installed, the analyzer will automatically run during compilation and highlight code issues in your IDE. Code fixes are available for many rules and can be applied directly from your IDE.

## Rules

| Id | Category | Description | Severity | Is enabled | Code fix |
| --- | --- | --- | --- | --- | --- |
| [ATC201](docs/rules/ATC201.md) | Style | Single parameter should be kept inline when declaration is short | ⚠️ Warning | ✔️ Yes | ✅ Yes |
| [ATC202](docs/rules/ATC202.md) | Style | Multi parameters should be separated on individual lines | ⚠️ Warning | ✔️ Yes | ✅ Yes |
| [ATC203](docs/rules/ATC203.md) | Style | Method chains with 2 or more calls should be placed on separate lines | ℹ️ Suggestion | ✔️ Yes | ✅ Yes |
| [ATC204](docs/rules/ATC204.md) | Style | Chained method calls in interpolated strings should be simplified | ℹ️ Suggestion | ✔️ Yes | ✅ Yes |
| [ATC210](docs/rules/ATC210.md) | Style | Use expression body syntax when appropriate | ⚠️ Warning | ✔️ Yes | ✅ Yes |
| [ATC220](docs/rules/ATC220.md) | Style | Use global usings for all namespaces (strict policy) | ⚠️ Warning | ✔️ Yes | ✅ Yes |
| [ATC221](docs/rules/ATC221.md) | Style | Use global usings for common namespaces (lenient policy) | ⚠️ Warning | ✔️ Yes | ✅ Yes |
| [ATC230](docs/rules/ATC230.md) | Style | Require exactly one blank line between code blocks | ⚠️ Warning | ✔️ Yes | ✅ Yes |
| [ATC231](docs/rules/ATC231.md) | Style | Require a blank line before and after a code block | ⚠️ Warning | ✔️ Yes | ✅ Yes |
| [ATC240](docs/rules/ATC240.md) | Style | Use an XML documentation comment instead of a plain comment | ⚠️ Warning | ✔️ Yes | ✅ Yes |
| [ATC241](docs/rules/ATC241.md) | Style | Documentation comment should use XML tags | ⚠️ Warning | ✔️ Yes | ✅ Yes |
| [ATC301](docs/rules/ATC301.md) | Usage | Remove redundant RegexOptions.Compiled flag from [GeneratedRegex] attribute | ⚠️ Warning | ✔️ Yes | ✅ Yes |

### Severity Levels

- ❌ Error - Blocks compilation
- ⚠️ Warning - Produces a warning during compilation
- ℹ️ Info - Informational message
- 👻 Hidden - Not shown in IDE by default

## Categories

### Style

Rules that enforce consistent code formatting and style conventions.

### Usage

Rules that detect incorrect or redundant API usage patterns.

## Testing rules on a real repository

Unit tests prove a rule on the code we wrote for it. Before a new or changed rule is released, run it on real code
with the rule tester in `tools/Atc.Analyzer.RuleTester`. It shows every place the rule reports, grouped by the shape of
the code, and whether the rule's code fix works there. It never changes the repository it tests.

```bash
# Every rule on a repository
dotnet run --project tools/Atc.Analyzer.RuleTester -c Release -- <path-to-repo>

# One or more rules, with their code fixes checked, written to a file
dotnet run --project tools/Atc.Analyzer.RuleTester -c Release -- <path-to-repo> --rule ATC240,ATC241 --show-fixes > report.txt
```

| Option                 | Default    | Description                                                                          |
|------------------------|------------|--------------------------------------------------------------------------------------|
| `<folder>`             | (required) | The folder to test: a repository, or a project folder inside one                     |
| `--rule <IDS>`         | all rules  | The rules to run, separated by commas, such as `ATC240,ATC241`                       |
| `--show-fixes`         | off        | Apply each code fix in memory, check the result and show a preview                   |
| `--examples <N>`       | 2          | Examples shown per shape                                                             |
| `--max-shapes <N>`     | 50         | Shapes shown per rule; 0 shows all                                                   |
| `--max-fix-checks <N>` | 200        | Fixes checked per rule; the shown examples are always checked; 0 checks every hit    |

The exit code is 0 when the report is written, also when it lists problems, and 1 for a missing folder or an unknown
rule id.

### When you create or change a rule

1. Make the unit tests and the sample project pass, as usual.
2. Run the rule with `--show-fixes` on two or three real repositories, such as other atc-net repositories, and write
   the report to a file.
3. Read the **Problems** section first, and fix every entry before the release.
4. Read the shapes of the rule: the big shapes are the cases you expected; the rare shapes are where false positives
   and surprises are.
5. Run the tester again after each change of the rule or its fix.
6. Before a release, run every rule with `--show-fixes` on the same repositories.

### Reading the report

- **Header and summary**: the folder, the number of projects and files, and per rule the hits, uncertain hits, files
  and shapes; with `--show-fixes` also the fixes checked and the fix problems.
- **Problems**: the part to act on. A rule that threw an exception (with the count, the first place in the code and
  the line in the analyzer) or reported the same diagnostic twice; a fix that broke the code (syntax or documentation
  comment errors), did not remove the diagnostic, threw, or failed in Fix All.
- **Details**: per rule, the hits grouped by shape, which is the reported code with names and numbers replaced by `w`.
  Each example shows `path:line:column`, the message, the source line with `^` under the reported code and, with
  `--show-fixes`, the fix result and a preview of the change with `-` and `+` lines.
- `(?)` marks a hit where a name or type in the reported code cannot be resolved. The tester does not restore NuGet
  packages, so such a hit may not appear in a real build.
- `Fix: OK; note: triggers ATCxxx` means that the fixed code makes another rule report.
- `Fix: OK` means that the fixed code builds and the hit is gone, not that the result is what you want. Read the
  previews of the rare shapes too: an ATC241 fix that wrapped a StyleCop `<content>` tag in `<summary>` was `OK`, and
  only its preview showed the mistake.

### What the tester does and does not do

- It builds the code in memory from the `.cs` and `.csproj` files. From `.csproj` and the `Directory.Build.props` files
  it reads `ImplicitUsings`, `<Using>` items and project references. It does not restore packages or run MSBuild, so
  conditions, multi-targeting and source generators are not evaluated.
- Code under `#if` is analyzed as in a Debug build for the running .NET version (`DEBUG`, `TRACE`, `NET`, `NET10_0`,
  `NET8_0_OR_GREATER`, ...).
- It runs every rule at its default severity, also where the repository's `.editorconfig` turns the rule off or
  changes its severity, so a new rule can be tried on a repository that does not use it yet. Other `.editorconfig`
  options, such as `max_line_length`, are used.
- `#pragma warning disable` and `[SuppressMessage]` in the code are respected.
- Fixes are applied in memory only; the folder is never changed.
- It runs the rules on a newer Roslyn than the analyzer package is built against, as the compiler of a current SDK
  does.
- The same folder gives the same report on every run, so you can compare the reports from before and after a change.
- When the output is redirected to a file, the report is plain UTF-8 text without colors, and lines with code are
  never wrapped, so it can be read by people and by tools such as Claude.

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

Before you release a new or changed rule, test it on a real repository, as described in
[Testing rules on a real repository](#testing-rules-on-a-real-repository).

## License

This project is licensed under the MIT License.
