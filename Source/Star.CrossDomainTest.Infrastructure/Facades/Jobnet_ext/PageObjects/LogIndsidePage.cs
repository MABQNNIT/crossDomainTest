using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public record TestUser(string Username, string Password);

public class LogIndsidePage : JobnetPageObjectWithMenuBase<LogIndsidePage>
{
    private readonly ILocator _findYourNewJobSearchField, _searchButton, _acceptRequiredCookiesButton, _logInButton, _loginSavebutton,
                              _loginRegretButton, _contactJobcenter, _registerAsUnemployed, _supportAndHelp, _cprInputField;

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

    public async Task<FindJobUdenLogindPage> LogInAs(TestUser user)
    {
        await _logInButton.ClickAsync();
        ValgAfLogIndPage valgAfLogIndPage = new (Arguments);
        await valgAfLogIndPage.LogIndMedNemLogin();
        NemLogIndPage nemLogIndPage = new (Arguments);
        await nemLogIndPage.OpenTestLogin();
        await nemLogIndPage.UdfyldloginOplysninger(user);
        await nemLogIndPage.SubmitLogInd();
        return new FindJobUdenLogindPage(Arguments);
    }

    public Task<FindJobUdenLogindPage> OpenFindJob(string stilling = "bager")
    {
        return Execute(async arguments =>
        {
            await _findYourNewJobSearchField.FillAsync(stilling);
            await _searchButton.ClickAsync();
            return new FindJobUdenLogindPage(Arguments);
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
