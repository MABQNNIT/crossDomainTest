using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobAG_ext.PageObjects;
public class SearchCvsPage : JobAGPageObjectBase<SearchCvsPage>
{
    private readonly string Path = "/cv/cv-soegning";

    public SearchCvsPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {

    }

    public override async Task Goto()
    {
        await Arguments.Page.GotoAsync($"{Arguments.BaseUri.ToString()}{Path}");
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = _loadStateTimeout });
    }

    public async Task<bool> CanSearchCvs()
    {
        Task<int> rows = Task.FromResult(0);

        await Execute(async args =>
        {
            var searchButton = args.Page.Locator("button[type=\"submit\"]:not(.fds-modal button)");

            await searchButton.ClickAsync();

            // Wait for search results
            await args.Page.WaitForTimeoutAsync(10000);

            rows = args.Page.Locator("tr").CountAsync();
        });

        return await rows > 0;
    }
}
