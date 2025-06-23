using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;

public class SearchResultsPage : LssPageObjectBase<SearchResultsPage>
{
    public SearchResultsPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
    }

    public async Task<int> GetCprCount()
    {
        // Wait for the results section to be visible
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 20000 });

        // Check if results accordion is collapsed and expand it if needed
        var resultsAccordion = Arguments.Page.Locator(".simpleAccordionContainer").Filter(new() { HasText = "Resultater" });
        var resultsHeader = resultsAccordion.Locator(".simpleAccordionHeader");
        var resultsContent = resultsAccordion.Locator(".simpleAccordionContent");

        // Check if the results content is visible, if not click the header to expand
        bool isVisible = await resultsContent.IsVisibleAsync();
        if (!isVisible)
        {
            await resultsHeader.ClickAsync();
            await Task.Delay(1000);
        }

        // Check if there's a "no search performed" message
        var noSearchMessage = Arguments.Page.Locator("text=Ingen søgning foretaget");
        bool hasNoSearchMessage = await noSearchMessage.IsVisibleAsync();

        if (hasNoSearchMessage)
        {
            await Console.Out.WriteLineAsync("No search has been performed yet");
            return 0;
        }

        // Get all text content from the results section
        var resultsText = await resultsContent.TextContentAsync();

        if (string.IsNullOrEmpty(resultsText))
        {
            await Console.Out.WriteLineAsync("No results text found");
            return 0;
        }

        await Console.Out.WriteLineAsync($"Results content: {resultsText}");

        // Check for other no-results messages
        if (resultsText.Contains("Ingen resultater") || resultsText.Contains("0 resultater"))
        {
            await Console.Out.WriteLineAsync("No search results found");
            return 0;
        }

        // Look for CPR numbers using Playwright's text matching (pattern DDMMYY-XXXX)
        var cprPattern = Arguments.Page.Locator("text=/\\d{6}-\\d{4}/");
        int cprCount = await cprPattern.CountAsync();

        if (cprCount > 0)
        {
            await Console.Out.WriteLineAsync($"Found {cprCount} CPR numbers using pattern matching");
            return cprCount;
        }

        // Alternative: Look for CPR numbers in the first column (CPR-nummer column)
        var cprLinks = Arguments.Page.Locator("table.inputForm tbody tr td:first-child a");
        int cprLinkCount = await cprLinks.CountAsync();

        if (cprLinkCount > 0)
        {
            await Console.Out.WriteLineAsync($"Found {cprLinkCount} CPR numbers in results table");
            return cprLinkCount;
        }

        // Alternative: Look for 10-digit numbers that start with 01 (CPR pattern)
        var cprPatternSpecific = Arguments.Page.Locator("text=/^01\\d{8}$/");
        int cprCountSpecific = await cprPatternSpecific.CountAsync();

        if (cprCountSpecific > 0)
        {
            await Console.Out.WriteLineAsync($"Found {cprCountSpecific} CPR numbers (01XXXXXXXX format)");
            return cprCountSpecific;
        }

        // Alternative: Look for table rows if results are in a table format
        var dataRows = Arguments.Page.Locator(".listView tr:not(.headerRow)");
        int rowCount = await dataRows.CountAsync();

        if (rowCount > 0)
        {
            await Console.Out.WriteLineAsync($"Found {rowCount} data rows, assuming they contain CPR numbers");
            return rowCount;
        }

        await Console.Out.WriteLineAsync("No CPR numbers found using any method");
        return 0;
    }

    public async Task<bool> HasSearchResults()
    {
        // Check if there's a "no search performed" message
        var noSearchMessage = Arguments.Page.Locator("text=Ingen søgning foretaget");
        bool hasNoSearchMessage = await noSearchMessage.IsVisibleAsync();

        return !hasNoSearchMessage;
    }

    public async Task<bool> HasResults()
    {
        // Check if results section is visible
        var resultsSection = Arguments.Page.Locator(".simpleAccordionContainer").Filter(new() { HasText = "Resultater" });
        return await resultsSection.IsVisibleAsync();
    }
}