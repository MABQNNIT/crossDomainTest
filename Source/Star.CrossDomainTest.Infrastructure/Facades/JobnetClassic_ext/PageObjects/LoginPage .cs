using Microsoft.Extensions.Configuration;
using Microsoft.Playwright;
using Star.Foundation.Framework.Configuration;
using Star.Foundation.Framework.Extensions;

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

            await _usernameInput.ClickAsync();
            await _usernameInput.FillAsync("sftest02");

            await _passwordInput.ClickAsync();
            await _passwordInput.FillAsync("Test1234");

            // Extended timeout for slow deployment environments
            await _loginButton.ClickAsync(new LocatorClickOptions { Timeout = LOGIN_BUTTON_TIMEOUT_MS });

            // Extended timeout for page load after login
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new PageWaitForLoadStateOptions { Timeout = PAGE_LOAD_TIMEOUT_MS });

            // Verify login was successful by checking for logout link or login error
            var myPage = new MyPage(arguments);
            var logoutLink = Arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Log ud" });
            var loginError = Arguments.Page.Locator(".error, .alert-danger, [class*='error'], [class*='invalid']");
            
            try
            {
                // Wait for either logout link (success) or error message (failure)
                await Task.WhenAny(
                    logoutLink.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = 10000 }),
                    loginError.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = 10000 })
                );
                
                // Check if login error is present
                if (await loginError.IsVisibleAsync())
                {
                    var errorText = await loginError.TextContentAsync() ?? "Unknown login error";
                    throw new Exception($"Login failed: {errorText}");
                }
                
                // Check if logout link is present (indicates successful login)
                if (!await logoutLink.IsVisibleAsync())
                {
                    throw new Exception("Login failed: No logout link found after login attempt. Check credentials or page structure.");
                }
            }
            catch (TimeoutException)
            {
                throw new Exception("Login failed: Neither logout link nor error message appeared within timeout. Login may have failed or page structure changed.");
            }

            return myPage;
        });
    }
}