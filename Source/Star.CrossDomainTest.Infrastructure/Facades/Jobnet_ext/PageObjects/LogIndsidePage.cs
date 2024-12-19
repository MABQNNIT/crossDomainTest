using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public record TestUser(string Username, string Password);

public class LogIndsidePage : JobnetPageObjectWithMenuBase<LogIndsidePage>
{
    private readonly ILocator _findYourNewJobSearchField, _searchButton, _acceptRequiredCookiesButton, _logInButton, _loginSavebutton,
                              _loginRegretButton, _contactJobcenter, _registerAsUnemployed, _supportAndHelp, _cprInputField;
    private readonly IPage _page;

    public LogIndsidePage(UiTestArguments uiTestArguments) : base(uiTestArguments)  
    {
        _findYourNewJobSearchField = Arguments.Page.GetByTestId("input-soegefelt-logindside");
        _searchButton = Arguments.Page.GetByTestId("btn-soegknap-logindside");
        _logInButton = Arguments.Page.GetByTestId("btn-logindknap-logindside");
        _registerAsUnemployed = Arguments.Page.GetByTestId("link-meld-dig-ledig-logindside");
        _contactJobcenter = Arguments.Page.GetByTestId("link-kontakt-jobcenter");
        _supportAndHelp = Arguments.Page.GetByTestId("link-support-og-hjaelp");
        _cprInputField = Arguments.Page.GetByTestId("input-indtast-cpr-felt");
        _loginSavebutton = Arguments.Page.GetByTestId("btn-gem-cpr-login");
        _loginRegretButton = Arguments.Page.GetByTestId("btn-fortryd-cpr-login");
        _page = Arguments.Page;
        _acceptRequiredCookiesButton = _page.GetByRole(AriaRole.Button, new() { Name = "Accepter alle cookies" });
    }

    public async Task<FindJobPage> LogInAs(TestUser user)
    {
        await _logInButton.ClickAsync();
        ValgAfLogIndPage valgAfLogIndPage = new (Arguments);
        await valgAfLogIndPage.LogIndMedNemLogin();
        NemLogIndPage nemLogIndPage = new (Arguments);
        await nemLogIndPage.OpenTestLogin();
        await nemLogIndPage.UdfyldloginOplysninger(user);
        await nemLogIndPage.SubmitLogInd();
        return new FindJobPage(Arguments);
    }

    public Task<FindJobUdenLogindPage> OpenFindJobUdenLogind(string stilling = "bager")
    {
        return Execute(async arguments =>
        {
            await _findYourNewJobSearchField.FillAsync(stilling);
            await _searchButton.ClickAsync();
            return new FindJobUdenLogindPage(Arguments);
        });
    }

    public async Task AcceptCookiesAsync()
    {
        await _acceptRequiredCookiesButton.ClickAsync();
    }
}

