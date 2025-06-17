using Star.CrossDomainTest.Infrastructure.Facades.AmpPortal_ext.PageObjects;

namespace Star.CrossDomainTest.Infrastructure.Facades.AmpPortal_ext;

public class AmpPortalTestContext : UiTestContextBase
{
    public AmpPortalTestContext(UiTestArguments arguments) : base(arguments)
    {
    }

    public async Task<FrontPage> GotoFrontPage()
    {
        FrontPage frontPage = new FrontPage(Arguments);
        await frontPage.Goto();
        return frontPage;
    }
}