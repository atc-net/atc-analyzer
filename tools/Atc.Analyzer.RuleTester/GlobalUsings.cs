global using System.Collections.Concurrent;
global using System.Collections.Immutable;
global using System.ComponentModel;
global using System.Diagnostics;
global using System.Globalization;
global using System.Reflection;
global using System.Text;
global using System.Text.RegularExpressions;
global using System.Xml;
global using System.Xml.Linq;

global using Atc.Analyzer.Rules.Style;
global using Atc.Analyzer.RuleTester.Commands;
global using Atc.Analyzer.RuleTester.Engine;
global using Atc.Analyzer.RuleTester.Rendering;
global using Atc.Console.Spectre.Factories;
global using Atc.Console.Spectre.Helpers;

global using Microsoft.CodeAnalysis;
global using Microsoft.CodeAnalysis.CodeActions;
global using Microsoft.CodeAnalysis.CodeFixes;
global using Microsoft.CodeAnalysis.CSharp;
global using Microsoft.CodeAnalysis.Diagnostics;
global using Microsoft.CodeAnalysis.Text;
global using Microsoft.Extensions.DependencyInjection;

global using Spectre.Console;
global using Spectre.Console.Cli;
global using Spectre.Console.Rendering;