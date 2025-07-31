using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;

public class FrontPage : LssPageObjectBase<FrontPage>
{
    private readonly ILocator _searchCprInput;
    private readonly ILocator _searchButton;

    public FrontPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _searchCprInput = Arguments.Page.GetByTestId("PersonSearchTextBox").First;
        _searchButton = Arguments.Page.GetByTestId("PersonSearchButton").First;
    }

    public override async Task Goto()
    {
        // Navigate to the URL (from config)
        await Arguments.Page.GotoAsync(Arguments.BaseUri.ToString());

        // Wait for the main page to load
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 40000 });
    }

    public async Task<StatusPage> LookupPerson(string? cpr = null)
    {
        await _searchCprInput.WaitForAsync(new() { Timeout = 10000 });
        await _searchCprInput.FillAsync(cpr ?? Arguments.TestExecutor.TestPerson.CivilRegistrationIdentifier);
        await _searchButton.ClickAsync();
        return new StatusPage(Arguments);
    }

    public async Task<AdvancedPersonSearchPage> GotoAdvancedPersonSearchPage()
    {
        await Arguments.Page.GetByRole(AriaRole.Cell, new() { Name = "Søgning", Exact = true }).Locator("a").ClickAsync();
        await Arguments.Page.WaitForLoadStateAsync(LoadState.Load);

        await Arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Personer (udvidet søgning)" }).ClickAsync();
        await Arguments.Page.WaitForLoadStateAsync(LoadState.Load);
        return new AdvancedPersonSearchPage(Arguments);
    }

    public Task<AdvancedPersonSearchPage> GotoAdvancedPersonSearch()
    {
        return Execute(async arguments =>
        {
            await Arguments.Page.GotoAsync($"{arguments.BaseUri}PersonAdvancedSearch/PersonAdvancedSearch");
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 20000 });
            return new AdvancedPersonSearchPage(arguments);
        });
    }
}