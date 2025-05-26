using System.Threading.Tasks;
using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.Foundation.WebApiCore.TestSuite.Attributes;

namespace Star.CrossDomainTest.Tests.JobAG;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
[Category("UiTest")]
public class JobAGTest : TestBase
{
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task VerifyAmpPortalPageLoads()
    {
        // Initialize Playwright
        var playwright = await Playwright.CreateAsync();
        var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = false // Set to true for headless execution
        });

        var context = await browser.NewContextAsync(new BrowserNewContextOptions
        {
            IgnoreHTTPSErrors = true
        });

        var page = await context.NewPageAsync();

        try
        {
            string ampUrl = "https://amportalt12.startest.dk/";
            await page.GotoAsync(ampUrl);

            // Wait for the page to load completely
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle, new PageWaitForLoadStateOptions
            {
                Timeout = 30000 // 30 seconds
            });

            // Verify the page loaded successfully by checking the title or a key element
            string pageTitle = await page.TitleAsync();

            // Assert that we can see the page (you can customize this verification)
            Assert.That(string.IsNullOrEmpty(pageTitle), Is.False, "Page title should not be empty");
        }
        catch (Exception ex)
        {
            throw;
        }
        finally
        {
            // Clean up resources
            await page.CloseAsync();
            await context.CloseAsync();
            await browser.CloseAsync();
        }
    }
}