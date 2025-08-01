using Microsoft.Playwright;
using Star.Foundation.Framework.Configuration;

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

    public Task<MyPage> LoginWithCredentials(string? username = null, string? password = null)
    {
        return Execute(async arguments =>
        {
            // Get configuration
            var config = ConfigurationHelper.GetStarConfigurationRoot();

            // Load credentials from the environment-specific section
            string section = $"JobnetClassic";
            username ??= config[$"{section}:Username"];
            password ??= config[$"{section}:Password"];

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                throw new InvalidOperationException($"JobnetClassic credentials not found.");
            }

            await _usernameInput.ClickAsync();
            await _usernameInput.FillAsync(username);

            await _passwordInput.ClickAsync();
            await _passwordInput.FillAsync(password);

            await _loginButton.ClickAsync(new LocatorClickOptions { Timeout = 30000 });

            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new PageWaitForLoadStateOptions { Timeout = 30000 });

            return new MyPage(arguments);
        });
    }
}