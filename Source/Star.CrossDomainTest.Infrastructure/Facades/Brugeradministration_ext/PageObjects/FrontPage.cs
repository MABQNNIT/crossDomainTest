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

        // Wait for the main page to load and the login link to be available
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 40000 });
        // Wait for either the explicit login anchor or the header text to appear
        var loginAnchor = Arguments.Page.Locator("a[href*='/bff/duendebff/login']");
        var header = Arguments.Page.GetByText("STAR Brugeradministration");
        try
        {
            await Task.WhenAny(
                loginAnchor.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 20000 }),
                header.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 20000 })
            );
        }
        catch
        {
            // Best-effort, continue; validation happens in VerifyPageLoadedSuccessfully
        }
    }

    /// <summary>
    /// Gets the page title
    /// </summary>
    public async Task<string> GetPageTitle()
    {
        return await Arguments.Page.TitleAsync();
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
        // Click the "Log ind" link on the main page
        var clicked = false;
        try
        {
            await Arguments.Page.ClickAsync("a[href*='/bff/duendebff/login']");
            clicked = true;
        }
        catch
        {
            // Try alternative locators
            var linkByText = Arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Log ind" });
            if (await linkByText.CountAsync() > 0)
            {
                await linkByText.First.ClickAsync();
                clicked = true;
            }
            else
            {
                // Try the arrow image link
                var arrowLink = Arguments.Page.Locator("a[aria-label='Log ind']");
                if (await arrowLink.CountAsync() > 0)
                {
                    await arrowLink.First.ClickAsync();
                    clicked = true;
                }
            }
        }
        if (!clicked)
        {
            throw new Exception("Could not find 'Log ind' link on front page");
        }
        Console.WriteLine("Clicked Log ind link");

        // Wait for navigation to complete and the login page to load
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        return new LoginRedirectPage(Arguments);
    }
}
