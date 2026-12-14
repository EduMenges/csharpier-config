using CSharpier.Core.DocTypes;
using Microsoft.CodeAnalysis;

namespace CSharpier.Core.CSharp.SyntaxPrinter;

internal class CSharpPrintingContext : BasePrintingContext
{
    public required PrinterOptions Options { get; init; }
    public PrintingContextState State { get; } = new();

    /// <summary>
    /// What to print between an open brace and whatever precedes it. <paramref name="newLine"/> is what
    /// gets printed when the open brace goes on its own line, which is always the case next to a comment.
    /// </summary>
    public Doc BeforeOpenBrace(SyntaxToken openBrace, Doc newLine)
    {
        return
            this.Options.NewLineBeforeOpenBrace
            || openBrace.LeadingTrivia.AnyCommentOrDirective()
            || openBrace.GetPreviousToken().TrailingTrivia.AnyComment()
            ? newLine
            : " ";
    }

    public CSharpPrintingContext WithTrailingComma(SyntaxTrivia syntaxTrivia, Doc doc)
    {
        this.State.TrailingComma = new TrailingCommaContext(syntaxTrivia, doc);
        return this;
    }

    public class PrintingContextState
    {
        public bool NextTriviaNeedsLine { get; set; }

        // we need to keep track if we reordered modifiers because when modifiers are moved inside
        // of an #if, then we can't compare the before and after disabled text in the source file
        public bool ReorderedModifiers { get; set; }

        // we also need to keep track if we move around usings with disabledText
        public bool ReorderedUsingsWithDisabledText { get; set; }

        public TrailingCommaContext? TrailingComma { get; set; }

        // when adding a trailing comma in front of a trailing comment it is very hard to determine how to compare
        // that trailing comment, so just ignore all trailing trivia
        public bool MovedTrailingTrivia { get; set; }
    }

    public record TrailingCommaContext(SyntaxTrivia TrailingComment, Doc PrintedTrailingComma);
}
