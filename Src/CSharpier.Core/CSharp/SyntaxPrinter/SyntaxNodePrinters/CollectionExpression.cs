using CSharpier.Core.DocTypes;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CSharpier.Core.CSharp.SyntaxPrinter.SyntaxNodePrinters;

internal static class CollectionExpression
{
    // there is no standard option for brackets, so they follow the one for braces
    public static bool StaysOnSameLine(ExpressionSyntax node, CSharpPrintingContext context)
    {
        return node is CollectionExpressionSyntax && !context.Options.NewLineBeforeOpenBrace;
    }

    public static Doc Print(CollectionExpressionSyntax node, CSharpPrintingContext context)
    {
        Doc separator =
            StaysOnSameLine(node, context)
            || node.Parent
                is ArgumentSyntax { NameColon: null }
                    or AttributeArgumentSyntax
                    or ArrowExpressionClauseSyntax
                    or CastExpressionSyntax
                    or ExpressionElementSyntax
                    or InitializerExpressionSyntax
                    or LambdaExpressionSyntax
                    or AssignmentExpressionSyntax
                    {
                        Parent: not (
                            ObjectCreationExpressionSyntax
                            or InitializerExpressionSyntax
                            or ExpressionStatementSyntax
                        )
                    }
                    or EqualsValueClauseSyntax { Parent: not VariableDeclaratorSyntax }
                ? Doc.Null
                : Doc.IfBreak(Doc.Line, Doc.Null);

        var alwaysBreak =
            node.Elements.FirstOrDefault() is ExpressionElementSyntax
            {
                Expression: CollectionExpressionSyntax
            };

        var result = Doc.Concat(
            separator,
            Token.Print(node.OpenBracketToken, context),
            node.Elements.Any()
                ? Doc.Indent(
                    alwaysBreak ? Doc.HardLine : Doc.IfBreak(Doc.Line, Doc.Null),
                    SeparatedSyntaxList.PrintWithTrailingComma(
                        node.Elements,
                        Node.Print,
                        alwaysBreak ? Doc.HardLine : Doc.Line,
                        context,
                        node.CloseBracketToken
                    )
                )
                : Doc.Null,
            node.Elements.Any()
                ? alwaysBreak
                    ? Doc.HardLine
                    : Doc.IfBreak(Doc.Line, Doc.Null)
                : Doc.Null,
            node.CloseBracketToken.LeadingTrivia.AnyCommentOrDirective()
                ? Doc.Concat(
                    Doc.Indent(Token.PrintLeadingTrivia(node.CloseBracketToken, context)),
                    Doc.HardLine
                )
                : Doc.Null,
            Token.PrintWithoutLeadingTrivia(node.CloseBracketToken, context)
        );
        return Doc.Group(result);
    }
}
