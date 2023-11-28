using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss.PageObjects;

public class FrontPage : LssPageObjectBase<FrontPage>
{
    private readonly ILocator _searchCprInput;
    private readonly ILocator _searchButton;

    public FrontPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _searchCprInput = Arguments.Page.GetByTestId("PersonSearchTextBox").First;
        _searchButton = Arguments.Page.GetByTestId("PersonSearchButton").First;
    }

    public async Task<StatusPage> SearchPerson(string? cpr = null)
    {
        return await Execute(async arguments =>
        {
            await _searchCprInput.FillAsync(cpr ?? Arguments.TestExecutor.TestPerson.CivilRegistrationIdentifier);
            await _searchButton.ClickAsync();
            return new StatusPage(arguments);
        });
    }
}