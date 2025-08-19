namespace Star.CrossDomainTest.Infrastructure.Facades.JobAG_ext.PageObjects;
public class SearchCvsPage : JobAGPageObjectBase<SearchCvsPage>
{
    public SearchCvsPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {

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
