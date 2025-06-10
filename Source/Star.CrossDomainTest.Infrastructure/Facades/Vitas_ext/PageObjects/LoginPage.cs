using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Vitas_ext.PageObjects;

public class LoginPage : VitasPageObjectBase<LoginPage>
{
    private readonly ILocator _userNameInput;
    private readonly ILocator _passwordInput;
    private readonly ILocator _signInButton;

    public LoginPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _userNameInput = Arguments.Page.Locator("#userNameInput");
        _passwordInput = Arguments.Page.Locator("#passwordInput");
        _signInButton = Arguments.Page.Locator("#submitButton");
    }

    public static Task<LoginPage> NavigateTo(UiTestArguments arguments)
    {
        return ExecuteStatic(arguments, async args =>
        {
            var vitasUrl = "vitas".GetExternalEnvironmentUrl();
            await args.Page.GotoAsync(vitasUrl);
            await args.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 15000 });
            return new LoginPage(args);
        });
    }

    public Task<FrontPage> LoginWithCredentials()
    {
        return Execute(async arguments =>
        {
            // Fill username (with VITAS\ prefix as specified in the instructions)
            await _userNameInput.FillAsync("vitas\\LWuser");

            // Fill password
            await _passwordInput.FillAsync("Cm7S3Tu&BX*N");

            // Click sign in
            await _signInButton.ClickAsync();

            // Wait for navigation to complete
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 15000 });

            // Return FrontPage after successful login
            return new FrontPage(arguments);
        });
    }
}