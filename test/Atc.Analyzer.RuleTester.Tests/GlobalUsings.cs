global using System.Collections.Immutable;
global using System.Diagnostics.CodeAnalysis;
global using System.Text;

global using Atc.Analyzer.Rules.Style;
global using Atc.Analyzer.RuleTester.Commands;
global using Atc.Analyzer.RuleTester.Engine;
global using Atc.Analyzer.RuleTester.Rendering;
global using Atc.Analyzer.RuleTester.Tests.Fakes;

global using Microsoft.CodeAnalysis;
global using Microsoft.CodeAnalysis.CodeActions;
global using Microsoft.CodeAnalysis.CodeFixes;
global using Microsoft.CodeAnalysis.CSharp;
global using Microsoft.CodeAnalysis.CSharp.Syntax;
global using Microsoft.CodeAnalysis.Diagnostics;
global using Microsoft.CodeAnalysis.Text;

global using Spectre.Console.Testing;