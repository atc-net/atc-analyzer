namespace Atc.Analyzer.Rules.Style.Internal;

/// <summary>
/// The member declarations that can carry an XML documentation comment.
/// </summary>
internal static class DocumentableMember
{
    /// <summary>
    /// The syntax kinds of the member declarations that can carry an XML documentation comment.
    /// </summary>
    internal static readonly ImmutableArray<SyntaxKind> Kinds =
    [
        SyntaxKind.ClassDeclaration,
        SyntaxKind.StructDeclaration,
        SyntaxKind.RecordDeclaration,
        SyntaxKind.RecordStructDeclaration,
        SyntaxKind.InterfaceDeclaration,
        SyntaxKind.EnumDeclaration,
        SyntaxKind.DelegateDeclaration,
        SyntaxKind.MethodDeclaration,
        SyntaxKind.ConstructorDeclaration,
        SyntaxKind.DestructorDeclaration,
        SyntaxKind.OperatorDeclaration,
        SyntaxKind.ConversionOperatorDeclaration,
        SyntaxKind.PropertyDeclaration,
        SyntaxKind.IndexerDeclaration,
        SyntaxKind.EventDeclaration,
        SyntaxKind.EventFieldDeclaration,
        SyntaxKind.FieldDeclaration,
        SyntaxKind.EnumMemberDeclaration,
    ];

    /// <summary>
    /// Gets the name of the member as shown in diagnostic messages.
    /// </summary>
    /// <param name="member">The member declaration.</param>
    /// <returns>The member name, for example <c>GetTotal</c>, <c>~Sample</c>, <c>operator +</c> or <c>this[]</c>.</returns>
    internal static string GetDisplayName(MemberDeclarationSyntax member)
        => member switch
        {
            BaseTypeDeclarationSyntax type => type.Identifier.ValueText,
            DelegateDeclarationSyntax @delegate => @delegate.Identifier.ValueText,
            MethodDeclarationSyntax method => method.Identifier.ValueText,
            ConstructorDeclarationSyntax constructor => constructor.Identifier.ValueText,
            DestructorDeclarationSyntax destructor => "~" + destructor.Identifier.ValueText,
            OperatorDeclarationSyntax @operator => "operator " + @operator.OperatorToken.ValueText,
            ConversionOperatorDeclarationSyntax conversion => "operator " + conversion.Type.ToString(),
            PropertyDeclarationSyntax property => property.Identifier.ValueText,
            IndexerDeclarationSyntax => "this[]",
            EventDeclarationSyntax @event => @event.Identifier.ValueText,
            BaseFieldDeclarationSyntax field => field.Declaration.Variables.FirstOrDefault()?.Identifier.ValueText ?? string.Empty,
            EnumMemberDeclarationSyntax enumMember => enumMember.Identifier.ValueText,
            _ => string.Empty,
        };

    /// <summary>
    /// Finds the member declaration whose leading trivia contains the given position.
    /// </summary>
    /// <param name="root">The syntax root.</param>
    /// <param name="position">A position in the leading trivia of the member, such as the start of a comment.</param>
    /// <returns>The member declaration, or <c>null</c> if the position is not in the leading trivia of a member.</returns>
    internal static MemberDeclarationSyntax? FindByCommentPosition(
        SyntaxNode root,
        int position)
    {
        var token = root.FindToken(position);
        return token.Parent?
            .AncestorsAndSelf()
            .OfType<MemberDeclarationSyntax>()
            .FirstOrDefault(member => Kinds.Contains(member.Kind()) && member.GetFirstToken() == token);
    }
}