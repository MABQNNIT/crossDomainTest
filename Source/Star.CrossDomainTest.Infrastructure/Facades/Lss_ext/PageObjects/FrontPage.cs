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

    public Task<StatusPage> LookupPerson(string? cpr = null)
    {
        return Execute(async arguments =>
        {
            await _searchCprInput.FillAsync(cpr ?? Arguments.TestExecutor.TestPerson.CivilRegistrationIdentifier);
            await _searchButton.ClickAsync();
            return new StatusPage(arguments);
        });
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