namespace Atc.Analyzer.Rules.Style;

/// <summary>
/// Shared helpers for the global usings rules (ATC220 and ATC221) and their code fixes.
/// </summary>
internal static class GlobalUsingsHelper
{
    public const string GlobalUsingsFileName = "GlobalUsings.cs";

    private const string GlobalAliasPrefix = "global::";
    private const string SystemNamespace = "System";

    /// <summary>
    /// Determines whether the file path points to a GlobalUsings.cs file (case-insensitive, any folder).
    /// </summary>
    /// <param name="filePath">The file path or file name.</param>
    /// <returns><c>true</c> if the file name is GlobalUsings.cs; otherwise, <c>false</c>.</returns>
    public static bool IsGlobalUsingsFile(string? filePath)
        => !string.IsNullOrEmpty(filePath) &&
           GlobalUsingsFileName.Equals(Path.GetFileName(filePath), StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Gets the fully qualified namespace imported by the using directive (without a 'global::' qualifier).
    /// A relative using inside a namespace declaration (<c>using Models;</c> in <c>namespace Company.Product</c>)
    /// resolves to <c>Company.Product.Models</c>. The analyzers and the code fix use the same name,
    /// so the rule that reports a using is the rule whose prefixes match the namespace the fix moves.
    /// Falls back to the name as written when the namespace cannot be resolved.
    /// </summary>
    /// <param name="usingDirective">The using directive.</param>
    /// <param name="semanticModel">The semantic model, or <c>null</c> to use the name as written.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The namespace name, or <c>null</c> if the using directive has no name.</returns>
    public static string? GetQualifiedNamespaceName(
        UsingDirectiveSyntax usingDirective,
        SemanticModel? semanticModel,
        CancellationToken cancellationToken)
    {
        if (semanticModel is not null &&
            usingDirective.Name is not null &&
            semanticModel.GetSymbolInfo(usingDirective.Name, cancellationToken).Symbol is INamespaceSymbol { IsGlobalNamespace: false } namespaceSymbol)
        {
            return RemoveGlobalAlias(
                namespaceSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat));
        }

        return GetNamespaceName(usingDirective);
    }

    /// <summary>
    /// Determines whether the using directive is inside an <c>#if</c> ... <c>#endif</c> block.
    /// Such a using only applies to some build configurations or target frameworks,
    /// so moving it to GlobalUsings.cs would make it unconditional.
    /// </summary>
    /// <param name="usingDirective">The using directive.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><c>true</c> if the using directive is inside a conditional block; otherwise, <c>false</c>.</returns>
    public static bool IsInsideConditionalDirective(
        UsingDirectiveSyntax usingDirective,
        CancellationToken cancellationToken)
        => GetConditionalDepth(
            usingDirective.SyntaxTree.GetRoot(cancellationToken),
            usingDirective.SpanStart) > 0;

    /// <summary>
    /// Gets how many <c>#if</c> blocks are open at the position.
    /// </summary>
    /// <param name="root">The syntax root.</param>
    /// <param name="position">The position in the file.</param>
    /// <returns>The number of open <c>#if</c> blocks; 0 when the position is not conditional.</returns>
    public static int GetConditionalDepth(
        SyntaxNode root,
        int position)
    {
        var depth = 0;

        for (var directive = root.GetFirstDirective();
             directive is not null && directive.SpanStart < position;
             directive = directive.GetNextDirective())
        {
            if (directive.IsKind(SyntaxKind.IfDirectiveTrivia))
            {
                depth++;
            }
            else if (directive.IsKind(SyntaxKind.EndIfDirectiveTrivia) && depth > 0)
            {
                depth--;
            }
        }

        return depth;
    }

    /// <summary>
    /// Determines whether the using directive is a plain namespace import:
    /// not static, not an alias, and with a name.
    /// </summary>
    /// <param name="usingDirective">The using directive.</param>
    /// <returns><c>true</c> if the using directive imports a namespace; otherwise, <c>false</c>.</returns>
    public static bool IsNamespaceImport(UsingDirectiveSyntax usingDirective)
        => usingDirective.Name is not null &&
           usingDirective.Alias is null &&
           !usingDirective.StaticKeyword.IsKind(SyntaxKind.StaticKeyword);

    /// <summary>
    /// Gets the namespace name written in the using directive, without a leading <c>global::</c> qualifier.
    /// </summary>
    /// <param name="usingDirective">The using directive.</param>
    /// <returns>The namespace name, or <c>null</c> if the using directive has no name.</returns>
    public static string? GetNamespaceName(UsingDirectiveSyntax usingDirective)
    {
        var name = usingDirective.Name?.ToString();
        return string.IsNullOrEmpty(name)
            ? null
            : RemoveGlobalAlias(name!);
    }

    /// <summary>
    /// Removes a leading <c>global::</c> qualifier from a namespace name.
    /// </summary>
    /// <param name="namespaceName">The namespace name.</param>
    /// <returns>The namespace name without the <c>global::</c> qualifier.</returns>
    public static string RemoveGlobalAlias(string namespaceName)
        => namespaceName.StartsWith(GlobalAliasPrefix, StringComparison.Ordinal)
            ? namespaceName.Substring(GlobalAliasPrefix.Length)
            : namespaceName;

    /// <summary>
    /// Determines whether the namespace is the prefix namespace itself or one of its child namespaces.
    /// The match is done on whole namespace segments, so "System" matches "System" and "System.Linq",
    /// but not "SystemX".
    /// </summary>
    /// <param name="namespaceName">The namespace name.</param>
    /// <param name="prefix">The namespace prefix.</param>
    /// <returns><c>true</c> if the namespace matches the prefix; otherwise, <c>false</c>.</returns>
    public static bool MatchesNamespacePrefix(
        string namespaceName,
        string prefix)
    {
        var trimmedPrefix = prefix.TrimEnd('.');
        if (trimmedPrefix.Length == 0 ||
            !namespaceName.StartsWith(trimmedPrefix, StringComparison.Ordinal))
        {
            return false;
        }

        return namespaceName.Length == trimmedPrefix.Length ||
               namespaceName[trimmedPrefix.Length] == '.';
    }

    /// <summary>
    /// Determines whether the namespace matches any of the namespace prefixes.
    /// </summary>
    /// <param name="namespaceName">The namespace name.</param>
    /// <param name="prefixes">The namespace prefixes.</param>
    /// <returns><c>true</c> if the namespace matches one of the prefixes; otherwise, <c>false</c>.</returns>
    public static bool MatchesAnyNamespacePrefix(
        string namespaceName,
        IEnumerable<string> prefixes)
        => prefixes.Any(prefix => MatchesNamespacePrefix(namespaceName, prefix));

    /// <summary>
    /// Determines whether the namespace is System or a child namespace of System.
    /// </summary>
    /// <param name="namespaceName">The namespace name.</param>
    /// <returns><c>true</c> if the namespace is a System namespace; otherwise, <c>false</c>.</returns>
    public static bool IsSystemNamespace(string namespaceName)
        => MatchesNamespacePrefix(namespaceName, SystemNamespace);
}