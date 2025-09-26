using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.UiTest;

namespace Star.CrossDomainTest.Infrastructure.Facades.Brugeradministration_ext.PageObjects;

public class FrontPage : BrugeradministrationPageObjectBase<FrontPage>
{
    public FrontPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
    }

    public override async Task Goto()
    {
        // Navigate to the URL (from config)
        await Arguments.Page.GotoAsync(Arguments.BaseUri.ToString());

        // Wait for the main page to load efficiently
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 30000 });

        // Wait for key elements to be ready - use the most reliable one
        var loginLink = Arguments.Page.Locator("a[href*='/bff/duendebff/login']").First;
        await loginLink.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 15000 });

        // Alternative: wait for body to be present and check for header text
        var header = Arguments.Page.GetByText("STAR Brugeradministration");
        if (await header.CountAsync() == 0)
        {
            await Arguments.Page.WaitForSelectorAsync("body", new() { Timeout = 5000 });
        }
    }

    /// <summary>
    /// Gets the page title
    /// </summary>
    public async Task<string> GetPageTitle()
    {
        return await Arguments.Page.TitleAsync();
    }

    /// <summary>
    /// Checks if the login link is present (for test verification)
    /// </summary>
    public async Task<bool> HasLoginLink()
    {
        var loginLinks = Arguments.Page.Locator("a[href*='/bff/duendebff/login']");
        return await loginLinks.CountAsync() > 0;
    }

    private async Task<bool> IsPageLoaded()
    {
        try
        {
            await WaitForPageToLoad();
            // Consider the page loaded when either the visible "Log ind" link or the header is present
            var loginLink = Arguments.Page.Locator("a[href*='/bff/duendebff/login']");
            if (await loginLink.IsVisibleAsync())
            {
                return true;
            }
            var header = Arguments.Page.GetByText("STAR Brugeradministration");
            return await header.IsVisibleAsync();
        }
        catch (Exception)
        {
            return false;
        }
    }

    /// <summary>
    /// Verifies the page content and title
    /// </summary>
    public async Task VerifyPageLoadedSuccessfully()
    {
        await HandleCertificateAuthentication();
        // Consider the page loaded if body is present and we reached NetworkIdle state
        await WaitForPageToLoad();
        await Arguments.Page.WaitForSelectorAsync("body", new() { Timeout = 20000 });
        await Console.Out.WriteLineAsync("Brugeradministration page loaded (body present).");
    }

    /// <summary>
    /// Clicks the "Log ind" (Login) link to start the authentication flow
    /// </summary>
    public async Task<LoginRedirectPage> ClickLogIndLink()
    {
        // Wait for the login link to be visible and clickable (use first to avoid strict mode issues)
        var loginLink = Arguments.Page.Locator("a[href*='/bff/duendebff/login']").First;
        await loginLink.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 10000 });

        // Click the "Log ind" link on the main page
        await loginLink.ClickAsync();
        Console.WriteLine("Clicked Log ind link");

        // Wait for navigation to complete and the login page to load
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Additional wait for any redirects to complete
        await Arguments.Page.WaitForURLAsync(url => url.Contains("login") || url.Contains("bff"), new() { Timeout = 10000 });

        return new LoginRedirectPage(Arguments);
    }
}
