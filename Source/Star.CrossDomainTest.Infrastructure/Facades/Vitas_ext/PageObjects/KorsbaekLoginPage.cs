using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Ui;

namespace Star.CrossDomainTest.Infrastructure.Facades.Vitas_ext.PageObjects;

public class KorsbaekLoginPage : VitasPageObjectBase<KorsbaekLoginPage>
{
    private readonly ILocator _userAccountInput;
    private readonly ILocator _passwordInput;
    private readonly ILocator _signInButton;

    public KorsbaekLoginPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _userAccountInput = Arguments.Page.GetByLabel("User Account");
        _passwordInput = Arguments.Page.GetByLabel("Password");
        _signInButton = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Sign in" });
    }

    public Task<FrontPage> LoginWithCredentials(string username, string password)
    {
        return Execute(async arguments =>
        {
            await _userAccountInput.WaitForAsync(new() { Timeout = 10000 });
            await _userAccountInput.FillAsync(username);
            await _passwordInput.FillAsync(password);
            await _signInButton.ClickAsync();
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 15000 });
            return new FrontPage(arguments);
        });
    }

    public Task<AccessDeniedPage> LoginWithCredentialsExpectingDenial(string username, string password)
    {
        return Execute(async arguments =>
        {
            await _userAccountInput.WaitForAsync(new() { Timeout = 10000 });
            await _userAccountInput.FillAsync(username);
            await _passwordInput.FillAsync(password);
            await _signInButton.ClickAsync();
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 15000 });
            return new AccessDeniedPage(arguments);
        });
    }
}




