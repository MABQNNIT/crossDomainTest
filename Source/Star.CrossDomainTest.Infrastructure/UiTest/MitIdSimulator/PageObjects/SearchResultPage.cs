using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.UiTest.MitIdSimulator.PageObjects;

public class SearchResultPage : PageObjectBase<SearchResultPage>
{
    protected override string ExpectedTitleFragment => throw new NotSupportedException();

    public SearchResultPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
    }

    public override async Task Goto()
    {
        // Navigate to the URL (from config)
        await Arguments.Page.GotoAsync(Arguments.BaseUri.ToString());

        // Wait for the main page to load
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 40000 });
    }

    public async Task<List<string>> GetSearchResults()
    {
        var noResultsElement = Arguments.Page.Locator("text=No identities found");
        if (await noResultsElement.IsVisibleAsync())
        {
            return new List<string>();
        }

        var resultElements = Arguments.Page.Locator("tr > td:first-child");

        var results = new List<string>();

        foreach (var item in await resultElements.ElementHandlesAsync())
        {
            string text = await item.InnerTextAsync();
            results.Add(text);
        }

        return results;
    }
}
