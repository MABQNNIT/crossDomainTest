using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobnetClassic_ext.PageObjects;

public class LoginPage : JobnetClassicPageObjectBase<LoginPage>
{
    private readonly ILocator _usernameInput;
    private readonly ILocator _passwordInput;
    private readonly ILocator _loginButton;

    public LoginPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _usernameInput = Arguments.Page.GetByRole(AriaRole.Textbox, new() { Name = "Indtast brugernavn" });
        _passwordInput = Arguments.Page.GetByRole(AriaRole.Textbox, new() { Name = "Indtast adgangskode" });
        _loginButton = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Log ind" });
    }

    public Task<MyPage> LoginWithCredentials(string username = "GnanasekarTailiebe", string password = "tfm1d3ov")
    {
        return Execute(async arguments =>
        {
            await _usernameInput.ClickAsync();
            await _usernameInput.FillAsync(username);

            await _passwordInput.ClickAsync();
            await _passwordInput.FillAsync(password);

            await _loginButton.ClickAsync(new LocatorClickOptions
            {
                Timeout = 30000
            });

            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new PageWaitForLoadStateOptions
            {
                Timeout = 60000
            });

            return new MyPage(arguments);
        });
    }
}