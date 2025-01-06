using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.UiTest;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class FindJobPage : JobnetPageObjectWithMenuBase<FindJobPage>
{

    private readonly ILocator _searchfieldOccupationOrFirm, _searchfieldCityOrArea, _searchButton, _acceptRequiredCookiesButton, _sortBy;

    public FindJobPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _searchfieldOccupationOrFirm = Arguments.Page.GetByTestId("input-searchfield-stilling-eller-virksomhed");
        _searchfieldCityOrArea = Arguments.Page.GetByTestId("input-searchfield-by-eller-omraade");
        _searchButton = Arguments.Page.GetByTestId("btn-searchbutton-findjob");
        _sortBy = Arguments.Page.GetByTestId("input-sorter-annoncevisning");
        _acceptRequiredCookiesButton = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Accepter alle cookies" });
    }

    public Task SoegningFindJob(string stilling = "elektriker", string by ="københavn")
    {
        return Execute(async arguments =>
        {
            await _searchfieldOccupationOrFirm.FillAsync(stilling);
            await _searchfieldCityOrArea.FillAsync(by);
            await _searchButton.ClickAsync();
        });
    }

    public async Task AcceptCookies()
    {
        await _acceptRequiredCookiesButton.ClickAsync();
    }
}

   