using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.UiTest;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class FindJobPage : JobnetPageObjectWithMenuBase<FindJobPage>
{

    private readonly ILocator _searchfieldOccupationOrFirm, _searchfieldCityOrArea, _searchButton, _acceptRequiredCookiesButton, _sortBy,
                              _findJobCard, _saveJobButton;

    public FindJobPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _searchfieldOccupationOrFirm = Arguments.Page.Locator("[data-testid='testId-AsyncAutocomplete'] input[role='combobox']");
        //_searchfieldCityOrArea = Arguments.Page.GetByTestId("input-searchfield-by-eller-omraade");
        _searchButton = Arguments.Page.GetByTestId("btn-searchbutton-findjob");
        _sortBy = Arguments.Page.GetByTestId("input-sorter-annoncevisning");
        _acceptRequiredCookiesButton = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Accepter alle cookies" });
        _findJobCard = Arguments.Page.Locator("[data-testid^='text-findjob-kort']"); //todo sæt id i jobnet kode
        _saveJobButton = Arguments.Page.Locator("[data-testid^='btn-favourite']");
    }

    public Task SoegningFindJob(string stilling = "elektriker", string by ="københavn")
    {
        return Execute(async arguments =>
        {
            var firstElementVisibleFindJobCard = _findJobCard.First;
            await firstElementVisibleFindJobCard.IsVisibleAsync();
            await _searchfieldOccupationOrFirm.FillAsync(stilling + " " + by);
            await _searchButton.ClickAsync();
        });
    }
    public Task OpretGemtJob(string stilling = "elektriker", string by = "københavn")
    {
        return Execute(async arguments =>
        {
            var firstElementVisibleFindJobCard = _findJobCard.First;
            await firstElementVisibleFindJobCard.IsVisibleAsync();
            await _saveJobButton.First.ClickAsync();
            

        });
    }
    public async Task AcceptCookies()
    {
        await _acceptRequiredCookiesButton.ClickAsync();
    }
}

   