using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Facades.Lss.PageObjects;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class LogIndsidePage : JobnetPageObjectWithMenuBase<LogIndsidePage>
{
    private readonly ILocator _findYourNewJobSearchField, _searchButton, _acceptRequiredCookiesButton, _logInButton, _loginSavebutton, _loginRegretButton, _contactJobcenter, _registerAsUnemployed, _supportAndHelp, _cprInputField;
    public LogIndsidePage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _findYourNewJobSearchField = Arguments.Page.GetByTestId("input-soegefelt-logindside");
        _searchButton = Arguments.Page.GetByTestId("btn-soegknap-logindside");
        _acceptRequiredCookiesButton = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Kun nødvendige cookies" });
        _logInButton = Arguments.Page.GetByTestId("btn-logindknap-logindside");
        _registerAsUnemployed = Arguments.Page.GetByTestId("link-meld-dig-ledig-logindside");
        _contactJobcenter = Arguments.Page.GetByTestId("link-kontakt-jobcenter");
        _supportAndHelp = Arguments.Page.GetByTestId("link-support-og-hjaelp");
        _cprInputField = Arguments.Page.GetByTestId("input-indtast-cpr-felt");
        _loginSavebutton = Arguments.Page.GetByTestId("btn-gem-cpr-login");
        _loginRegretButton = Arguments.Page.GetByTestId("btn-fortryd-cpr-login");
    }

    public Task<FindJobPage> FindYourNewJobSearch(string searchString = "elektriker")
    {
        return Execute(async arguments =>
        {
            await _findYourNewJobSearchField.FillAsync(searchString);
            await _searchButton.ClickAsync();
            return new FindJobPage(Arguments);
        });
    }
    public Task<FindJobForsidePage> LogIn (string cprNumber)
    {
        return Execute(async arguments =>
        {
            await _logInButton.ClickAsync();
            await _cprInputField.FillAsync(cprNumber);
            await _loginSavebutton.ClickAsync();
            return new FindJobForsidePage(Arguments);

            //await arguments.Page.GetByName("cprInput").FillAsync(cprNumber);
            //await arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Gem" }).ClickAsync();
            //await arguments.Page.GetByTestId("input-cpr").FillAsync(cprNumber);
        });
    }

    public Task<FindJobForsidePage> OpenFindJobLoggedIn()
    {
        return Execute(async arguments =>
        {
            //await 
            return new FindJobForsidePage(Arguments);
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
