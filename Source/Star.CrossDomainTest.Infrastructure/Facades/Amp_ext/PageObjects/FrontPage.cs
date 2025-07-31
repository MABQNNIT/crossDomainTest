using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.AmpPortal_ext.PageObjects;

public class FrontPage : AmpPortalPageObjectBase<FrontPage>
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
            throw new Exception("AMP Portal page failed to load properly");
        }

        string title = await GetPageTitle();
        await Console.Out.WriteLineAsync($"AMP Portal page loaded successfully. Title: {title}");
    }
}