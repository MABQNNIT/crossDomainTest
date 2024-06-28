using Microsoft.Playwright;
using NetTopologySuite.Geometries.Utilities;
using Star.CrossDomainTest.Infrastructure.Facades.Lss.PageObjects;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class HomePageLoggedIn : JobnetPageObjectWithMenuBase<HomePageLoggedIn>
{
    private readonly ILocator _yourJobnet;
    public HomePageLoggedIn(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _yourJobnet = Arguments.Page.GetByTestId("link-dit-jobnet");
    }
    public Task<DitJobnetPage> OpenDitJobnet()
    {
        return Execute(async arguments =>
        {
            await _yourJobnet.ClickAsync();
            return new DitJobnetPage(Arguments);
        });
    }
    public Task AcceptCookies()
    {
        if (!Arguments.IsHeadLess)
        {
        }

        return Task.CompletedTask;
    }
}
