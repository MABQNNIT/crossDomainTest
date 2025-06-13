using Microsoft.Playwright;
using System.Runtime.ConstrainedExecution;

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

    public async Task<StatusPage> LookupPerson(string? cpr = null)
    {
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
            await Arguments.Page.GotoAsync("https://landssupportt12.startest.dk/PersonAdvancedSearch/PersonAdvancedSearch");
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 15000 });
            return new AdvancedPersonSearchPage(arguments);
        });
    }
}