using Microsoft.Playwright;
namespace Star.CrossDomainTest.Infrastructure.Facades.JobnetClassic_ext.PageObjects;
public class UnemploymentDeregistrationReceiptPage : JobnetClassicPageObjectBase<UnemploymentDeregistrationReceiptPage>
{
    private readonly ILocator _successHeading;
    private readonly ILocator _frontPageLink;

    // Extended timeouts for slow deployment environments
    private const int POPUP_TIMEOUT_MS = 20000; // 20 seconds for popup
    private const int NAVIGATION_TIMEOUT_MS = 60000; // 60 seconds for navigation
    private const int ELEMENT_TIMEOUT_MS = 30000; // 30 seconds for element visibility
    public UnemploymentDeregistrationReceiptPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _successHeading = Arguments.Page.GetByRole(AriaRole.Heading, new() { Name = "Afmeld dig jobcentret - Kvittering" });
        _frontPageLink = Arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Til 'Forsiden'" });
    }
    public async Task<bool> IsDeregistrationSuccessful()
    {
        try
        {
            return await _successHeading.IsVisibleAsync();
        }
        catch (Exception)
        {
            return false;
        }
    }
    public async Task<string> GetReceiptDate()
    {
        var dateElement = Arguments.Page.Locator("span:has-text('Dato:')");
        return await dateElement.TextContentAsync() ?? "";
    }
    public Task<MyPage> ReturnToFrontPage()
    {
        return Execute(async arguments =>
        {
            // Directly navigate to MyPage URL instead of clicking the link
            await arguments.Page.GotoAsync($"{arguments.BaseUri}CV/Citizen/MyPage", new PageGotoOptions
            {
                WaitUntil = WaitUntilState.NetworkIdle,
                Timeout = NAVIGATION_TIMEOUT_MS
            });
            // Handle potential popup
            var closePopupButton = arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Luk vindue" });
            try
            {
                await closePopupButton.WaitForAsync(new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = POPUP_TIMEOUT_MS
                });
                // Locate and check the "Vis ikke igen" checkbox
                var dontShowAgainCheckbox = arguments.Page.GetByLabel("Vis ikke igen");
                if (await dontShowAgainCheckbox.IsVisibleAsync())
                {
                    await dontShowAgainCheckbox.CheckAsync();
                }
                // Click the close button
                await closePopupButton.ClickAsync();
                // Wait for the popup to disappear
                await closePopupButton.WaitForAsync(new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Hidden,
                    Timeout = 15000
                });
            }
            catch (TimeoutException)
            {
                // Popup didn't appear within timeout, continue normally
                await Console.Out.WriteLineAsync("No popup appeared after returning to front page, continuing...");
            }
            catch (Exception ex)
            {
                // Log the error and throw with more context
                await Console.Out.WriteLineAsync($"Error handling popup after returning to front page: {ex.Message}");
                throw new Exception($"Failed to handle popup after returning to front page: {ex.Message}", ex);
            }
            // Wait for the page to be fully ready by checking for logout link
            var logoutLink = arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Log ud" });
            await logoutLink.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = ELEMENT_TIMEOUT_MS
            });
            return new MyPage(arguments);
        });
    }
}