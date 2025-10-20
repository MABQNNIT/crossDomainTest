using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Facades.Brugeradministration_ext.PageObjects;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Infrastructure.Ui;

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

    public async Task<TestPortalPage> GotoTestPortal()
    {
        TestPortalPage testPortalPage = new TestPortalPage(Arguments);
        await testPortalPage.Goto();
        return testPortalPage;
    }

    public IPage GetPage()
    {
        return Arguments.Page;
    }
}
