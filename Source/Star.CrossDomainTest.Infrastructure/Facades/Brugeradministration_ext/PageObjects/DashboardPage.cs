using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.UiTest;

namespace Star.CrossDomainTest.Infrastructure.Facades.Brugeradministration_ext.PageObjects;

public class DashboardPage : BrugeradministrationPageObjectBase<DashboardPage>
{
    public DashboardPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
    }

    public override async Task Goto()
    {
        // This page is reached after successful login
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    /// <summary>
    /// Gets the current page URL
    /// </summary>
    public string GetCurrentUrl()
    {
        return Arguments.Page.Url;
    }

    /// <summary>
    /// Gets the page title
    /// </summary>
    public async Task<string> GetPageTitle()
    {
        return await Arguments.Page.TitleAsync();
    }

    /// <summary>
    /// Verifies that the user is successfully logged in
    /// </summary>
    public async Task VerifyLoginSuccess()
    {
        // Wait for the page to fully load
        await WaitForPageToLoad();

        // Verify we're no longer on a login page
        var currentUrl = GetCurrentUrl();
        if (currentUrl.Contains("login") || currentUrl.Contains("auth"))
        {
            throw new Exception($"Login may have failed - still on authentication page: {currentUrl}");
        }

        string title = await GetPageTitle();
        Console.WriteLine($"Login successful! Current page title: {title}");
        Console.WriteLine($"Current URL: {currentUrl}");
    }

    /// <summary>
    /// Checks if a specific element exists on the dashboard (can be used to verify dashboard elements)
    /// </summary>
    public async Task<bool> IsElementVisible(string selector, int timeoutMs = 5000)
    {
        try
        {
            await Arguments.Page.WaitForSelectorAsync(selector, new() { Timeout = timeoutMs });
            return await Arguments.Page.IsVisibleAsync(selector);
        }
        catch (TimeoutException)
        {
            return false;
        }
    }
}
