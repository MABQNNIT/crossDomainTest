using Star.CrossDomainTest.Infrastructure.Facades.Lss.PageObjects;
using Star.CrossDomainTest.Infrastructure.UiTest;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss;

public class LssTestContext : UiTestContextBase
{
    public LssTestContext(UiTestArguments arguments) : base(arguments)
    {
    }

    public async Task<FrontPage> GotoFrontPage()
    {
        FrontPage fe = new FrontPage(Arguments);
        await fe.Goto();
        return fe;
    }
}