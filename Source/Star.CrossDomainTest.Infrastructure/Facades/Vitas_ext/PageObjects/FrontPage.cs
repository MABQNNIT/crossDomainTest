using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Ui;

namespace Star.CrossDomainTest.Infrastructure.Facades.Vitas_ext.PageObjects;

public class FrontPage : VitasPageObjectBase<FrontPage>
{
    public FrontPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
    }

    public async Task AcceptCookies()
    {
        try
        {
            // Wait for cookie popup and accept all cookies
            var acceptCookiesButton = Arguments.Page.Locator("#cc-b-acceptall");
            await acceptCookiesButton.WaitForAsync(new() { Timeout = 10000 });

            // Make sure it's visible and clickable
            await acceptCookiesButton.SafeClickAsync();

            // Wait for popup to disappear
            await Arguments.Page.WaitForTimeoutAsync(2000);
        }
        catch (TimeoutException)
        {
            // Cookie popup might not appear or already handled, continue
            await Console.Out.WriteLineAsync("Cookie popup not found or already handled");
        }
    }

    public Task<int> GetSendteKlagerCount()
    {
        return Execute(async arguments =>
        {
            // Wait for page to load
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 15000 });

            // Look for the specific table row containing "Sendte kladder" as the row name
            var sendteKladderRow = Arguments.Page.Locator("tr").Filter(new() { HasText = "Sendte kladder" });
            await sendteKladderRow.WaitForAsync(new() { Timeout = 10000 });

            // Find the dashboard cell with the number - it should be in the first link after the row name
            var dashboardCell = sendteKladderRow.Locator(".dashboardCellValue").First;
            var textContent = await dashboardCell.TextContentAsync();

            // Extract number from text using regex
            var match = Regex.Match(textContent ?? "", @"\d+");
            if (match.Success)
            {
                return int.Parse(match.Value);
            }

            throw new Exception($"Could not find count for 'Sendte kladder'. Text found: {textContent}");
        });
    }

    public Task<int> GetTillaegsbevllingerCount()
    {
        return Execute(async arguments =>
        {
            // Wait for page to load
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 15000 });

            // Look for the specific table row containing "Tillægsbevillinger"
            var tillaegsbevllingerRow = Arguments.Page.Locator("tr").Filter(new() { HasText = "Tillægsbevillinger" });
            await tillaegsbevllingerRow.WaitForAsync(new() { Timeout = 10000 });

            // Find the dashboard cell with the number - it should be in the first link after the row name
            var dashboardCell = tillaegsbevllingerRow.Locator(".dashboardCellValue").First;
            var textContent = await dashboardCell.TextContentAsync();

            // Extract number from text using regex
            var match = Regex.Match(textContent ?? "", @"\d+");
            if (match.Success)
            {
                return int.Parse(match.Value);
            }

            throw new Exception($"Could not find count for 'Tillægsbevillinger'. Text found: {textContent}");
        });
    }

    public Task<bool> IsFrontPageVisible()
    {
        return Execute(async arguments =>
        {
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 15000 });
            var oversigtHeading = Arguments.Page.GetByRole(AriaRole.Heading, new() { Name = "Oversigt" });
            await oversigtHeading.WaitForAsync(new() { Timeout = 10000 });
            return await oversigtHeading.IsVisibleAsync();
        });
    }
}