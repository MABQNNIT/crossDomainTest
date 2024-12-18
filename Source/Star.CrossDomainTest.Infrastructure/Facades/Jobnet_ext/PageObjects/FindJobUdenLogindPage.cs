using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class FindJobUdenLogindPage : JobnetPageObjectWithMenuBase<FindJobUdenLogindPage>
{
    private readonly ILocator _searchfieldOccupationOrFirm, _searchfieldCityOrArea, _searchButton, _sortBy;

    public FindJobUdenLogindPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _searchfieldOccupationOrFirm = Arguments.Page.GetByTestId("input-searchfield-stilling-eller-virksomhed");
        _searchfieldCityOrArea = Arguments.Page.GetByTestId("input-searchfield-by-eller-omraade");
        _searchButton = Arguments.Page.GetByTestId("btn-searchbutton-findjob");
        _sortBy = Arguments.Page.GetByTestId("input-sorter-annoncevisning");
    }

    public Task SoegningFindJob(string stilling = "Elektriker", string by = "Odense")
    {
        return Execute(async arguments =>
        {
            await _searchfieldOccupationOrFirm.FillAsync(stilling);
            await _searchfieldCityOrArea.FillAsync(by);
            await _searchButton.ClickAsync();   
        });   
    }

    public Task AcceptCookies()
    {
        if (!Arguments.IsHeadLess)
        {
        }

        return Task.CompletedTask;
    }
}
//denne side er Find job af jobnet uden man er logget ind