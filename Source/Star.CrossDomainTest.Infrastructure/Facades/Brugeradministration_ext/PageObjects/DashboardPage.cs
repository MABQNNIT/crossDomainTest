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

    /// <summary>
    /// Performs a basic search by name
    /// </summary>
    public async Task SearchByName(string name)
    {
        await Arguments.Page.FillAsync("input[placeholder*='Søg på brugerens']", name);
        await Arguments.Page.ClickAsync("button:has-text('Søg')");
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        Console.WriteLine($"Searched for name: {name}");
    }

    /// <summary>
    /// Performs a basic search by email
    /// </summary>
    public async Task SearchByEmail(string email)
    {
        await Arguments.Page.FillAsync("input[placeholder*='Søg efter e-mail']", email);
        await Arguments.Page.ClickAsync("button:has-text('Søg')");
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        Console.WriteLine($"Searched for email: {email}");
    }

    /// <summary>
    /// Clicks the "Show advanced search" button
    /// </summary>
    public async Task ShowAdvancedSearch()
    {
        await Arguments.Page.ClickAsync("button:has-text('Vis avanceret søgning')");
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        Console.WriteLine("Opened advanced search");
    }

    /// <summary>
    /// Gets the number of search results
    /// </summary>
    public async Task<int> GetSearchResultCount()
    {
        var rows = await Arguments.Page.Locator("table tbody tr").CountAsync();
        Console.WriteLine($"Found {rows} search results");
        return rows;
    }

    /// <summary>
    /// Verifies that search results contain expected text
    /// </summary>
    public async Task VerifySearchResultsContain(string expectedText)
    {
        var tableContent = await Arguments.Page.Locator("table").InnerTextAsync();
        if (!tableContent.Contains(expectedText, StringComparison.OrdinalIgnoreCase))
        {
            throw new Exception($"Search results do not contain expected text: {expectedText}");
        }
        Console.WriteLine($"Verified search results contain: {expectedText}");
    }

    /// <summary>
    /// Clicks the reset button to clear search
    /// </summary>
    public async Task ResetSearch()
    {
        await Arguments.Page.ClickAsync("button:has-text('Nulstil')");
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        Console.WriteLine("Reset search");
    }

    /// <summary>
    /// Clicks on a user in the search results by name
    /// </summary>
    public async Task ClickUserByName(string userName)
    {
        await Arguments.Page.ClickAsync($"a:has-text('{userName}')");
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        Console.WriteLine($"Clicked on user: {userName}");
    }

    /// <summary>
    /// Verifies the logged-in user information in the header
    /// </summary>
    public async Task<string> GetLoggedInUserInfo()
    {
        var userInfo = await Arguments.Page.Locator("nav[aria-label='Brugerinformation'] p").InnerTextAsync();
        Console.WriteLine($"Logged in as: {userInfo}");
        return userInfo;
    }

    /// <summary>
    /// Navigates to a user's details page by clicking on their name in search results
    /// </summary>
    public async Task<UserDetailsPage> NavigateToUserDetails(string userName)
    {
        await ClickUserByName(userName);
        var userDetailsPage = new UserDetailsPage(Arguments);
        await userDetailsPage.VerifyPageLoadedSuccessfully();
        return userDetailsPage;
    }
}
