using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.UiTest;

namespace Star.CrossDomainTest.Infrastructure.Facades.TaxonomyAdmin.PageObjects;

public class FrontPage : TaxonomyAdminPageObjectBase<FrontPage>
{
    //private readonly ILocator _searchCprInput;
    //private readonly ILocator _searchButton;

    public FrontPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        //_searchCprInput = Arguments.Page.GetByRole(AriaRole.Textbox);
        //_searchButton = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Submit" });
    }

    //public async Task<StatusPage> SearchPerson(string? cpr = null)
    //{
    //    await _searchCprInput.FillAsync(cpr ?? Arguments.TestExecutor.TestPerson.CivilRegistrationIdentifier);
    //    await _searchButton.ClickAsync();
    //    return new StatusPage(Arguments);
    //}
}