using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Ui;

namespace Star.CrossDomainTest.Infrastructure.Facades.TaxonomyAdmin_ext.PageObjects;

public class FrontPage : TaxonomyAdminPageObjectBase<FrontPage>
{
    private readonly ILocator _searchInput;
    private readonly ILocator _searchButton;
    private readonly ILocator _resultsTable;
    private readonly ILocator _welcomeHeader;

    public FrontPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _searchInput = Arguments.Page.GetByTestId("searchfield");
        _searchButton = Arguments.Page.GetByTestId("searchbutton");
        _resultsTable = Arguments.Page.GetByTestId("resulttable");
        _welcomeHeader = Arguments.Page.Locator("h1").Filter(new() { HasText = "Velkommen" });
    }

    public override async Task Goto()
    {
        try
        {
            // Navigate to the configured TaxonomyAdmin URL
            await Arguments.Page.GotoAsync(Arguments.BaseUri.ToString());
            await HandleTaxonomyAdminLogin();

            // Wait for the page to reach the expected URL after login
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 60000 });

            await _welcomeHeader.WaitForAsync(new() { Timeout = 60000 });
            await _resultsTable.WaitForAsync(new() { Timeout = 60000 });
        }
        catch (Exception ex)
        {
            throw new Exception($"Exception: {ex.Message}");
        }
    }

    private async Task HandleTaxonomyAdminLogin()
    {
        try
        {
            var certificateLoginButton = Arguments.Page.GetByTestId("btn-login-certifikat");

            await certificateLoginButton.WaitForAsync(new() { Timeout = 30000 });

            var certButtonVisible = await certificateLoginButton.IsVisibleAsync();

            if (certButtonVisible)
            {
                await certificateLoginButton.SafeClickAsync();
                await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 60000 });
            }
            else
            {
                throw new Exception("No login buttons found on the login page.");
            }

            if (Arguments.Page.Url.Contains("choose-organisation"))
            {
                var orgDropdown = Arguments.Page.Locator("input[id=':r0:']");
                var orgSubmitButton = Arguments.Page.Locator("button.button-primary").Filter(new() { HasText = "Login med valgte organisation" });

                await orgDropdown.WaitForAsync(new() { Timeout = 30000 });
                await orgSubmitButton.WaitForAsync(new() { Timeout = 30000 });

                // Click to focus the dropdown
                await orgDropdown.ClickAsync();

                // Type the search term to filter options
                await orgDropdown.TypeAsync("Star DFDG", new() { Delay = 1000 });

                // Wait for the filtered option to appear and select it
                var specificOption = Arguments.Page.Locator("div[id*='react-select']").Filter(new() { HasText = "Star DFDG" });
                await specificOption.WaitForAsync(new() { Timeout = 30000 });
                await specificOption.ClickAsync();

                // Brief delay to allow any UI updates after selection
                await Task.Delay(3000);

                // Wait for the submit button to be visible and enabled
                await orgSubmitButton.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30000 });

                // Click login
                bool clickedSuccessfully = false;
                var postRequestTask = Arguments.Page.WaitForRequestAsync("**/ExternalLogin/Callback**", new() { Timeout = 60000 });
                await orgSubmitButton.ClickAsync(new() { Timeout = 15000 });
                await postRequestTask;

                await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 60000 });
                await Arguments.Page.WaitForURLAsync(url => !url.Contains("choose-organisation"), new() { Timeout = 60000 });
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Exception: {ex.Message}");
        }
    }

    public async Task WaitForPositionsToLoad()
    {
        try
        {
            await _resultsTable.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30000 });
            await Arguments.Page.WaitForSelectorAsync("table[data-testid='resulttable'] tbody tr", new() { Timeout = 30000 });
            var rowCount = await Arguments.Page.Locator("table[data-testid='resulttable'] tbody tr").CountAsync();
            if (rowCount == 0)
            {
                throw new Exception("No rows found in the results table.");
            }
            var firstRowText = await Arguments.Page.Locator("table[data-testid='resulttable'] tbody tr:first-child td:first-child a").TextContentAsync();
            if (string.IsNullOrWhiteSpace(firstRowText))
            {
                throw new Exception("No text found in the first row of the results table.");
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"WaitForPositionsToLoad failed: {ex.Message}");
        }
    }

    public async Task<SearchResultsPage> SearchForPosition(string searchTerm)
    {
        try
        {
            await _searchInput.WaitForAsync(new() { Timeout = 30000 });
            var isSearchInputVisible = await _searchInput.IsVisibleAsync();
            var isSearchInputEnabled = await _searchInput.IsEnabledAsync();
            if (!isSearchInputVisible || !isSearchInputEnabled)
            {
                throw new Exception("Search input is not interactable.");
            }

            await _searchInput.SafeClickAsync();
            await _searchInput.ClearAsync();
            await _searchInput.TypeAsync(searchTerm, new() { Delay = 1000 }); // Slow typing for reliability
            var inputValue = await _searchInput.InputValueAsync();
            if (inputValue != searchTerm)
            {
                throw new Exception($"Failed to set search input value. Expected: {searchTerm}, Actual: {inputValue}");
            }

            await _searchButton.WaitForAsync(new() { Timeout = 30000 });
            var isSearchButtonVisible = await _searchButton.IsVisibleAsync();
            var isSearchButtonEnabled = await _searchButton.IsEnabledAsync();
            var initialRowCount = await Arguments.Page.Locator("table[data-testid='resulttable'] tbody tr").CountAsync();
            var searchRequestTask = Arguments.Page.WaitForRequestAsync("**/bff/EscoStar/occupations**", new() { Timeout = 30000 });
            await _searchButton.SafeClickAsync();
            await Task.Delay(5000); // Wait for table to update
            return new SearchResultsPage(Arguments);
        }
        catch (Exception ex)
        {
            throw new Exception($"SearchForPosition failed: {ex.Message}");
        }
    }

    public async Task ClosePage()
    {
        try
        {
            if (!Arguments.Page.IsClosed)
            {
                await Arguments.Page.CloseAsync();
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"ClosePage failed: {ex.Message}");
        }
    }
}