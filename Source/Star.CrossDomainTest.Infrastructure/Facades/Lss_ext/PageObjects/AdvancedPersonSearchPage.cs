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
            await Task.Delay(2000);

            // Set Jobcenter dropdown
            var jobcenterDropdown = Arguments.Page.Locator("#jobCenterCode_chosen");
            await jobcenterDropdown.ClickAsync();
            await Task.Delay(1000);

            // Type to search for the jobcenter
            var searchInput = Arguments.Page.Locator(".chosen-search-input");
            await searchInput.FillAsync(jobcenterName.Split('(')[0].Trim()); // Extract just "København"
            await Task.Delay(1000);

            // Select the option from dropdown
            var jobcenterOption = Arguments.Page.Locator(".chosen-results li").Filter(new() { HasText = jobcenterName });
            await jobcenterOption.ClickAsync();
            Console.WriteLine($"Selected {jobcenterName} as jobcenter");

            await Task.Delay(1000);

            // Click the search button
            var searchButton = Arguments.Page.Locator("input[type='submit'][value='Søg']");
            await searchButton.ClickAsync();
            Console.WriteLine("Clicked search button");

            await Task.Delay(5000);
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 15000 });

            return new SearchResultsPage(arguments);
        });
    }
}