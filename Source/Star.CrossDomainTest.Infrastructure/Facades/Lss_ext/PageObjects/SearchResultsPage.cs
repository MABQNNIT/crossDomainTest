using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;

public class SearchResultsPage : LssPageObjectBase<SearchResultsPage>
{
    public SearchResultsPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
    }

    public async Task<int> GetCprCount()
    {
        // Wait for the results section to be visible with safe timeout
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 30000 });

        // Check if results accordion is collapsed and expand it if needed
        var resultsAccordion = Arguments.Page.Locator(".simpleAccordionContainer").Filter(new() { HasText = "Resultater" });
        var resultsHeader = resultsAccordion.Locator(".simpleAccordionHeader");
        var resultsContent = resultsAccordion.Locator(".simpleAccordionContent");

        // Check if the results content is visible, if not click the header to expand
        bool isVisible = await resultsContent.IsVisibleAsync();
        if (!isVisible)
        {
            await resultsHeader.ClickAsync();

            // Wait for content to load after expanding
            await Arguments.Page.WaitForTimeoutAsync(5000);
        }

        // Check if there's a "no search performed" message
        var noSearchMessage = Arguments.Page.Locator("text=Ingen søgning foretaget");
        bool hasNoSearchMessage = await noSearchMessage.IsVisibleAsync();

        if (hasNoSearchMessage)
        {
            return 0;
        }

        // Get all text content from the results section
        var resultsText = await resultsContent.TextContentAsync();

        if (string.IsNullOrEmpty(resultsText))
        {
            return 0;
        }

        // Check for other no-results messages
        if (resultsText.Contains("Ingen resultater") || resultsText.Contains("0 resultater"))
        {
            return 0;
        }

        var cprLinks = Arguments.Page.Locator("table.inputForm tbody tr td:first-child a");
        int cprLinkCount = await cprLinks.CountAsync();

        if (cprLinkCount > 0)
        {
            return cprLinkCount;
        }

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