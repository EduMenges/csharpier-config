using CSharpier.Core.DocTypes;
using CSharpier.Core.Utilities;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CSharpier.Core.CSharp.SyntaxPrinter.SyntaxNodePrinters;

internal static class TryStatement
{
    public static Doc Print(TryStatementSyntax node, CSharpPrintingContext context)
    {
        using var docs = new DocListBuilder(8);
        docs.Add(ExtraNewLines.Print(node));
        docs.Add(AttributeLists.Print(node, node.AttributeLists, context));
        docs.Add(Token.Print(node.TryKeyword, context));
        docs.Add(Block.Print(node.Block, context));
        Doc beforeCatch = context.Options.NewLineBeforeCatch ? Doc.HardLine : " ";
        docs.Add(node.Catches.Any() ? beforeCatch : Doc.Null);
        docs.Add(Doc.Join(beforeCatch, node.Catches, CatchClause.Print, context));

        if (node.Finally != null)
        {
            docs.Add(
                context.Options.NewLineBeforeFinally ? Doc.HardLine : " ",
                FinallyClause.Print(node.Finally, context)
            );
        }
        return Doc.Concat(docs);
    }
}
