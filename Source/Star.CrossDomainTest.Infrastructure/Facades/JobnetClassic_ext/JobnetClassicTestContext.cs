using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Facades.JobnetClassic_ext.PageObjects;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobnetClassic_ext;

public class JobnetClassicTestContext
{
    private readonly UiTestArguments _arguments;

    // Extended timeouts for slow deployment environments
    private const int NAVIGATION_TIMEOUT_MS = 60000; // 60 seconds
    private const int ELEMENT_TIMEOUT_MS = 30000; // 30 seconds

    public JobnetClassicTestContext(UiTestArguments arguments)
    {
        _arguments = arguments;
    }

    public async Task<FrontPage> NavigateToFrontPage()
    {
        // Navigate with extended timeout and wait for page to be fully loaded
        await _arguments.Page.GotoAsync(_arguments.BaseUri.ToString(), new PageGotoOptions
        {
            WaitUntil = WaitUntilState.NetworkIdle,
            Timeout = NAVIGATION_TIMEOUT_MS
        });

        // Additional wait to ensure the page is ready for interaction
        await _arguments.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);

        // Wait for a specific element that indicates the page is ready
        // For example, wait for the available positions counter to be visible
        await _arguments.Page.Locator("#NoAvailablePositions").WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = ELEMENT_TIMEOUT_MS
        });

        return new FrontPage(_arguments);
    }

    public async Task<LoginPage> NavigateToLoginPage()
    {
        // Navigate to the base URL with proper wait conditions
        await _arguments.Page.GotoAsync(_arguments.BaseUri.ToString(), new PageGotoOptions
        {
            WaitUntil = WaitUntilState.NetworkIdle,
            Timeout = NAVIGATION_TIMEOUT_MS
        });

        // Wait for the page to be ready
        await _arguments.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);

        // Locate the login link
        var loginLink = _arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Har du ikke MitID? Gå til log" });

        // Wait for the link to be visible and clickable
        await loginLink.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = ELEMENT_TIMEOUT_MS
        });

        // Click the link
        await loginLink.ClickAsync();

        // Wait for navigation to complete after clicking
        await _arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new PageWaitForLoadStateOptions
        {
            Timeout = NAVIGATION_TIMEOUT_MS
        });

        // Optionally wait for a specific element on the login page to ensure it's loaded
        // For example, wait for the username input field
        await _arguments.Page.GetByRole(AriaRole.Textbox, new() { Name = "Indtast brugernavn" })
            .WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = ELEMENT_TIMEOUT_MS
            });

        return new LoginPage(_arguments);
    }
}