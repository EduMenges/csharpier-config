namespace CSharpier.Tests.FormattingTests;

public class CSharpSameLineBracesFormatting : BaseTest
{
    [DynamicTestBuilder]
    public void BuildTests(DynamicTestBuilderContext context)
    {
        this.BuildTests<CSharpSameLineBracesFormatting>(context, "cs_sameLineBraces");
    }
}
