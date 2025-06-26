using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Ui;

public static class PlaywrightExtensions
{
    public static ILocator GetById(this IPage page, string id)
    {
        return page.Locator($"#{id}");
    }

    public static ILocator GetByName(this IPage page, string name)
    {
        return page.Locator($"[name='{name}']");
    }

    public static async Task SafeClickAsync(this ILocator locator, int timeoutMs = 10000, WaitForSelectorState? state = null)
    {
        try
        {
            await locator.WaitForAsync(new LocatorWaitForOptions
            {
                Timeout = timeoutMs,
                State = state
            });
            await locator.ClickAsync();
        }
        catch (TimeoutException)
        {
            string fileName = $"timeout_{DateTime.Now:yyyyMMdd_HHmmss}.png";

            await locator.Page.ScreenshotAsync(new() { Path = fileName, FullPage = true });
            Console.WriteLine($"[SafeClickByRoleAsync] Timeout - screenshot saved to {fileName}");
            throw;
        }
    }
}