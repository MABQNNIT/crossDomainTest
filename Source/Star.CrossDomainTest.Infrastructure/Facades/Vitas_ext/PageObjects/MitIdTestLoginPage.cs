using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Ui;

namespace Star.CrossDomainTest.Infrastructure.Facades.Vitas_ext.PageObjects;

public class MitIdTestLoginPage : VitasPageObjectBase<MitIdTestLoginPage>
{
    private readonly ILocator _userIdInput;
    private readonly ILocator _passwordInput;
    private readonly ILocator _logOnButton;

    public MitIdTestLoginPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _userIdInput = Arguments.Page.Locator("input[type='text']").First;
        _passwordInput = Arguments.Page.Locator("input[type='password']");
        _logOnButton = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Log on" });
    }

    public Task<FrontPage> LoginWithCredentials(string username, string password)
    {
        return Execute(async arguments =>
        {
            await _userIdInput.WaitForAsync(new() { Timeout = 10000 });
            await _userIdInput.FillAsync(username);
            await _passwordInput.FillAsync(password);
            await _logOnButton.ClickAsync();
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 15000 });
            return new FrontPage(arguments);
        });
    }
}

