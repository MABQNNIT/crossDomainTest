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
        _searchInput = Arguments.Page.GetByTestId("searchfield");
        _searchButton = Arguments.Page.GetByTestId("searchbutton");
        _resultsTable = Arguments.Page.GetByTestId("resulttable");
        _welcomeHeader = Arguments.Page.Locator("h1").Filter(new() { HasText = "Velkommen" });
    }

    public override async Task Goto()
    {
        try
        {
            await Arguments.Page.GotoAsync(Arguments.BaseUri.ToString());
            await HandleTaxonomyAdminLogin();

            await Arguments.Page.WaitForURLAsync("https://taxonomyadmint12.starcloud.dk/opdateret", new() { WaitUntil = WaitUntilState.NetworkIdle, Timeout = 60000 });
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 60000 });
            await Task.Delay(5000);

            await _welcomeHeader.WaitForAsync(new() { Timeout = 30000 });
            await _resultsTable.WaitForAsync(new() { Timeout = 30000 });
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
            var testIdpButton = Arguments.Page.GetByTestId("login-button-idp");

            await certificateLoginButton.WaitForAsync(new() { Timeout = 10000 });
            var certButtonVisible = await certificateLoginButton.IsVisibleAsync();
            var testIdpVisible = await testIdpButton.IsVisibleAsync();

            if (certButtonVisible)
            {
                await certificateLoginButton.SafeClickAsync();
                await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 60000 });
            }
            else if (testIdpVisible)
            {
                await testIdpButton.SafeClickAsync();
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

                await orgDropdown.WaitForAsync(new() { Timeout = 15000 });
                await orgSubmitButton.WaitForAsync(new() { Timeout = 15000 });

                var isButtonEnabled = await orgSubmitButton.IsEnabledAsync();
                var isButtonVisible = await orgSubmitButton.IsVisibleAsync();
                var buttonHtml = await orgSubmitButton.GetAttributeAsync("outerHTML");

                await orgDropdown.ClickAsync();
                await orgDropdown.TypeAsync("Star StarTools");
                var starToolsOption = Arguments.Page.Locator("div[id*='react-select']").Filter(new() { HasText = "Star StarTools" });
                await starToolsOption.WaitForAsync(new() { Timeout = 10000 });
                await starToolsOption.ClickAsync();

                var options = await Arguments.Page.Locator("div[id*='react-select']").AllInnerTextsAsync();

                var orgCodeValue = await Arguments.Page.Locator("input[name='organisationCode']").GetAttributeAsync("value");
                if (orgCodeValue != "25")
                {
                    throw new Exception($"Unexpected organisation code: {orgCodeValue}, expected 25.");
                }

                for (int i = 0; i < 3; i++)
                {
                    try
                    {
                        await orgSubmitButton.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 15000 });
                        if (await orgSubmitButton.IsEnabledAsync())
                        {
                            var postRequestTask = Arguments.Page.WaitForRequestAsync("**/ExternalLogin/Callback**", new() { Timeout = 60000 });
                            await orgSubmitButton.ClickAsync(new() { Force = true, Timeout = 15000 });
                            var postRequest = await postRequestTask;
                            break;
                        }
                        await Task.Delay(2000);
                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            await Arguments.Page.EvaluateAsync("() => document.querySelector('button.button-primary').click()");
                            var postRequestTask = Arguments.Page.WaitForRequestAsync("**/ExternalLogin/Callback**", new() { Timeout = 30000 });
                            var postRequest = await postRequestTask;
                            break;
                        }
                        catch (Exception jsEx)
                        {
                            if (i == 2) throw;
                        }
                        await Task.Delay(2000);
                    }
                }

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
            await Arguments.Page.WaitForSelectorAsync("table[data-testid='resulttable'] tbody tr", new() { Timeout = 15000 });
            await Task.Delay(5000); // Wait for content to fully load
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
            await _searchInput.WaitForAsync(new() { Timeout = 15000 });
            var isSearchInputVisible = await _searchInput.IsVisibleAsync();
            var isSearchInputEnabled = await _searchInput.IsEnabledAsync();
            if (!isSearchInputVisible || !isSearchInputEnabled)
            {
                throw new Exception("Search input is not interactable.");
            }

            await _searchInput.SafeClickAsync();
            await _searchInput.ClearAsync();
            await _searchInput.TypeAsync(searchTerm, new() { Delay = 100 }); // Slow typing for reliability
            var inputValue = await _searchInput.InputValueAsync();
            if (inputValue != searchTerm)
            {
                throw new Exception($"Failed to set search input value. Expected: {searchTerm}, Actual: {inputValue}");
            }

            await _searchButton.WaitForAsync(new() { Timeout = 15000 });
            var isSearchButtonVisible = await _searchButton.IsVisibleAsync();
            var isSearchButtonEnabled = await _searchButton.IsEnabledAsync();
            var initialRowCount = await Arguments.Page.Locator("table[data-testid='resulttable'] tbody tr").CountAsync();
            var searchRequestTask = Arguments.Page.WaitForRequestAsync("**/bff/EscoStar/occupations**", new() { Timeout = 15000 });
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