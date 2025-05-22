using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;

public class SearchResultsPage : LssPageObjectBase<SearchResultsPage>
{
    public SearchResultsPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
    }

    public async Task<bool> HasResults()
    {
        // Check if results section is visible
        var resultsSection = Arguments.Page.Locator(".simpleAccordionContainer").Filter(new() { HasText = "Resultater" });
        return await resultsSection.IsVisibleAsync();
    }

    public async Task<int> GetCprCount()
    {
        // Check if there are actual search results (not "Ingen søgning foretaget")
        var noSearchMessage = Arguments.Page.Locator("span").Filter(new() { HasText = "Ingen søgning foretaget" });
        bool hasNoSearchMessage = await noSearchMessage.IsVisibleAsync();

        if (!hasNoSearchMessage)
        {
            // Look for CPR numbers in results (pattern XXXXXX-XXXX)
            var cprPattern = Arguments.Page.Locator("text=/\\d{6}-\\d{4}/");
            return await cprPattern.CountAsync();
        }

        return 0;
    }
}