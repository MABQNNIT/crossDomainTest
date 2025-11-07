using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public record TestUser(string Username, string Password);

public class LogIndsidePage : JobnetPageObjectWithMenuBase<LogIndsidePage>
{
    private readonly ILocator _findYourNewJobSearchField, _searchButton, _logInButton, _nemIdLoginButton, _usernamePasswordLoginButton, _loginSavebutton,
                              _loginRegretButton, _contactJobcenter, _registerAsUnemployed, _supportAndHelp, _cprInputField, _mobileFindYourNewJobSearchField
                              , _mobileSearchButton;
    private readonly IPage _page;

    private readonly Task _waitNetworkIdle, _waitDOMContentLoaded, _waitLoadstateLoaded;

    public LogIndsidePage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {

        //Mobile locators
        _mobileFindYourNewJobSearchField = Arguments.Page.GetByTestId("mbl-input-soegefelt-forside");
        _mobileSearchButton = Arguments.Page.GetByTestId("mbl-btn-soegeknap-forside");

        //Desktop locators
        _findYourNewJobSearchField = Arguments.Page.GetByTestId("input-soegefelt-logindside");
        _searchButton = Arguments.Page.GetByTestId("btn-soegknap-logindside");
        _logInButton = Arguments.Page.GetByTestId("btn-logindknap-logindside");
        _nemIdLoginButton = Arguments.Page.GetByTestId("btn-login-nemid");
        _usernamePasswordLoginButton = Arguments.Page.GetByTestId("btn-login-password");
        _registerAsUnemployed = Arguments.Page.GetByTestId("link-meld-dig-ledig-logindside");
        _contactJobcenter = Arguments.Page.GetByTestId("link-kontakt-jobcenter");
        _supportAndHelp = Arguments.Page.GetByTestId("link-support-og-hjaelp");
        _cprInputField = Arguments.Page.GetByTestId("input-indtast-cpr-felt");
        _loginSavebutton = Arguments.Page.GetByTestId("btn-gem-cpr-login");
        _loginRegretButton = Arguments.Page.GetByTestId("btn-fortryd-cpr-login");

        //waits
        _waitNetworkIdle = Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        _waitDOMContentLoaded = Arguments.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        _waitLoadstateLoaded = Arguments.Page.WaitForLoadStateAsync(LoadState.Load);
    }

    public override async Task Goto()
    {
        // Navigate to the URL (from config)
        await Arguments.Page.GotoAsync(Arguments.BaseUri.ToString());

        // Wait for the main page to load
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 40000 });
    }

    public async Task<FindJobPage> LogInAs(TestUser user, string? browser = null, string? device = null)
    {
        if (user.Password.Length >= 15)
        {
            await _logInButton.ClickAsync();
            await _usernamePasswordLoginButton.ClickAsync();
            /*ValgAfLogIndPage valgAfLogIndPage = new (Arguments); --> dette step er fjernet, da vi nu går direkte til NemID login
            await valgAfLogIndPage.LogIndMedNemLogin();*/
            UsernamePassowordIndPage UAPLogIndPage = new(Arguments);
            await UAPLogIndPage.UdfyldloginOplysninger(user);
            await UAPLogIndPage.SubmitLogInd();
            return new FindJobPage(Arguments);
        }

        else
        {
            //Desktop login flow
            {
                await _logInButton.ClickAsync();
                await _nemIdLoginButton.ClickAsync();
                /*ValgAfLogIndPage valgAfLogIndPage = new (Arguments); --> dette step er fjernet, da vi nu går direkte til NemID login
                await valgAfLogIndPage.LogIndMedNemLogin();*/
                NemLogIndPage nemLogIndPage = new(Arguments);

                await nemLogIndPage.OpenTestLogin(device);
                await nemLogIndPage.UdfyldloginOplysninger(user);
                await nemLogIndPage.SubmitLogInd();
                return new FindJobPage(Arguments);
            }
        }
    }



    public Task<FindJobUdenLogindPage> OpenFindJobUdenLogind(string stilling = "", string? device = null) 
    {
        if ((!string.IsNullOrEmpty(device) && !device.Contains("Desktop")))
        {
            return Execute(async arguments =>
            {
                await _waitLoadstateLoaded;
                await _mobileFindYourNewJobSearchField.FillAsync(stilling);
                //.First skal fjernes når den ikke brugte ekstra knap fjernes fra forsiden.
                await _mobileSearchButton.First.ClickAsync();
                return new FindJobUdenLogindPage(Arguments);
            });
        }

        else
        {
            return Execute(async arguments =>
            {
                await _findYourNewJobSearchField.FillAsync(stilling);
                await _searchButton.ClickAsync();
                return new FindJobUdenLogindPage(Arguments);
            });

        }
            
    }

    public async Task<HjaelpOgSupportPage> LogInHjælpOgSupport(TestUser user)
    {
        await _logInButton.ClickAsync();
        ValgAfLogIndPage valgAfLogIndPage = new(Arguments);
        await valgAfLogIndPage.LogIndMedNemLogin();
        NemLogIndPage nemLogIndPage = new(Arguments);
        await nemLogIndPage.OpenTestLogin();
        await nemLogIndPage.UdfyldloginOplysninger(user);
        await nemLogIndPage.SubmitLogInd();
        return new HjaelpOgSupportPage(Arguments);
    }

    public Task<HjaelpOgSupportPage> OpenHjaelpOgSupport()
    {
        return Execute(async arguments =>
        {
            await _waitLoadstateLoaded;
            //await Arguments.Page.Locator("a[title='Jobnet forside']").ClickAsync();
            //await _waitLoadstateLoaded;
            await _supportAndHelp.ClickAsync();
            return new HjaelpOgSupportPage(Arguments);
        });
    }
}

