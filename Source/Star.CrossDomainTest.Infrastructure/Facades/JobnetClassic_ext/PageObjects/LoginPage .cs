using Microsoft.Playwright;
using Star.Foundation.Framework.Configuration;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobnetClassic_ext.PageObjects;

public class LoginPage : JobnetClassicPageObjectBase<LoginPage>
{
    private readonly ILocator _usernameInput;
    private readonly ILocator _passwordInput;
    private readonly ILocator _loginButton;

    // Extended timeout for slow deployment environments
    private const int LOGIN_BUTTON_TIMEOUT_MS = 60000; // 60 seconds
    private const int PAGE_LOAD_TIMEOUT_MS = 60000; // 60 seconds

    public LoginPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _usernameInput = Arguments.Page.GetByRole(AriaRole.Textbox, new() { Name = "Indtast brugernavn" });
        _passwordInput = Arguments.Page.GetByRole(AriaRole.Textbox, new() { Name = "Indtast adgangskode" });
        _loginButton = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Log ind" });
    }

    public Task<MyPage> LoginWithCredentials()
    {
        return Execute(async arguments =>
        {
            // Wait for the login form to be ready before attempting to get credentials
            // This ensures the page is fully loaded before we proceed
            await _usernameInput.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = 30000
            });

            // Get configuration
            var config = ConfigurationHelper.GetStarConfigurationRoot();

            // Load credentials from the environment-specific section
            string section = $"JobnetClassic";
            string username = config[$"{section}:Username"];
            string password = config[$"{section}:Password"];

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                // Log more details to help debug
                await Console.Out.WriteLineAsync($"Failed to retrieve JobnetClassic credentials from configuration section: {section}");
                await Console.Out.WriteLineAsync($"Username found: {!string.IsNullOrEmpty(username)}, Password found: {!string.IsNullOrEmpty(password)}");
                throw new InvalidOperationException($"JobnetClassic credentials not found in configuration section: {section}");
            }

            await _usernameInput.ClickAsync();
            await _usernameInput.FillAsync(username);

            await _passwordInput.ClickAsync();
            await _passwordInput.FillAsync(password);

            // Extended timeout for slow deployment environments
            await _loginButton.ClickAsync(new LocatorClickOptions { Timeout = LOGIN_BUTTON_TIMEOUT_MS });

            // Extended timeout for page load after login
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new PageWaitForLoadStateOptions { Timeout = PAGE_LOAD_TIMEOUT_MS });

            return new MyPage(arguments);
        });
    }
}