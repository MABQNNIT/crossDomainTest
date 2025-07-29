namespace Star.CrossDomainTest.Infrastructure.Facades.TaxonomyAdmin_ext.PageObjects;

public class SearchResultsPage : TaxonomyAdminPageObjectBase<SearchResultsPage>
{
    public SearchResultsPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
    }

    public async Task<bool> HasSearchResults()
    {
        try
        {
            await Arguments.Page.WaitForSelectorAsync("h1:has-text('Søgeresultater')", new() { Timeout = 30000 });
            await Task.Delay(5000); // Wait for table to load, matching SearchForPosition
            var rowCount = await Arguments.Page.Locator("table.table--zebra tbody tr").CountAsync();
            if (rowCount == 0)
            {
                throw new Exception("No search results found in the table.");
            }
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception($"HasSearchResults failed: {ex.Message}");
        }
    }
}