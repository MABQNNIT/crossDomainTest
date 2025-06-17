using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.TaxonomyAdmin_ext.PageObjects;

public class SearchResultsPage : TaxonomyAdminPageObjectBase<SearchResultsPage>
{
    private readonly ILocator _resultsTable;
    private readonly ILocator _tableRows;
    private readonly ILocator _positionLinks;
    private readonly ILocator _searchInput;

    public SearchResultsPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _resultsTable = Arguments.Page.GetByTestId("resulttable");
        _tableRows = _resultsTable.Locator("tbody tr");
        _positionLinks = _tableRows.Locator("td:first-child a");
        _searchInput = Arguments.Page.GetByTestId("searchfield");
    }

    public async Task<bool> HasSearchResults()
    {
        try
        {
            // Wait for the table to be visible
            await _resultsTable.WaitForAsync(new() { Timeout = 10000 });

            // Check if there are any rows in the table body
            var rowCount = await _tableRows.CountAsync();
            return rowCount > 0;
        }
        catch
        {
            return false;
        }
    }

    public async Task<int> GetPositionCount()
    {
        // Wait for results to load
        await _resultsTable.WaitForAsync(new() { Timeout = 10000 });

        // Count the number of rows (each row represents a position)
        var rowCount = await _tableRows.CountAsync();
        return rowCount;
    }

    public async Task<List<string>> GetPositionNames()
    {
        var positionNames = new List<string>();

        // Wait for position links to be available
        await _positionLinks.First.WaitForAsync(new() { Timeout = 10000 });

        var linkCount = await _positionLinks.CountAsync();

        for (int i = 0; i < linkCount; i++)
        {
            var link = _positionLinks.Nth(i);
            var text = await link.TextContentAsync();
            if (!string.IsNullOrWhiteSpace(text))
            {
                positionNames.Add(text.Trim());
            }
        }

        return positionNames;
    }

    public async Task<bool> ContainsPosition(string positionName)
    {
        var positions = await GetPositionNames();
        return positions.Any(p => p.Contains(positionName, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<string> GetSearchTerm()
    {
        var searchValue = await _searchInput.InputValueAsync();
        return searchValue ?? string.Empty;
    }

    public async Task<Dictionary<string, string>> GetPositionDetails(int rowIndex = 0)
    {
        var details = new Dictionary<string, string>();

        if (rowIndex < await _tableRows.CountAsync())
        {
            var row = _tableRows.Nth(rowIndex);

            // Get position name from the first column link
            var nameLink = row.Locator("td:first-child a");
            var name = await nameLink.TextContentAsync();
            details["Name"] = name?.Trim() ?? "";

            // Get status from the second column
            var statusCell = row.Locator("td:nth-child(2)");
            var status = await statusCell.TextContentAsync();
            details["Status"] = status?.Trim() ?? "";

            // Get the href attribute for navigation
            var href = await nameLink.GetAttributeAsync("href");
            details["Href"] = href ?? "";
        }

        return details;
    }

    public Task<FrontPage> NavigateToFrontPage()
    {
        return Execute(async arguments =>
        {
            await Arguments.Page.GotoAsync(Arguments.BaseUri.ToString());
            await WaitForPageToLoad();
            return new FrontPage(arguments);
        });
    }
}