using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Helpers;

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
            // Get credentials from configuration using static methods
            var username = CrossDomainConfigurationExtensions.GetVitasUsername();
            var password = CrossDomainConfigurationExtensions.GetVitasPassword();

            // Fill username (add VITAS\ prefix if not already present)
            var formattedUsername = username.StartsWith("vitas\\", StringComparison.OrdinalIgnoreCase)
                ? username
                : $"vitas\\{username}";

            await _userNameInput.FillAsync(formattedUsername);

            // Fill password
            await _passwordInput.FillAsync(password);

            // Click sign in
            await _signInButton.ClickAsync();

            // Wait for navigation to complete
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 15000 });

            // Return FrontPage after successful login
            return new FrontPage(arguments);
        });
    }
}