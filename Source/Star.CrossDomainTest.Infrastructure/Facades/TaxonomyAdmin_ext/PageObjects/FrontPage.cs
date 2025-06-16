using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.TaxonomyAdmin_ext.PageObjects;

public class FrontPage : TaxonomyAdminPageObjectBase<FrontPage>
{
    private readonly ILocator _searchInput;
    private readonly ILocator _searchButton;
    private readonly ILocator _resultsTable;
    private readonly ILocator _welcomeHeader;

    public FrontPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        // Based on the HTML structure from the document
        _searchInput = Arguments.Page.GetByTestId("searchfield");
        _searchButton = Arguments.Page.GetByTestId("searchbutton");
        _resultsTable = Arguments.Page.GetByTestId("resulttable");
        _welcomeHeader = Arguments.Page.Locator("h1").Filter(new() { HasText = "Velkommen" });
    }

    // TaxonomyAdmin needs custom Goto() because it redirects to login page first
    // Unlike LSS which goes directly to authenticated page
    public override async Task Goto()
    {
        // Navigate to the TaxonomyAdmin URL (from config)
        await Arguments.Page.GotoAsync(Arguments.BaseUri.ToString());

        // Handle the login selection page if we get redirected there
        await HandleTaxonomyAdminLogin();

        // Wait for the main page to load
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 30000 });

        // Verify we're on the correct page by checking for the welcome header
        await _welcomeHeader.WaitForAsync(new() { Timeout = 10000 });
    }

    private async Task HandleTaxonomyAdminLogin()
    {
        try
        {
            // Check if we're on the login selection page
            var certificateLoginButton = Arguments.Page.GetByTestId("btn-login-certifikat");
            var testIdpButton = Arguments.Page.GetByTestId("login-button-idp");

            // Wait a moment to see if we're on the login page
            await Task.Delay(2000);

            var certButtonVisible = await certificateLoginButton.IsVisibleAsync();
            var testIdpVisible = await testIdpButton.IsVisibleAsync();

            if (certButtonVisible || testIdpVisible)
            {
                Console.Out.WriteLine("On login selection page...");

                // Prefer certificate login (production-like)
                if (certButtonVisible)
                {
                    Console.Out.WriteLine("Clicking certificate login button...");
                    await certificateLoginButton.ClickAsync();
                }
                else if (testIdpVisible)
                {
                    Console.Out.WriteLine("Clicking Test IDP button...");
                    await testIdpButton.ClickAsync();
                }

                // Wait for authentication to complete and redirect back
                Console.Out.WriteLine("Waiting for authentication to complete...");
                await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 30000 });

                // Additional wait for page to stabilize
                await Task.Delay(3000);

                Console.Out.WriteLine($"Current URL after auth: {Arguments.Page.Url}");
            }
            else
            {
                Console.Out.WriteLine("No login buttons found - assuming already authenticated");
            }
        }
        catch (Exception ex)
        {
            Console.Out.WriteLine($"Login handling failed: {ex.Message}");
            // Continue anyway
        }
    }

    public async Task WaitForPositionsToLoad()
    {
        // Wait for the results table to be visible and populated
        await _resultsTable.WaitForAsync(new() { Timeout = 15000 });

        // Wait for at least one table row to be present (excluding header)
        await Arguments.Page.WaitForSelectorAsync("table[data-testid='resulttable'] tbody tr",
            new() { Timeout = 10000 });

        // Additional wait to ensure all data is loaded
        await Task.Delay(2000);
    }

    public Task<SearchResultsPage> SearchForPosition(string searchTerm)
    {
        return Execute(async arguments =>
        {
            // Clear and fill the search input
            await _searchInput.ClearAsync();
            await _searchInput.FillAsync(searchTerm);

            // Click the search button
            await _searchButton.ClickAsync();

            // Wait for search results to load
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 10000 });

            // Return search results page
            return new SearchResultsPage(arguments);
        });
    }

    public async Task<bool> IsPageLoaded()
    {
        try
        {
            await _welcomeHeader.WaitForAsync(new() { Timeout = 5000 });
            await _resultsTable.WaitForAsync(new() { Timeout = 5000 });
            return true;
        }
        catch
        {
            return false;
        }
    }
}