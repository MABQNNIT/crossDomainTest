using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Facades.Lss.PageObjects;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class HomePage : JobnetPageObjectWithMenuBase<HomePage>
{
    private readonly ILocator _findYourNewJobSearchField, _searchButton, _acceptRequiredCookiesButton, _logInButton, _loginSavebutton, _loginRegretButton, _contactJobcenter, _registerAsUnemployed, _supportAndHelp, _cprInputField;
    public HomePage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _findYourNewJobSearchField = Arguments.Page.GetByTestId("input-searchcardfield");
        _searchButton = Arguments.Page.GetByTestId("searchcardfield-btn-desktop");
        _acceptRequiredCookiesButton = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Kun nødvendige cookies" });
        _logInButton = Arguments.Page.GetByTestId("btn-frontpage-login");
        _registerAsUnemployed = Arguments.Page.GetByTestId("link-meld-dig-ledig");
        _contactJobcenter = Arguments.Page.GetByTestId("link-kontakt-jobcenter");
        _supportAndHelp = Arguments.Page.GetByTestId("link-support-og-hjaelp");
        _cprInputField = Arguments.Page.GetByTestId("input-indtast-cpr-felt");
        _loginSavebutton = Arguments.Page.GetByTestId("btn-gem-cpr-login");
        _loginRegretButton = Arguments.Page.GetByTestId("btn-fortryd-cpr-login");
    }

    public Task<FindJobPage> FindYourNewJobSearch(string searchString)
    {
        return Execute(async arguments =>
        {
            await _findYourNewJobSearchField.FillAsync(searchString);
            await _searchButton.ClickAsync();
            return new FindJobPage(Arguments);
        });
    }
    public Task<HomePage> LogIn (string cprNumber)
    {
        return Execute(async arguments =>
        {
            await _logInButton.ClickAsync();
            await _cprInputField.FillAsync(cprNumber);
            await _loginSavebutton.ClickAsync();
            return new HomePage(Arguments);

            //await arguments.Page.GetByName("cprInput").FillAsync(cprNumber);
            //await arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Gem" }).ClickAsync();
            //await arguments.Page.GetByTestId("input-cpr").FillAsync(cprNumber);
        });
    }
    public Task<DitJobnetPage> OpenDitJobnet()
    {
        return Execute(async arguments =>
        {
            await arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Dit Jobnet" }).ClickAsync();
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
