using Star.CrossDomainTest.Infrastructure.Facades.Brugeradministration_ext.PageObjects;
using Star.CrossDomainTest.Infrastructure.Helpers.Ui;

namespace Star.CrossDomainTest.Infrastructure.Facades.Brugeradministration_ext;

public class BrugeradministrationTestContext : UiTestContextBase
{
    public BrugeradministrationTestContext(UiTestArguments arguments) : base(arguments)
    {
    }

    public async Task<FrontPage> GotoFrontPage()
    {
        FrontPage frontPage = new FrontPage(Arguments);
        await frontPage.Goto();
        return frontPage;
    }
}
