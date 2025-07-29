using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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
            await Console.Out.WriteLineAsync("Checking for search results...");
            await _resultsTable.WaitForAsync(new() { Timeout = 10000 });
            var rowCount = await _tableRows.CountAsync();
            await Console.Out.WriteLineAsync($"Found {rowCount} rows in results table.");
            if (rowCount == 0)
            {
                throw new Exception("No search results found in the table.");
            }
            return true;
        }
        catch (Exception ex)
        {
            await Console.Out.WriteLineAsync($"HasSearchResults failed: {ex.Message}");
            throw;
        }
    }

    public async Task<int> GetPositionCount()
    {
        try
        {
            await Console.Out.WriteLineAsync("Counting positions...");
            await _resultsTable.WaitForAsync(new() { Timeout = 10000 });
            var rowCount = await _tableRows.CountAsync();
            await Console.Out.WriteLineAsync($"Position count: {rowCount}");
            return rowCount;
        }
        catch (Exception ex)
        {
            await Console.Out.WriteLineAsync($"GetPositionCount failed: {ex.Message}");
            throw;
        }
    }

    public async Task<List<string>> GetPositionNames()
    {
        try
        {
            await Console.Out.WriteLineAsync("Retrieving position names...");
            await _resultsTable.WaitForAsync(new() { Timeout = 10000 });
            await _positionLinks.First.WaitForAsync(new() { Timeout = 10000 });
            var linkCount = await _positionLinks.CountAsync();
            var positionNames = new List<string>();

            for (int i = 0; i < linkCount; i++)
            {
                var link = _positionLinks.Nth(i);
                var text = await link.TextContentAsync();
                if (!string.IsNullOrWhiteSpace(text))
                {
                    positionNames.Add(text.Trim());
                }
            }

            await Console.Out.WriteLineAsync($"Position names: {string.Join(", ", positionNames)}");
            return positionNames;
        }
        catch (Exception ex)
        {
            await Console.Out.WriteLineAsync($"GetPositionNames failed: {ex.Message}");
            throw;
        }
    }

    public async Task<bool> ContainsPosition(string positionName)
    {
        try
        {
            await Console.Out.WriteLineAsync($"Checking if results contain: {positionName}");
            var positions = await GetPositionNames();
            bool contains = positions.Any(p => p.Contains(positionName, StringComparison.OrdinalIgnoreCase));
            await Console.Out.WriteLineAsync($"Contains '{positionName}': {contains}");
            if (!contains)
            {
                throw new Exception($"No positions found containing '{positionName}'.");
            }
            return true;
        }
        catch (Exception ex)
        {
            await Console.Out.WriteLineAsync($"ContainsPosition failed: {ex.Message}");
            throw;
        }
    }

    public async Task<string> GetSearchTerm()
    {
        try
        {
            await Console.Out.WriteLineAsync("Retrieving search term...");
            var searchValue = await _searchInput.InputValueAsync();
            await Console.Out.WriteLineAsync($"Search term: {searchValue}");
            return searchValue ?? string.Empty;
        }
        catch (Exception ex)
        {
            await Console.Out.WriteLineAsync($"GetSearchTerm failed: {ex.Message}");
            throw;
        }
    }

    public async Task<Dictionary<string, string>> GetPositionDetails(int rowIndex = 0)
    {
        try
        {
            await Console.Out.WriteLineAsync($"Retrieving details for row {rowIndex}...");
            var details = new Dictionary<string, string>();
            var rowCount = await _tableRows.CountAsync();

            if (rowCount == 0)
            {
                throw new Exception("No rows available to retrieve details.");
            }

            if (rowIndex < rowCount)
            {
                var row = _tableRows.Nth(rowIndex);
                var nameLink = row.Locator("td:first-child a");
                var name = await nameLink.TextContentAsync();
                details["Name"] = name?.Trim() ?? "";

                var statusCell = row.Locator("td:nth-child(2)");
                var status = await statusCell.TextContentAsync();
                details["Status"] = status?.Trim() ?? "";

                var href = await nameLink.GetAttributeAsync("href");
                details["Href"] = href ?? "";

                await Console.Out.WriteLineAsync($"Position details: Name={details["Name"]}, Status={details["Status"]}, Href={details["Href"]}");
            }
            else
            {
                throw new Exception($"Row index {rowIndex} is out of range (total rows: {rowCount}).");
            }

            return details;
        }
        catch (Exception ex)
        {
            await Console.Out.WriteLineAsync($"GetPositionDetails failed: {ex.Message}");
            throw;
        }
    }

    public async Task<FrontPage> NavigateToFrontPage()
    {
        try
        {
            await Console.Out.WriteLineAsync("Navigating to front page...");
            await Arguments.Page.GotoAsync(Arguments.BaseUri.ToString());
            await WaitForPageToLoad();
            await Console.Out.WriteLineAsync("Navigation to front page completed.");
            return new FrontPage(Arguments);
        }
        catch (Exception ex)
        {
            await Console.Out.WriteLineAsync($"NavigateToFrontPage failed: {ex.Message}");
            throw;
        }
    }
}