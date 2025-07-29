using Microsoft.Playwright;
using System;
using System.Threading.Tasks;
using System.Web;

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
        Console.Out.WriteLine(uiTestArguments.Page.ContentAsync().GetAwaiter().GetResult());
    }

    public override async Task Goto()
    {
        try
        {
            await Console.Out.WriteLineAsync($"Starting Goto(). Initial URL: {Arguments.Page.Url}");

            Arguments.Page.Dialog += async (_, dialog) =>
            {
                await Console.Out.WriteLineAsync($"Dialog: {dialog.Type} - {dialog.Message}");
                await dialog.AcceptAsync();
            };

            var baseUri = new Uri(Arguments.BaseUri.ToString());
            var query = HttpUtility.ParseQueryString(baseUri.Query);
            var returnUrl = query["returnUrl"] ?? "/opdateret";
            var uriBuilder = new UriBuilder("https://identityservert12.starcloud.dk")
            {
                Path = "/ExternalLogin/Challenge",
                Query = $"scheme=certificate&returnUrl={Uri.EscapeDataString(returnUrl)}"
            };
            string certLoginUrl = uriBuilder.ToString();
            await Console.Out.WriteLineAsync($"Attempting direct navigation to: {certLoginUrl}");

            var response = await Arguments.Page.GotoAsync(certLoginUrl, new() { WaitUntil = WaitUntilState.NetworkIdle, Timeout = 60000 });

            await Console.Out.WriteLineAsync($"Direct nav response: Status={response?.Status}, URL={response?.Url}");
            if (response != null)
            {
                var headers = await response.AllHeadersAsync();
                await Console.Out.WriteLineAsync($"Response headers: {string.Join("; ", headers.Select(h => $"{h.Key}: {h.Value}"))}");
            }

            await Task.Delay(5000);

            if (await _welcomeHeader.IsVisibleAsync(new() { Timeout = 15000 }) && await _resultsTable.IsVisibleAsync(new() { Timeout = 15000 }))
            {
                await Console.Out.WriteLineAsync("Direct auth succeeded. On authenticated page.");
                await Console.Out.WriteLineAsync($"Current URL: {Arguments.Page.Url}");
                return;
            }

            await Console.Out.WriteLineAsync("Direct auth failed. Falling back to login page...");
            await Arguments.Page.GotoAsync(Arguments.BaseUri.ToString());
            await Console.Out.WriteLineAsync($"Page content after base nav: {await Arguments.Page.ContentAsync()}");
            await HandleTaxonomyAdminLogin();

            await Arguments.Page.WaitForURLAsync("https://taxonomyadmint12.starcloud.dk/opdateret", new() { WaitUntil = WaitUntilState.NetworkIdle, Timeout = 60000 });
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 60000 });
            await Task.Delay(5000);

            await _welcomeHeader.WaitForAsync(new() { Timeout = 30000 });
            await _resultsTable.WaitForAsync(new() { Timeout = 30000 });
            await Console.Out.WriteLineAsync($"Current URL after auth: {Arguments.Page.Url}");
        }
        catch (Exception ex)
        {
            await Console.Out.WriteLineAsync($"Goto failed: {ex.Message}");
            try
            {
                await Console.Out.WriteLineAsync($"Final page content: {await Arguments.Page.ContentAsync()}");
            }
            catch (Exception contentEx)
            {
                await Console.Out.WriteLineAsync($"Failed to retrieve final page content: {contentEx.Message}");
            }
            throw;
        }
    }

    private async Task HandleTaxonomyAdminLogin()
    {
        try
        {
            await Console.Out.WriteLineAsync($"HandleTaxonomyAdminLogin started. Page content: {await Arguments.Page.ContentAsync()}");

            Arguments.Page.Request += async (_, req) =>
            {
                await Console.Out.WriteLineAsync($"Request to: {req.Url}");
            };
            Arguments.Page.Response += async (_, res) =>
            {
                await Console.Out.WriteLineAsync($"Response from: {res.Url} (Status: {res.Status})");
                if (res.Status >= 300 && res.Status < 400)
                {
                    var location = await res.HeaderValueAsync("location");
                    await Console.Out.WriteLineAsync($"Redirect to: {location}");
                }
            };
            Arguments.Page.PageError += async (_, error) =>
            {
                await Console.Out.WriteLineAsync($"Page error: {error}");
            };

            var certificateLoginButton = Arguments.Page.GetByTestId("btn-login-certifikat");
            var testIdpButton = Arguments.Page.GetByTestId("login-button-idp");

            await certificateLoginButton.WaitForAsync(new() { Timeout = 10000 });
            var certButtonVisible = await certificateLoginButton.IsVisibleAsync();
            var testIdpVisible = await testIdpButton.IsVisibleAsync();

            await Console.Out.WriteLineAsync($"Cert button visible: {certButtonVisible}, Test IDP button visible: {testIdpVisible}");

            if (certButtonVisible)
            {
                await Console.Out.WriteLineAsync("Clicking certificate login button...");
                await certificateLoginButton.SafeClickAsync();
                await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 60000 });
                await Console.Out.WriteLineAsync($"URL after cert button click: {Arguments.Page.Url}");
            }
            else if (testIdpVisible)
            {
                await Console.Out.WriteLineAsync("Clicking Test IDP button as fallback...");
                await testIdpButton.SafeClickAsync();
                await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 60000 });
                await Console.Out.WriteLineAsync($"URL after IDP button click: {Arguments.Page.Url}");
            }
            else
            {
                await Console.Out.WriteLineAsync($"No login buttons found. Current URL: {Arguments.Page.Url}");
                await Console.Out.WriteLineAsync($"Page content: {await Arguments.Page.ContentAsync()}");
                throw new Exception("No login buttons found on the login page.");
            }

            if (Arguments.Page.Url.Contains("choose-organisation"))
            {
                await Console.Out.WriteLineAsync("Detected organization selection page. Handling dropdown...");

                var orgDropdown = Arguments.Page.Locator("input[id=':r0:']");
                var orgSubmitButton = Arguments.Page.Locator("button.button-primary").Filter(new() { HasText = "Login med valgte organisation" });

                await orgDropdown.WaitForAsync(new() { Timeout = 15000 });
                await orgSubmitButton.WaitForAsync(new() { Timeout = 15000 });

                var isButtonEnabled = await orgSubmitButton.IsEnabledAsync();
                var isButtonVisible = await orgSubmitButton.IsVisibleAsync();
                await Console.Out.WriteLineAsync($"Submit button enabled: {isButtonEnabled}, visible: {isButtonVisible}");
                var buttonHtml = await orgSubmitButton.GetAttributeAsync("outerHTML");
                await Console.Out.WriteLineAsync($"Submit button HTML: {buttonHtml}");

                await Console.Out.WriteLineAsync("Selecting 'Star StarTools'...");
                await orgDropdown.ClickAsync();
                await orgDropdown.TypeAsync("Star StarTools");
                var starToolsOption = Arguments.Page.Locator("div[id*='react-select']").Filter(new() { HasText = "Star StarTools" });
                await starToolsOption.WaitForAsync(new() { Timeout = 10000 });
                await starToolsOption.ClickAsync();

                var options = await Arguments.Page.Locator("div[id*='react-select']").AllInnerTextsAsync();
                await Console.Out.WriteLineAsync($"Available dropdown options: {string.Join(", ", options)}");

                var orgCodeValue = await Arguments.Page.Locator("input[name='organisationCode']").GetAttributeAsync("value");
                await Console.Out.WriteLineAsync($"Organisation code value: {orgCodeValue}");
                if (orgCodeValue != "25")
                {
                    throw new Exception($"Unexpected organisation code: {orgCodeValue}, expected 25.");
                }

                await Console.Out.WriteLineAsync("Clicking 'Login med valgte organisation'...");
                var isButtonClickable = await Arguments.Page.EvaluateAsync<bool>("() => !!document.elementFromPoint(100, 100).closest('button.button-primary')");
                await Console.Out.WriteLineAsync($"Button is clickable: {isButtonClickable}");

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
                            await Console.Out.WriteLineAsync($"POST request sent to: {postRequest.Url}");
                            break;
                        }
                        await Console.Out.WriteLineAsync($"Submit button not enabled on attempt {i + 1}. Retrying...");
                        await Task.Delay(2000);
                    }
                    catch (Exception ex)
                    {
                        await Console.Out.WriteLineAsync($"Submit button click failed on attempt {i + 1}: {ex.Message}");
                        try
                        {
                            await Arguments.Page.EvaluateAsync("() => document.querySelector('button.button-primary').click()");
                            await Console.Out.WriteLineAsync("Attempted JavaScript click.");
                            var postRequestTask = Arguments.Page.WaitForRequestAsync("**/ExternalLogin/Callback**", new() { Timeout = 30000 });
                            var postRequest = await postRequestTask;
                            await Console.Out.WriteLineAsync($"POST request sent to: {postRequest.Url}");
                            break;
                        }
                        catch (Exception jsEx)
                        {
                            await Console.Out.WriteLineAsync($"JavaScript click failed: {jsEx.Message}");
                            if (i == 2) throw;
                        }
                        await Task.Delay(2000);
                    }
                }

                await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 60000 });
                await Arguments.Page.WaitForURLAsync(url => !url.Contains("choose-organisation"), new() { Timeout = 60000 });
                await Console.Out.WriteLineAsync($"URL after org selection: {Arguments.Page.Url}");
            }
        }
        catch (Exception ex)
        {
            await Console.Out.WriteLineAsync($"Login handling failed: {ex.Message}");
            await Console.Out.WriteLineAsync($"Current URL: {Arguments.Page.Url}");
            try
            {
                await Console.Out.WriteLineAsync($"Page content: {await Arguments.Page.ContentAsync()}");
            }
            catch (Exception contentEx)
            {
                await Console.Out.WriteLineAsync($"Failed to retrieve page content: {contentEx.Message}");
            }
            throw;
        }
    }

    public async Task WaitForPositionsToLoad()
    {
        try
        {
            await Console.Out.WriteLineAsync("Waiting for positions to load...");
            await _resultsTable.WaitForAsync(new() { Timeout = 30000 });
            await Arguments.Page.WaitForSelectorAsync("table[data-testid='resulttable'] tbody tr", new() { Timeout = 15000 });
            await Task.Delay(5000); // Wait for content to fully load
            var rowCount = await Arguments.Page.Locator("table[data-testid='resulttable'] tbody tr").CountAsync();
            await Console.Out.WriteLineAsync($"Found {rowCount} rows in results table.");
            if (rowCount == 0)
            {
                throw new Exception("No rows found in the results table.");
            }
            var firstRowText = await Arguments.Page.Locator("table[data-testid='resulttable'] tbody tr:first-child td:first-child a").TextContentAsync();
            await Console.Out.WriteLineAsync($"First row text: {firstRowText}");
            if (string.IsNullOrWhiteSpace(firstRowText))
            {
                throw new Exception("No text found in the first row of the results table.");
            }
        }
        catch (Exception ex)
        {
            await Console.Out.WriteLineAsync($"WaitForPositionsToLoad failed: {ex.Message}");
            try
            {
                await Console.Out.WriteLineAsync($"Table HTML: {await Arguments.Page.Locator("table[data-testid='resulttable']").InnerHTMLAsync()}");
            }
            catch (Exception tableEx)
            {
                await Console.Out.WriteLineAsync($"Failed to retrieve table HTML: {tableEx.Message}");
            }
            throw;
        }
    }

    public async Task<SearchResultsPage> SearchForPosition(string searchTerm)
    {
        try
        {
            await Console.Out.WriteLineAsync($"Searching for position: {searchTerm}");
            await _searchInput.WaitForAsync(new() { Timeout = 15000 });
            var isSearchInputVisible = await _searchInput.IsVisibleAsync();
            var isSearchInputEnabled = await _searchInput.IsEnabledAsync();
            await Console.Out.WriteLineAsync($"Search input visible: {isSearchInputVisible}, enabled: {isSearchInputEnabled}");
            if (!isSearchInputVisible || !isSearchInputEnabled)
            {
                throw new Exception("Search input is not interactable.");
            }

            await _searchInput.SafeClickAsync();
            await _searchInput.ClearAsync();
            await _searchInput.TypeAsync(searchTerm, new() { Delay = 100 }); // Slow typing for reliability
            var inputValue = await _searchInput.InputValueAsync();
            await Console.Out.WriteLineAsync($"Search input value: {inputValue}");
            if (inputValue != searchTerm)
            {
                throw new Exception($"Failed to set search input value. Expected: {searchTerm}, Actual: {inputValue}");
            }

            await _searchButton.WaitForAsync(new() { Timeout = 15000 });
            var isSearchButtonVisible = await _searchButton.IsVisibleAsync();
            var isSearchButtonEnabled = await _searchButton.IsEnabledAsync();
            await Console.Out.WriteLineAsync($"Search button visible: {isSearchButtonVisible}, enabled: {isSearchButtonEnabled}");
            var initialRowCount = await Arguments.Page.Locator("table[data-testid='resulttable'] tbody tr").CountAsync();
            await Console.Out.WriteLineAsync($"Initial row count before search: {initialRowCount}");

            await _searchButton.SafeClickAsync();
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 10000 });
            await Task.Delay(5000); // Wait for table to update
            var finalRowCount = await Arguments.Page.Locator("table[data-testid='resulttable'] tbody tr").CountAsync();
            await Console.Out.WriteLineAsync($"Row count after search: {finalRowCount}");
            await Console.Out.WriteLineAsync("Search completed.");
            return new SearchResultsPage(Arguments);
        }
        catch (Exception ex)
        {
            await Console.Out.WriteLineAsync($"SearchForPosition failed: {ex.Message}");
            try
            {
                await Console.Out.WriteLineAsync($"Page HTML: {await Arguments.Page.ContentAsync()}");
            }
            catch (Exception htmlEx)
            {
                await Console.Out.WriteLineAsync($"Failed to retrieve page HTML: {htmlEx.Message}");
            }
            throw;
        }
    }

    public async Task ClosePage()
    {
        try
        {
            await Console.Out.WriteLineAsync("Closing browser page...");
            await Arguments.Page.CloseAsync();
            await Console.Out.WriteLineAsync("Page closed successfully.");
        }
        catch (Exception ex)
        {
            await Console.Out.WriteLineAsync($"ClosePage failed: {ex.Message}");
            throw;
        }
    }
}