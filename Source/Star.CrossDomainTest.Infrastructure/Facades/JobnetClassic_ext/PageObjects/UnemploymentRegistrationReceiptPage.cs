using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobnetClassic_ext.PageObjects;

public class UnemploymentRegistrationReceiptPage : JobnetClassicPageObjectBase<UnemploymentRegistrationReceiptPage>
{
    private readonly ILocator _successHeading;
    private readonly ILocator _frontPageLink;

    public UnemploymentRegistrationReceiptPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _successHeading = Arguments.Page.GetByRole(AriaRole.Heading, new() { Name = "Du har tilmeldt dig som ledig - Kvittering" });
        _frontPageLink = Arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Til 'Forsiden'" });
    }

    public async Task<bool> IsRegistrationSuccessful()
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
        // Look for the date in the receipt
        var dateElement = Arguments.Page.Locator("span:has-text('Dato:')");
        return await dateElement.TextContentAsync() ?? "";
    }

    public Task<MyPage> ReturnToFrontPage()
    {
        return Execute(async arguments =>
        {
            const int maxRetries = 3;
            Exception? lastException = null;

            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                try
                {
                    Console.WriteLine($"🔄 Attempt {attempt}: Returning to front page...");
                    
                    // Wait for front page link to be available
                    await _frontPageLink.WaitForAsync(new LocatorWaitForOptions
                    {
                        State = WaitForSelectorState.Visible,
                        Timeout = 30000
                    });

                    await _frontPageLink.ClickAsync();

                    // Wait for proper navigation completion instead of arbitrary Task.Delay
                    await arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new()
                    {
                        Timeout = 45000 // Extended timeout for pipeline environments
                    });

                    // Verify we're actually on the front page by checking for expected elements
                    var logoutLink = arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Log ud" });
                    await logoutLink.WaitForAsync(new LocatorWaitForOptions
                    {
                        State = WaitForSelectorState.Visible,
                        Timeout = 30000
                    });

                    Console.WriteLine("✅ Successfully returned to front page");
                    return new MyPage(arguments);
                }
                catch (Exception ex)
                {
                    lastException = ex;
                    if (attempt < maxRetries)
                    {
                        Console.WriteLine($"⚠️ Attempt {attempt} failed to return to front page: {ex.Message}. Retrying in 2 seconds...");
                        await arguments.Page.WaitForTimeoutAsync(2000);
                    }
                }
            }

            Console.WriteLine($"❌ Failed to return to front page after {maxRetries} attempts");
            throw new Exception($"Failed to return to front page after {maxRetries} attempts. Last error: {lastException?.Message}", lastException);
        });
    }
}
