using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Facades.Brugeradministration_ext.PageObjects;
using Star.CrossDomainTest.Infrastructure.Helpers.Ui;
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

    public async Task<LandssupportLoginPage> GotoLandssupportLogin()
    {
        // Navigate directly to the Landssupport login page
        var landssupportUrl = CrossDomainConfigurationExtensions.GetExternalEnvironmentUrl("landssupport");
        await Arguments.Page.GotoAsync(landssupportUrl);
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 30000 });

        LandssupportLoginPage landssupportPage = new LandssupportLoginPage(Arguments);
        return landssupportPage;
    }

    public async Task<MitIdLoginPage> GotoMitIdLogin()
    {
        // Navigate directly to the MitID login URL from configuration
        var mitIdUrl = CrossDomainConfigurationExtensions.GetExternalEnvironmentUrl("landssupport") + "/login/mitid";
        await Arguments.Page.GotoAsync(mitIdUrl);
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 30000 });

        MitIdLoginPage mitIdPage = new MitIdLoginPage(Arguments);
        return mitIdPage;
    }

    public IPage GetPage()
    {
        return Arguments.Page;
    }
}
