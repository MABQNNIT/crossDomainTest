using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class FindJobUdenLogindPage : JobnetPageObjectWithMenuBase<FindJobUdenLogindPage>
{
    private readonly ILocator _searchfieldOccupationOrFirm, _searchfieldCityOrArea, _searchButton, _sortBy, _moreFilterOptions, _employmentType;
    

    public FindJobUdenLogindPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _searchfieldOccupationOrFirm = Arguments.Page.Locator("[data-testid='testId-AsyncAutocomplete'] input[role='combobox']");
        _searchButton = Arguments.Page.GetByTestId("btn-searchbutton-findjob");
        _sortBy = Arguments.Page.GetByTestId("input-sorter-annoncevisning");
        _moreFilterOptions = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Vis flere søgemuligheder" });
        _employmentType = Arguments.Page.Locator("#employment-type-dropdown");

    }

    public Task SoegningFindJobUdenLogInd(string stilling = "Elektriker", string by = "Odense")
    {
        return Execute(async arguments =>
        {
            await _searchfieldOccupationOrFirm.FillAsync(stilling + " " + by);            
            await _searchButton.ClickAsync();   
        });   
    }

    public Task FilterAnsættelsesVarighedFindJobUdenLogInd(string stilling = "Elektriker", string by = "Odense")
    {
        return Execute(async arguments =>
        {
            await _moreFilterOptions.ClickAsync();
            await Expect(_employmentType).ToBeVisibleAsync();
            await _employmentType.SelectOptionAsync("Fastansættelse");
            await Expect(_employmentType).ToHaveValueAsync("Fastansættelse");
            await _employmentType.SelectOptionAsync("Tidsbegrænset ansættelse");
            await Expect(_employmentType).ToBeVisibleAsync();
            await Expect(_employmentType).ToHaveValueAsync("Tidsbegrænset ansættelse");

        });
}}
//denne side er Find job af jobnet uden man er logget ind