using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.UiTest;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class FindJobPage : JobnetPageObjectWithMenuBase<FindJobPage>
{

    private readonly ILocator _searchfieldOccupationOrFirm, _searchfieldCityOrArea, _searchButton, _acceptRequiredCookiesButton, _sortBy,
                              _findJobCard, _saveJobButtons;

    private readonly Task _waitNetworkIdle, _waitDOMContentLoaded, _waitCallResponseOccupationSearch200BFF, _waitCallResponseGetPostalDistricy200BFF;


    public FindJobPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _searchfieldOccupationOrFirm = Arguments.Page.Locator("[data-testid='testId-AsyncAutocomplete'] input[role='combobox']");
        //_searchfieldCityOrArea = Arguments.Page.GetByTestId("input-searchfield-by-eller-omraade");
        _searchButton = Arguments.Page.GetByTestId("btn-searchbutton-findjob");
        _sortBy = Arguments.Page.GetByTestId("input-sorter-annoncevisning");
        _acceptRequiredCookiesButton = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Accepter alle cookies" });
        _findJobCard = Arguments.Page.Locator("[data-testid^='text-findjob-kort']"); //todo sæt id i jobnet kode
        _saveJobButtons = Arguments.Page.Locator("[data-testid^='btn-favorite-']");

        _waitNetworkIdle = Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        _waitDOMContentLoaded = Arguments.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        _waitCallResponseOccupationSearch200BFF = Arguments.Page.WaitForResponseAsync(response => response.Url.Contains("/bff/OccupationSearch?") && response.Status == 200);
        _waitCallResponseGetPostalDistricy200BFF = Arguments.Page.WaitForResponseAsync(response => response.Url.Contains("bff/EksterneData/GetPostalDistricts?") && response.Status == 200);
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
    public async Task<string> OpretGemtJob(string stilling = "elektriker", string by = "københavn")
    {
        return await Execute(async () =>
        {
            var firstElementVisibleFindJobCard = _findJobCard.First;
            await firstElementVisibleFindJobCard.IsVisibleAsync();
            await _waitNetworkIdle;
            await _waitDOMContentLoaded;
            var saveButton = _saveJobButtons.First;
            var saveButtonDataTestId = await saveButton.GetAttributeAsync("data-testid");
            //var txt = await saveButton.InnerHTMLAsync();
            //var txt2 = await saveButton.TextContentAsync();
            string id = saveButtonDataTestId.ToString();
            await saveButton.ClickAsync();
            return id!;
        });
    }

    public async Task AcceptCookies()
    {
        await _acceptRequiredCookiesButton.ClickAsync();
    }
}