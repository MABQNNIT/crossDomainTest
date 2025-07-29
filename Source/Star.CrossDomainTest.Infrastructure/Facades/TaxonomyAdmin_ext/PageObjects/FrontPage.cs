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
            // Log initial state
            await Console.Out.WriteLineAsync($"Starting Goto(). Initial URL: {Arguments.Page.Url}");

            // Handle potential certificate prompts
            Arguments.Page.Dialog += async (_, dialog) =>
            {
                await Console.Out.WriteLineAsync($"Dialog: {dialog.Type} - {dialog.Message}");
                await dialog.AcceptAsync();
            };

            // Construct cert login URL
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

            // Navigate and capture response
            var response = await Arguments.Page.GotoAsync(certLoginUrl, new() { WaitUntil = WaitUntilState.NetworkIdle, Timeout = 60000 });

            // Log response details
            await Console.Out.WriteLineAsync($"Direct nav response: Status={response?.Status}, URL={response?.Url}");
            if (response != null)
            {
                var headers = await response.AllHeadersAsync();
                await Console.Out.WriteLineAsync($"Response headers: {string.Join("; ", headers.Select(h => $"{h.Key}: {h.Value}"))}");
            }

            // Wait for redirect and cert processing
            await Task.Delay(5000);

            // Check if authenticated
            if (await _welcomeHeader.IsVisibleAsync(new() { Timeout = 15000 }) && await _resultsTable.IsVisibleAsync(new() { Timeout = 15000 }))
            {
                await Console.Out.WriteLineAsync("Direct auth succeeded. On authenticated page.");
                await Console.Out.WriteLineAsync($"Current URL: {Arguments.Page.Url}");
                return;
            }

            // Fallback to login page
            await Console.Out.WriteLineAsync("Direct auth failed. Falling back to login page...");
            await Arguments.Page.GotoAsync(Arguments.BaseUri.ToString());
            await Console.Out.WriteLineAsync($"Page content after base nav: {await Arguments.Page.ContentAsync()}");
            await HandleTaxonomyAdminLogin();

            // Wait for auth to complete and final page to load
            await Arguments.Page.WaitForURLAsync("https://taxonomyadmint12.starcloud.dk/opdateret", new() { WaitUntil = WaitUntilState.NetworkIdle, Timeout = 60000 });
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 60000 });
            await Task.Delay(5000);

            // Verify authenticated page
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

            // Network event listeners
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

            // Check for login page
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
            }

            // Check for organization selection page
            if (Arguments.Page.Url.Contains("choose-organisation"))
            {
                await Console.Out.WriteLineAsync("Detected organization selection page. Handling dropdown...");

                // Locate the dropdown input and submit button
                var orgDropdown = Arguments.Page.Locator("input[id=':r0:']");
                var orgSubmitButton = Arguments.Page.Locator("button.button-primary").Filter(new() { HasText = "Login med valgte organisation" });

                // Wait for dropdown and button to be visible
                await orgDropdown.WaitForAsync(new() { Timeout = 10000 });
                await orgSubmitButton.WaitForAsync(new() { Timeout = 10000 });

                // Log button state
                var isButtonEnabled = await orgSubmitButton.IsEnabledAsync();
                var isButtonVisible = await orgSubmitButton.IsVisibleAsync();
                await Console.Out.WriteLineAsync($"Submit button enabled: {isButtonEnabled}, visible: {isButtonVisible}");

                // Select "Star StarTools"
                await Console.Out.WriteLineAsync("Selecting 'Star StarTools'...");
                await orgDropdown.ClickAsync();
                await orgDropdown.TypeAsync("Star StarTools");
                var starToolsOption = Arguments.Page.Locator("div[id*='react-select']").Filter(new() { HasText = "Star StarTools" });
                await starToolsOption.WaitForAsync(new() { Timeout = 5000 });
                await starToolsOption.ClickAsync();

                // Log available options
                var options = await Arguments.Page.Locator("div[id*='react-select']").AllInnerTextsAsync();
                await Console.Out.WriteLineAsync($"Available dropdown options: {string.Join(", ", options)}");

                // Verify hidden input value
                var orgCodeValue = await Arguments.Page.Locator("input[name='organisationCode']").GetAttributeAsync("value");
                await Console.Out.WriteLineAsync($"Organisation code value: {orgCodeValue}");

                // Click submit button with retry
                await Console.Out.WriteLineAsync("Clicking 'Login med valgte organisation'...");
                for (int i = 0; i < 3; i++)
                {
                    try
                    {
                        await orgSubmitButton.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 5000 });
                        if (await orgSubmitButton.IsEnabledAsync())
                        {
                            // Wait for the POST request after clicking
                            var postRequestTask = Arguments.Page.WaitForRequestAsync("https://identityservert12.starcloud.dk/ExternalLogin/Callback", new() { Timeout = 60000 });
                            await orgSubmitButton.ClickAsync(new() { Force = true, Timeout = 5000 });
                            var postRequest = await postRequestTask;
                            await Console.Out.WriteLineAsync($"POST request sent to: {postRequest.Url}");
                            break;
                        }
                        await Console.Out.WriteLineAsync($"Submit button not enabled on attempt {i + 1}. Retrying...");
                        await Task.Delay(1000);
                    }
                    catch (Exception ex)
                    {
                        await Console.Out.WriteLineAsync($"Submit button click failed on attempt {i + 1}: {ex.Message}");
                        if (i == 2) throw;
                    }
                }

                // Wait for navigation after submission
                await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 60000 });
                await Arguments.Page.WaitForURLAsync("https://taxonomyadmint12.starcloud.dk/opdateret", new() { WaitUntil = WaitUntilState.NetworkIdle, Timeout = 60000 });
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
        await _resultsTable.WaitForAsync(new() { Timeout = 30000 });
        await Arguments.Page.WaitForSelectorAsync("table[data-testid='resulttable'] tbody tr", new() { Timeout = 10000 });
        await Task.Delay(2000);
    }

    public Task<SearchResultsPage> SearchForPosition(string searchTerm)
    {
        return Execute(async arguments =>
        {
            await _searchInput.SafeClickAsync();
            await _searchInput.FillAsync(searchTerm);
            await _searchButton.SafeClickAsync();
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 10000 });
            return new SearchResultsPage(arguments);
        });
    }
}