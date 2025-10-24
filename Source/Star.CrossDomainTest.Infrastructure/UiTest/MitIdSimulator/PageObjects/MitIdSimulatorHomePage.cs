using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Ui;

namespace Star.CrossDomainTest.Infrastructure.UiTest.MitIdSimulator.PageObjects;

public class MitIdSimulatorHomePage : PageObjectBase<CreateIdentityPage>
{
    protected override string ExpectedTitleFragment => throw new NotSupportedException();

    public MitIdSimulatorHomePage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
    }

    public override async Task Goto()
    {
        // Navigate to the URL (from config)
        await Arguments.Page.GotoAsync(Arguments.BaseUri.ToString());

        // Wait for the main page to load
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 40000 });
    }

    public async Task<CreateIdentityPage> GotoCreateIdentityPage()
    {
        await Arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Create Identity" }).ClickAsync();
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 40000 });

        return new CreateIdentityPage(Arguments);
    }

    public Task<SearchResultPage> SearchIdentity(string cpr)
    {
        return Execute(async args =>
        {
            await Arguments.Page.GetByName("searchValue").ClickAsync();
            await Arguments.Page.GetByName("searchValue").FillAsync(cpr);
            await Arguments.Page.Keyboard.UpAsync("Escape");
            //await Arguments.Page.GetByName("searchValue").PressAsync("Enter");
            await Task.Delay(500);

            await Arguments.Page.GetById("searchBtn").ClickAsync();
        }).ContinueWith(_ => new SearchResultPage(Arguments));
    }
}
