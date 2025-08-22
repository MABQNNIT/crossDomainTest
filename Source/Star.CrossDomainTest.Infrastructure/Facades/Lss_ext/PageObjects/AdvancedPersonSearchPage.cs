using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.AdvanvedSearchBuilder;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;

public class AdvancedPersonSearchPage : LssPageObjectBase<AdvancedPersonSearchPage>
{
    public AdvancedPersonSearchPage(UiTestArguments args) : base(args)
    {
    }

    /// <summary>
    ///Method to safely expand search accordion with retry logic
    /// </summary>
    private async Task ExpandSearchAccordionSafely()
    {
        const int maxRetries = 3;
        Exception? lastException = null;

        for (int attempt = 1; attempt <= maxRetries; attempt++)
        {
            try
            {
                // Wait for accordion header to be available with extended timeout
                var accordionHeader = Arguments.Page.Locator(".simpleAccordionHeader").First;
                await accordionHeader.WaitForAsync(new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 60000 // Extended timeout for slow pipeline environments
                });

                await accordionHeader.ClickAsync();

                // Wait for accordion content to be visible with robust timeout
                var accordionContent = Arguments.Page.Locator(".simpleAccordionContent").First;
                await accordionContent.WaitForAsync(new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 90000 // Extended timeout for slow pipeline environments
                });

                // Additional wait for accordion content to fully render
                await Arguments.Page.WaitForTimeoutAsync(5000); // Extra time for slow deployments

                return; // Success - exit retry loop
            }
            catch (Exception ex)
            {
                lastException = ex;
                Console.WriteLine($"ExpandSearchAccordionSafely attempt {attempt}/{maxRetries} failed: {ex.Message}");
                
                if (attempt < maxRetries)
                {
                    // Wait before retry with exponential backoff
                    await Arguments.Page.WaitForTimeoutAsync(3000 * attempt);
                }
            }
        }

        throw new Exception($"Failed to expand search accordion after {maxRetries} attempts. " +
            $"This often indicates slow deployment environment or page structure changes. " +
            $"Last error: {lastException?.Message}", lastException);
    }

    public Task<SearchResultsPage> SearchByJobcenter(string jobcenterName = "København (10100)")
    {
        return Execute(async arguments =>
        {
            // Wait for page to be fully loaded with timeout
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 45000 });

            // Additional wait to ensure all dynamic content is ready
            await Arguments.Page.WaitForTimeoutAsync(3000);

            // Accordion expansion with retry logic
            await ExpandSearchAccordionSafely();

            // Interact with Jobcenter dropdown using Chosen.js - with robust error handling
            try
            {
                // First, ensure the Chosen dropdown is fully initialized
                await Arguments.Page.WaitForSelectorAsync("#jobCenterCode_chosen", new()
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 45000
                });

                var jobcenterChosen = Arguments.Page.Locator("#jobCenterCode_chosen");
                await jobcenterChosen.ClickAsync();

                // Wait for dropdown to open with robust timeout
                await Arguments.Page.WaitForSelectorAsync("#jobCenterCode_chosen .chosen-drop", new()
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 45000
                });

                // Wait for the search input to be visible and interactable
                var searchInput = Arguments.Page.Locator("#jobCenterCode_chosen .chosen-search-input");
                await searchInput.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 45000 });

                // Small delay to ensure the input is ready for interaction
                await Arguments.Page.WaitForTimeoutAsync(1000);

                // Type to search for the jobcenter
                string searchTerm = jobcenterName.Split('(')[0].Trim(); // Extract just "København"
                await searchInput.FillAsync(searchTerm);

                // Wait for the search to process
                await Arguments.Page.WaitForTimeoutAsync(2000);

                // Wait for filtered options to appear
                await Arguments.Page.WaitForSelectorAsync("#jobCenterCode_chosen .chosen-results .active-result", new()
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 45000
                });

                // Select the specific jobcenter option from the results
                var jobcenterOption = Arguments.Page.Locator("#jobCenterCode_chosen .chosen-results .active-result")
                    .Filter(new() { HasText = jobcenterName });

                // Ensure the option is visible before clicking
                await jobcenterOption.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 15000 });
                await jobcenterOption.ClickAsync();

                // Wait for selection to be confirmed
                await Arguments.Page.WaitForSelectorAsync("#jobCenterCode_chosen .chosen-single", new()
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 45000
                });

                // Additional wait to ensure selection is processed
                await Arguments.Page.WaitForTimeoutAsync(1000);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to select jobcenter '{jobcenterName}': {ex.Message}", ex);
            }

            // Click the search button with error handling
            try
            {
                var searchButton = Arguments.Page.Locator("input.actionButton[type='submit'][value='Søg']");
                await searchButton.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 15000 });
                await searchButton.ClickAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to click search button: {ex.Message}", ex);
            }

            // Wait for results to load with robustness
            try
            {
                await Arguments.Page.WaitForSelectorAsync(".simpleAccordionContainer:has-text('Resultater')", new()
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 45000
                });

                await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 45000 });

                // Additional wait to ensure search results are fully loaded
                await Arguments.Page.WaitForTimeoutAsync(10000);
            }
            catch (Exception ex)
            {
                throw new Exception($"Search results failed to load: {ex.Message}", ex);
            }

            return new SearchResultsPage(arguments);
        });
    }

    public async Task<string> GetCprNumberAsync(SearchOptions options, int attempt = 1, int maxRetries = 3)
    {

        var helpPage = Arguments.Page;
    RETRY_LOOP:
        bool addressIsUnknown = true;
        while (addressIsUnknown)
        {
            // Set number of rows
            await helpPage.Locator("#noOfRows").FillAsync(options.Rows);

            await SelectDropdownIfProvided(options.JobCenterIndex, "jobcenter");
            await SelectDropdownIfProvided(options.UnemploymentFundIndex, "akasse");
            await SelectDropdownIfProvided(options.PersonCategoryIndex, "personCategory");
            await SelectDropdownIfProvided(options.ClientCategoryIndex, "clientCategory");
            await SelectDropdownIfProvided(options.ContactGroupIndex, "contactGroup");
            if (options.Absence is not null)
            {
                await helpPage.Locator("#hasNoAbsence").First.CheckAsync();
                await SelectDropdownIfProvided(options.Absence, "absenceType");

            }           

            await CheckCheckboxIfProvided(options.EnrollmentValue, "enrollment");
            await CheckCheckboxIfProvided(options.InsuredValue, "insured");
            //await CheckCheckboxIfProvided(options.HasJobnetAccount, "hasCv");
            await CheckCheckboxIfProvided(options.HasNoContactGroup, "hasNoContactGroup");
            //await CheckCheckboxIfProvided(options.HasIntegrationContract, "hasIntegrationContract");
            await CheckCheckboxIfProvided(options.HasUnemploymentCounters, "hasBenefitsGrading");
            await CheckCheckboxIfProvided(options.HasNoAbsence, "hasNoAbsence");

            // Birthdate range
            if (!string.IsNullOrEmpty(options.BirthdateFrom))
            {
                await helpPage.Locator("#ageFrom").FillAsync(options.BirthdateFrom);
            }
            if (!string.IsNullOrEmpty(options.BirthdateTo))
            {
                await helpPage.Locator("#ageTo").FillAsync(options.BirthdateTo);
            }

            await helpPage.WaitForLoadStateAsync(LoadState.Load);

            // Submit search
            await helpPage.GetByRole(AriaRole.Button, new() { Name = "Søg" }).ClickAsync();
            await helpPage.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
            await helpPage.WaitForSelectorAsync("div.accordion.fixed.simpleAccordionContent", new() { State = WaitForSelectorState.Attached });

            // Extract 8-digit numbers
            var tableCells = await helpPage.Locator("table tr td:first-child").AllAsync();
            var eightDigitNumbers = new List<string>();
            var regex = new Regex(@"\b(0[1-9]|[12][0-9]|3[01])(0[1-9]|1[0-2])\d{2}\d{4}\b");

            foreach (var cell in tableCells)
            {
                var text = await cell.InnerTextAsync();
                foreach (System.Text.RegularExpressions.Match match in regex.Matches(text))
                {
                    eightDigitNumbers.Add(match.Value);
                }
            }

            if (eightDigitNumbers.Count == 0)
                throw new Exception("No valid 8-digit numbers found.");

            var random = new Random();
            var chosenNumber = eightDigitNumbers[random.Next(eightDigitNumbers.Count)];

            var matchingCell = tableCells.FirstOrDefault(cell => (cell.InnerTextAsync().GetAwaiter().GetResult()).Trim() == chosenNumber);

            if (matchingCell != null)
            {
                await matchingCell.Locator("a").ClickAsync();
            }
            else
            {
                await Console.Out.WriteLineAsync("Matching cell not found.");
            }

            var addressLocator = helpPage.Locator("table.detailView tr td:has-text('Adresse')").First;
            var addressText = (await addressLocator.InnerTextAsync()).Replace("\u00A0", " ").Trim();

            if (addressText.Contains("Ukendt vejnavn"))
            {
                string currentUrl = helpPage.Url;
                var uri = new Uri(currentUrl);

                // scheme + host + optional port
                string baseUrl = $"{uri.Scheme}://{uri.Authority}";


                addressIsUnknown = true;
                await helpPage.GotoAsync(baseUrl + "/PersonAdvancedSearch/PersonAdvancedSearch");
                
                // If we have reached the maximum number of retries, throw an exception
                if (attempt >= maxRetries)
                {
                    throw new Exception("Maximum number of retries reached. Unable to find a valid address.");
                }
                else
                {
                    attempt++;
                    goto RETRY_LOOP;
                    
                }
                    
            }

            await helpPage.GotoAsync("https://mitidsimulator.test-devtest4-nemlog-in.dk/");
            addressIsUnknown = false;
            return chosenNumber;
        }

        throw new Exception("Unexpected exit from retry loop without a result.");
        async Task SelectDropdownIfProvided(string? index, string dropdownId)
        {
            if (!string.IsNullOrEmpty(index))
            {
                var element = helpPage.Locator($"#{dropdownId}_chosen");
                await element.ClickAsync();
                await element.Locator($"li[data-option-array-index='{index}']").ClickAsync();
            }
        }
        async Task CheckCheckboxIfProvided(string? value, string inputName)
        {
            if (!string.IsNullOrEmpty(value))
            {
                await helpPage.Locator($"input[name='{inputName}'][value='{value}']").CheckAsync();
            }
        }
    }

    public async Task<string> GetRandomTestMitID(SearchOptions options, int attempt = 1, int maxRetries = 3)
    {
        // Get a random 8Digit number
        string random8Digit = await GetCprNumberAsync(options);
        //var helpPage = Arguments.Page.Context.Pages.Count > 1 ? page.Context.Pages[1] : null;
        var helpPage = Arguments.Page;
        // Navigate to the specified site
        //await helpPage.GotoAsync("https://mitidsimulator.test-devtest4-nemlog-in.dk/");

        // Fill in the input field with the random 8Digit number
        await helpPage.Locator("input.form-input[name='searchValue']").FillAsync(random8Digit);
        await helpPage.Locator("input.form-input[name='searchValue']").PressAsync("Enter");
        // Click the submit button            
        await helpPage.ClickAsync("#searchBtn");
        await helpPage.WaitForSelectorAsync("#main", new PageWaitForSelectorOptions() { State = WaitForSelectorState.Attached });

        // Wait for search results table to appear
        var searchResultsTable = helpPage.Locator("#main");
        await searchResultsTable.WaitForAsync(new LocatorWaitForOptions() { State = WaitForSelectorState.Attached });

        // Locate the first row's Username (first <td> in <tr>)
        var usernameLocator = helpPage.Locator("table[aria-label='Search result'] tbody tr td:first-child");

        // Check if the first result is visible
        if (await usernameLocator.CountAsync() > 0)
        {
            string username = await usernameLocator.InnerTextAsync();
            var detailsLink = helpPage.GetByRole(AriaRole.Link, new PageGetByRoleOptions() { Name = "Details" });

            await detailsLink.ClickAsync();

            if (await helpPage.Locator("div#details label.form-label:text-is('Private MitID') + p").InnerTextAsync() == "Yes" && !string.IsNullOrWhiteSpace(await helpPage.Locator("div#details label.form-label:text-is('Cpr-number') + p").InnerTextAsync()))
            {
                // Extract the Username text from the first row

                await helpPage.CloseAsync();
                return username;

            }

            if (attempt < maxRetries)
            {
                await Console.Out.WriteLineAsync($"Retrying... ({attempt}/{maxRetries})");

                // Call the same method with the original parameters, but increment the attempt count
                return await GetRandomTestMitID(options, attempt, maxRetries);
            }
            else
            {
                await Console.Out.WriteLineAsync("Max retries reached. Returning error message.");
                return "Error: Unable to fetch MitID after multiple attempts.";
            }
        }

        // Wait for "No identities found" message (if no search results exist)
        var noIdentitiesLocator = helpPage.Locator("p:has-text('No identities found')");
        await noIdentitiesLocator.WaitForAsync(new LocatorWaitForOptions() { State = WaitForSelectorState.Attached });

        // No search results → Create a new identity
        await helpPage.GotoAsync("https://mitidsimulator.test-devtest4-nemlog-in.dk/Home/Create");
        await helpPage.GetByRole(AriaRole.Button, new PageGetByRoleOptions() { Name = "Autofill" }).ClickAsync();
        await helpPage.Locator("#cpr").FillAsync(random8Digit);

        await helpPage.WaitForFunctionAsync($"!!document.querySelector('#cpr') && document.querySelector('#cpr').value.trim().length > 0");

        await helpPage.Locator("#Password").FillAsync("Test1234");
        await helpPage.Locator("#isPerson-label").ClickAsync(new LocatorClickOptions() { Force = true });
        await helpPage.GetByRole(AriaRole.Button, new PageGetByRoleOptions() { Name = "Create Identity" }).ClickAsync();
        await helpPage.Locator("#modal-submit").ClickAsync();

        // Extract username from new identity
        var usernameElement = await helpPage.Locator("div#details label.form-label:text-is('Username') + p").InnerTextAsync();
        await helpPage.CloseAsync();
        return usernameElement.Trim();
    }

    public async Task<string> GetRandomTestMitIDForTestPersonBuilder(string cpr, int attempt = 1, int maxRetries = 3)
    {

        var helpPage = Arguments.Page;
        // Navigate to the specified site
        await helpPage.GotoAsync("https://mitidsimulator.test-devtest4-nemlog-in.dk/");

        // Fill in the input field with the random 8Digit number
        await helpPage.Locator("input.form-input[name='searchValue']").FillAsync(cpr);
        await helpPage.Locator("input.form-input[name='searchValue']").PressAsync("Enter");
        // Click the submit button            
        await helpPage.ClickAsync("#searchBtn");
        await helpPage.WaitForSelectorAsync("#main", new PageWaitForSelectorOptions() { State = WaitForSelectorState.Attached });

        // Wait for search results table to appear
        var searchResultsTable = helpPage.Locator("#main");
        await searchResultsTable.WaitForAsync(new LocatorWaitForOptions() { State = WaitForSelectorState.Attached });

        // Locate the first row's Username (first <td> in <tr>)
        var usernameLocator = helpPage.Locator("table[aria-label='Search result'] tbody tr td:first-child");

        // Check if the first result is visible
        if (await usernameLocator.CountAsync() > 0)
        {
            string username = await usernameLocator.InnerTextAsync();
            var detailsLink = helpPage.GetByRole(AriaRole.Link, new PageGetByRoleOptions() { Name = "Details" });

            await detailsLink.ClickAsync();

            if (await helpPage.Locator("div#details label.form-label:text-is('Private MitID') + p").InnerTextAsync() == "Yes" && !string.IsNullOrWhiteSpace(await helpPage.Locator("div#details label.form-label:text-is('Cpr-number') + p").InnerTextAsync()))
            {
                // Extract the Username text from the first row

                await helpPage.CloseAsync();
                return username;

            }

            if (attempt < maxRetries)
            {
                await Console.Out.WriteLineAsync($"Retrying... ({attempt}/{maxRetries})");

                // Call the same method with the original parameters, but increment the attempt count
                return await GetRandomTestMitIDForTestPersonBuilder(cpr, attempt, maxRetries);
            }
            else
            {
                await Console.Out.WriteLineAsync("Max retries reached. Returning error message.");
                return "Error: Unable to fetch MitID after multiple attempts.";
            }
        }

        // Wait for "No identities found" message (if no search results exist)
        var noIdentitiesLocator = helpPage.Locator("p:has-text('No identities found')");
        await noIdentitiesLocator.WaitForAsync(new LocatorWaitForOptions() { State = WaitForSelectorState.Attached });

        // No search results → Create a new identity
        await helpPage.GotoAsync("https://mitidsimulator.test-devtest4-nemlog-in.dk/Home/Create");
        await helpPage.GetByRole(AriaRole.Button, new PageGetByRoleOptions() { Name = "Autofill" }).ClickAsync();
        await helpPage.Locator("#cpr").FillAsync(cpr);

        await helpPage.WaitForFunctionAsync($"!!document.querySelector('#cpr') && document.querySelector('#cpr').value.trim().length > 0");

        await helpPage.Locator("#Password").FillAsync("Test1234");
        await helpPage.Locator("#isPerson-label").ClickAsync(new LocatorClickOptions() { Force = true });
        await helpPage.GetByRole(AriaRole.Button, new PageGetByRoleOptions() { Name = "Create Identity" }).ClickAsync();
        await helpPage.Locator("#modal-submit").ClickAsync();

        // Extract username from new identity
        var usernameElement = await helpPage.Locator("div#details label.form-label:text-is('Username') + p").InnerTextAsync();
        await helpPage.CloseAsync();
        return usernameElement.Trim();
    }

    public async Task<string> GetRandomTestMitIDFromTestPersonBuilder(string cpr, int attempt = 1, int maxRetries = 3)
    {
        var helpPage = Arguments.Page;
        // Navigate to the specified site
        await helpPage.GotoAsync("https://mitidsimulator.test-devtest4-nemlog-in.dk/");

        // Fill in the input field with the random 8Digit number
        await helpPage.Locator("input.form-input[name='searchValue']").FillAsync(cpr);
        await helpPage.Locator("input.form-input[name='searchValue']").PressAsync("Enter");
        // Click the submit button            
        await helpPage.ClickAsync("#searchBtn");
        await helpPage.WaitForSelectorAsync("#main", new PageWaitForSelectorOptions() { State = WaitForSelectorState.Attached });

        // Wait for search results table to appear
        var searchResultsTable = helpPage.Locator("#main");
        await searchResultsTable.WaitForAsync(new LocatorWaitForOptions() { State = WaitForSelectorState.Attached });

        // Locate the first row's Username (first <td> in <tr>)
        var usernameLocator = helpPage.Locator("table[aria-label='Search result'] tbody tr td:first-child");

        // Check if the first result is visible
        if (await usernameLocator.CountAsync() > 0)
        {
            string username = await usernameLocator.InnerTextAsync();
            var detailsLink = helpPage.GetByRole(AriaRole.Link, new PageGetByRoleOptions() { Name = "Details" });

            await detailsLink.ClickAsync();

            if (await helpPage.Locator("div#details label.form-label:text-is('Private MitID') + p").InnerTextAsync() == "Yes" && !string.IsNullOrWhiteSpace(await helpPage.Locator("div#details label.form-label:text-is('Cpr-number') + p").InnerTextAsync()))
            {
                // Extract the Username text from the first row

                await helpPage.CloseAsync();
                return username;

            }

            if (attempt < maxRetries)
            {
                Console.WriteLine($"Retrying... ({attempt}/{maxRetries})");

                // Call the same method with the original parameters, but increment the attempt count
                return await GetRandomTestMitIDFromTestPersonBuilder(cpr, attempt, maxRetries);
            }
            else
            {
                Console.WriteLine("Max retries reached. Returning error message.");
                return "Error: Unable to fetch MitID after multiple attempts.";
            }
        }

        // Wait for "No identities found" message (if no search results exist)
        var noIdentitiesLocator = helpPage.Locator("p:has-text('No identities found')");
        await noIdentitiesLocator.WaitForAsync(new LocatorWaitForOptions() { State = WaitForSelectorState.Attached });

        // No search results → Create a new identity
        await helpPage.GotoAsync("https://mitidsimulator.test-devtest4-nemlog-in.dk/Home/Create");
        await helpPage.GetByRole(AriaRole.Button, new PageGetByRoleOptions() { Name = "Autofill" }).ClickAsync();
        await helpPage.Locator("#cpr").FillAsync(cpr);

        await helpPage.WaitForFunctionAsync($"!!document.querySelector('#cpr') && document.querySelector('#cpr').value.trim().length > 0");

        await helpPage.Locator("#Password").FillAsync("Test1234");
        await helpPage.Locator("#isPerson-label").ClickAsync(new LocatorClickOptions() { Force = true });
        await helpPage.GetByRole(AriaRole.Button, new PageGetByRoleOptions() { Name = "Create Identity" }).ClickAsync();
        await helpPage.Locator("#modal-submit").ClickAsync();

        // Extract username from new identity
        var usernameElement = await helpPage.Locator("div#details label.form-label:text-is('Username') + p").InnerTextAsync();
        await helpPage.CloseAsync();
        return usernameElement.Trim();
    }
}