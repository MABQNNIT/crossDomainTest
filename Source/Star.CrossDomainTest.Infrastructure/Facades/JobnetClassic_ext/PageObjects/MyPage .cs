using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Ui;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobnetClassic_ext.PageObjects;

public class MyPage : JobnetClassicPageObjectBase<MyPage>
{
    private readonly ILocator _logoutLink;
    private readonly ILocator _closePopupButton;
    private readonly ILocator _plansAndSchedulesLink;

    // Extended timeouts for slow deployment environments
    private const int POPUP_TIMEOUT_MS = 20000; // 20 seconds for popup
    private const int NAVIGATION_TIMEOUT_MS = 60000; // 60 seconds for navigation
    private const int ELEMENT_TIMEOUT_MS = 30000; // 30 seconds for element visibility

    public MyPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _logoutLink = Arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Log ud" });
        _closePopupButton = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Luk vindue" });
        _plansAndSchedulesLink = Arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Planer og Aftaler" });
    }

    public async Task<MyPage> NavigateToMyPage()
    {
        await Arguments.Page.GotoAsync($"{Arguments.BaseUri}CV/Citizen/MyPage", new PageGotoOptions
        {
            WaitUntil = WaitUntilState.NetworkIdle,
            Timeout = NAVIGATION_TIMEOUT_MS
        });

        // Wait for popup to appear if it does, and handle it
        try
        {
            await _closePopupButton.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = POPUP_TIMEOUT_MS
            });

            // Locate and check the "Vis ikke igen" checkbox
            var dontShowAgainCheckbox = Arguments.Page.GetByLabel("Vis ikke igen");
            if (await dontShowAgainCheckbox.IsVisibleAsync())
            {
                await dontShowAgainCheckbox.CheckAsync();
            }

            // Click the close button
            await _closePopupButton.ClickAsync();

            // Wait for the popup to disappear
            await _closePopupButton.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Hidden,
                Timeout = 15000
            });
        }
        catch (TimeoutException)
        {
            // Popup didn't appear within timeout, continue normally
            await Console.Out.WriteLineAsync("No popup appeared on MyPage, continuing...");
        }
        catch (Exception ex)
        {
            // Log the error and throw with more context
            await Console.Out.WriteLineAsync($"Error handling popup on MyPage: {ex.Message}");
            throw new Exception($"Failed to handle popup on MyPage: {ex.Message}", ex);
        }

        // Wait for the page to be fully ready by checking for logout link
        await _logoutLink.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = ELEMENT_TIMEOUT_MS
        });

        return this;
    }

    public Task<PlansAndSchedulesPage> NavigateToPlansAndSchedules()
    {
        return Execute(async arguments =>
        {
            // Wait for the link to be visible and clickable
            await _plansAndSchedulesLink.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = ELEMENT_TIMEOUT_MS
            });

            // Use SafeClickAsync which likely has its own wait logic
            await _plansAndSchedulesLink.SafeClickAsync();

            // Wait for navigation to complete
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new PageWaitForLoadStateOptions
            {
                Timeout = NAVIGATION_TIMEOUT_MS
            });

            return new PlansAndSchedulesPage(arguments);
        });
    }

    public async Task<bool> IsLoggedIn()
    {
        try
        {
            // Use a reasonable timeout for pipeline environments
            // If the element is not found, assume not logged in
            await _logoutLink.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = 15000  // Increased back to 15000 for pipeline reliability
            });

            return await _logoutLink.IsVisibleAsync();
        }
        catch (TimeoutException)
        {
            // Element not found within timeout - user is not logged in
            return false;
        }
        catch (Exception)
        {
            // Any other error - assume not logged in
            return false;
        }
    }

    public async Task Logout()
    {
        if (await IsLoggedIn())
        {
            await _logoutLink.ClickAsync();

            // Wait for logout to complete (page navigation)
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new PageWaitForLoadStateOptions
            {
                Timeout = NAVIGATION_TIMEOUT_MS
            });
        }
    }
}