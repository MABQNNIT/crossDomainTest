using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;

public class AdvancedPersonSearchPage : LssPageObjectBase<AdvancedPersonSearchPage>
{
    public AdvancedPersonSearchPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
    }

    public Task<SearchResultsPage> SearchByJobcenter(string jobcenterName = "København (10100)")
    {
        return Execute(async arguments =>
        {
            // Wait for page to be fully loaded
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 15000 });
            await Task.Delay(2000);

            // Epand the search accordion if it's collapsed
            var accordionHeader = Arguments.Page.Locator(".simpleAccordionHeader").First;
            await accordionHeader.ClickAsync();
            await Task.Delay(1000);

            // Set Jobcenter dropdown using the Chosen.js selector
            var jobcenterChosen = Arguments.Page.Locator("#jobCenterCode_chosen");
            await jobcenterChosen.WaitForAsync(new() { Timeout = 10000 });
            await jobcenterChosen.ClickAsync();
            await Task.Delay(1000);

            // Wait for the search input to be visible
            var searchInput = Arguments.Page.Locator("#jobCenterCode_chosen .chosen-search-input");
            await searchInput.WaitForAsync(new() { Timeout = 10000 });

            // Type to search for the jobcenter - use just "København" to match
            string searchTerm = jobcenterName.Split('(')[0].Trim(); // Extract just "København"
            await searchInput.FillAsync(searchTerm);

            await Task.Delay(1000);

            // Select the specific jobcenter option from the results
            var jobcenterOption = Arguments.Page.Locator("#jobCenterCode_chosen .chosen-results .active-result")
                .Filter(new() { HasText = jobcenterName });

            await jobcenterOption.WaitForAsync(new() { Timeout = 10000 });
            await jobcenterOption.ClickAsync();

            await Task.Delay(1000);

            // Click the search button - it's within the form
            var searchButton = Arguments.Page.Locator("input.actionButton[type='submit'][value='Søg']");
            await searchButton.WaitForAsync(new() { Timeout = 10000 });
            await searchButton.ClickAsync();

            // Wait for results to load
            await Task.Delay(3000);
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 20000 });

            return new SearchResultsPage(arguments);
        });
    }
}