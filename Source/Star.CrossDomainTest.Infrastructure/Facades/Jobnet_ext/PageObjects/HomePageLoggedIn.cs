using Microsoft.Playwright;
using NetTopologySuite.Geometries.Utilities;
using Star.CrossDomainTest.Infrastructure.Facades.Lss.PageObjects;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class HomePageLoggedIn : JobnetPageObjectWithMenuBase<HomePageLoggedIn>
{
    private readonly ILocator _findYourNewJobSearchField, _searchButton, _acceptRequiredCookiesButton, _logInButton, _contactJobcenter, _registerAsUnemployed, _supportAndHelp;
    public HomePageLoggedIn(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
      _yourJobnet = Arguments.Page.GetByTestId("link-dit-jobnet");
    }
    public Task<HomePageLoggedIn> LogIn(string cprNumber)
    {
        return Execute(async arguments =>
        {
            await _logInButton.ClickAsync();
            await arguments.Page.GetByTestId("input-cpr").FillAsync(cprNumber);
            await arguments.Page.GetByTestId("btn-frontpage-login").ClickAsync();
            return new HomePageLoggedIn(Arguments);
        });
    }
    public Task<DitJobnetPage> OpenDitJobnet()
    {
        return Execute(async arguments =>
        {
            //await _yourJobnet.ClickAsync();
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
