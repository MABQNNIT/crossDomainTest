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

        // Wait for the main page to load
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 40000 });
    }

    /// <summary>
    /// Gets the page title
    /// </summary>
    public async Task<string> GetPageTitle()
    {
        return await Arguments.Page.TitleAsync();
    }

    /// <summary>
    /// Verifies that the page has loaded successfully
    /// </summary>
    private async Task<bool> IsPageLoaded()
    {
        try
        {
            // Use the base class method for page loading
            await WaitForPageToLoad();

            // Check if the page title is not empty
            string title = await GetPageTitle();
            return !string.IsNullOrEmpty(title);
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
        // Handle certificate authentication if needed
        await HandleCertificateAuthentication();

        bool isLoaded = await IsPageLoaded();
        if (!isLoaded)
        {
            throw new Exception("Brugeradministration page failed to load properly");
        }

        string title = await GetPageTitle();
        await Console.Out.WriteLineAsync($"Brugeradministration page loaded successfully. Title: {title}");
    }

    /// <summary>
    /// Clicks the "Log ind" (Login) link to start the authentication flow
    /// </summary>
    public async Task<LoginRedirectPage> ClickLogIndLink()
    {
        // Click the "Log ind" link on the main page
        await Arguments.Page.ClickAsync("a[href*='/bff/duendebff/login']");
        Console.WriteLine("Clicked Log ind link");

        // Wait for navigation to complete and the login page to load
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        return new LoginRedirectPage(Arguments);
    }
}
