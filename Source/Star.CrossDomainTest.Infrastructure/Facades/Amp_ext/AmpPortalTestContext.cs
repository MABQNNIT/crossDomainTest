using Star.CrossDomainTest.Infrastructure.Facades.Amp_ext.PageObjects;
using Star.CrossDomainTest.Infrastructure.Ui;

namespace Star.CrossDomainTest.Infrastructure.Facades.Amp_ext;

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