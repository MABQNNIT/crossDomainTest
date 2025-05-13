using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class FindJobUdenLogindPage : JobnetPageObjectWithMenuBase<FindJobUdenLogindPage>
{
    private readonly ILocator _searchfieldOccupationOrFirm, _searchfieldCityOrArea, _searchButton, _sortBy, _moreFilterOptions, _employmentType, _workHours, _workHoursSlider, _workHoursSliderRhs, _workHoursSliderLhs, _occupationArea, _occupationGroup, _occupationName, _geographicType;
    

    public FindJobUdenLogindPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _searchfieldOccupationOrFirm = Arguments.Page.Locator("[data-testid='testId-AsyncAutocomplete'] input[role='combobox']");
        _searchButton = Arguments.Page.GetByTestId("btn-searchbutton-findjob");
        _sortBy = Arguments.Page.GetByTestId("input-sorter-annoncevisning");
        _moreFilterOptions = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Vis flere søgemuligheder" });
        _employmentType = Arguments.Page.Locator("#employment-type-dropdown");
        _workHours = Arguments.Page.Locator("#arbejdstid-dropdown-find-job");
        _workHoursSlider = Arguments.Page.Locator("#workHoursSlider");
        _workHoursSliderRhs = Arguments.Page.Locator("#workHoursSliderrhs");
        _workHoursSliderLhs = Arguments.Page.Locator("#workHoursSliderlhs");
        _occupationArea = Arguments.Page.Locator("#Occupation-area-dropdown");
        _occupationGroup = Arguments.Page.Locator("#Occupation-group-dropdown");
        _occupationName = Arguments.Page.Locator("#occupation-dropdown");
        _geographicType = Arguments.Page.Locator("#geographic-type-dropdown");

    }

    public Task SoegningFindJobUdenLogInd(string stilling = "Elektriker", string by = "Odense")
    {
        return Execute(async arguments =>
        {
            await _searchfieldOccupationOrFirm.FillAsync(stilling + " " + by);            
            await _searchButton.ClickAsync();   
        });   
    }

    public Task FilterAnsættelsesVarighedFindJobUdenLogInd()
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
    }

        public Task FilterFagområdeFindJobUdenLogInd()
    {
        return Execute(async arguments =>
        {
            await _moreFilterOptions.ClickAsync();
            await Expect(_occupationArea).ToBeVisibleAsync();
            await _occupationArea.SelectOptionAsync("Sundhed, omsorg og personlig pleje");
            await Expect(_occupationArea).ToHaveValueAsync("Sundhed, omsorg og personlig pleje");
            await _occupationGroup.SelectOptionAsync("sygepleje og jordemoderarbejde");            
            await Expect(_occupationGroup).ToHaveValueAsync("sygepleje og jordemoderarbejde");
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await _occupationName.ClickAsync();
            await Arguments.Page.GetByText(new Regex($@"Specialsygeplejerske \(\d+\)")).ClickAsync();
            await Arguments.Page.WaitForResponseAsync(response => response.Url.Contains("/bff/FindJob/Search?") && response.Status == 200);
            string[] choosenOccupationElement = (string[])await Arguments.Page.GetByText(new Regex($@"Specialsygeplejerske \(\d+\)")).AllInnerTextsAsync();
            if (int.TryParse(Regex.Match(choosenOccupationElement[1], @"\((\d+)\)").Groups[1].Value, out int numberOfJobAds))
            {
                Console.WriteLine($"Extracted number: {numberOfJobAds}");
            }
            else
            {
                Console.WriteLine("Failed to extract a valid number.");
            }
            await Arguments.Page.WaitForSelectorAsync("[class^='card-content']", new() { State = WaitForSelectorState.Attached });
            ILocator jobAds = Arguments.Page.Locator("[class^='card-content']");
            await Expect(jobAds).ToHaveCountAsync(numberOfJobAds);
        });
    }
    public Task FilterGeografiskInddelingFindJobUdenLogInd()
    {
        return Execute(async arguments =>
        {
            await _moreFilterOptions.ClickAsync();
            await Expect(_geographicType).ToBeVisibleAsync();
            await Expect (_geographicType).ToHaveValueAsync("Region");

            var options = await _geographicType.EvaluateAllAsync<string[]>("elements => elements.map(e => e.value)");
            foreach (var option in options)
            {
                await Expect(_geographicType).ToBeVisibleAsync();
                await _geographicType.SelectOptionAsync(option);
                await Expect(_geographicType).ToHaveValueAsync(option);
            }

            string choosenCountry = "Grønland";
            await _geographicType.SelectOptionAsync("Country");
            await Arguments.Page.Locator(".select__control").First.ClickAsync();
            await Arguments.Page.GetByText(new Regex($@"{choosenCountry} \(\d+\)")).ClickAsync();

            await Arguments.Page.WaitForResponseAsync(response => response.Url.Contains("/bff/FindJob/Search?") && response.Status == 200);
            //var jobAdListCountryAddresses = await Arguments.Page.Locator("div.card-content > * address").EvaluateAllAsync<string[]>("elements => elements.map(e => e.textContent.trim())");
            var jobAdListCountryAddresses = await Arguments.Page.Locator("div.card-content > * address").AllAsync();
            //verificerer at alle jobannoncer har adresse i det valgte land 

            foreach (var address in jobAdListCountryAddresses)
            {
                // Get the trimmed text content of the address using EvaluateAsync
                await Expect(address).ToHaveTextAsync(choosenCountry);
            }

            await _geographicType.SelectOptionAsync("PostalDistrict");
            await Arguments.Page.Locator("#distance-input").FillAsync("5");
            var searchFieldElement = Arguments.Page
                .GetByTestId("testId-AsyncAutocomplete")
                .Filter(new() { Has = Arguments.Page.Locator("[id='postal-district-typeahead']") });
            
            string postdistrikt = "5700";
            await searchFieldElement.GetByRole(AriaRole.Combobox).FillAsync(postdistrikt);
            await Task.WhenAll(
                Arguments.Page.WaitForResponseAsync(response => response.Url.Contains("/bff/FindJob/Search?") && response.Status == 200),
                Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle));
            await searchFieldElement.GetByRole(AriaRole.Combobox).PressAsync("Enter");
            await Arguments.Page.WaitForSelectorAsync("div.card-content address", new() { State = WaitForSelectorState.Attached });
            var jobAdListAddresses = await Arguments.Page.Locator("div.card-content > * address").AllAsync();

            foreach (var address in jobAdListAddresses)
            {
                await Expect(address).ToHaveTextAsync(new Regex(postdistrikt));
            }

        });
    }

    public Task FilterArbejdstidTimeangivelseFindJobUdenLogInd()
    {
        return Execute(async arguments =>
        {
            await _moreFilterOptions.ClickAsync();
            await Expect(_employmentType).ToBeVisibleAsync();
            await _employmentType.SelectOptionAsync("Fastansættelse");
            await Expect(_employmentType).ToHaveValueAsync("Fastansættelse");
            await _workHours.SelectOptionAsync("Fuldtid");
            await Expect(_workHours).ToHaveValueAsync("Fuldtid");
            await _workHours.SelectOptionAsync("Deltid");
            await Expect(_workHours).ToHaveValueAsync("Deltid");
            await _workHours.SelectOptionAsync("DeltidWithWorkHours");
            await Expect(_workHours).ToHaveValueAsync("DeltidWithWorkHours");
            await Expect(_workHoursSlider).ToBeVisibleAsync();
            
            await _workHoursSlider.ClickAsync();
            var ariaValueNowRhs = await _workHoursSliderRhs.GetAttributeAsync("aria-valuenow");
            int valueRhsNow = int.Parse(ariaValueNowRhs);

            for (; valueRhsNow >= 10; valueRhsNow--)
            {
            await _workHoursSliderRhs.PressAsync("ArrowLeft");
            }

            var ariaValueNowLhs = await _workHoursSliderRhs.GetAttributeAsync("aria-valuenow");
            int valueLhsNow = int.Parse(ariaValueNowLhs);
            for (; valueLhsNow >= 5; valueLhsNow--)
            {
                await _workHoursSliderLhs.PressAsync("ArrowRight");
            }
            await Arguments.Page.WaitForResponseAsync(response => response.Url.Contains("/bff/FindJob/Search?") && response.Status == 200);
            await Arguments.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
            // Locate the <option> element under the select
            var optionLocator = Arguments.Page.Locator("select#arbejdstid-dropdown-find-job option").Filter(new LocatorFilterOptions
            {
                HasTextString = "Deltid - job med timeangivelse"
            });

            var optionText = await optionLocator.First.TextContentAsync();
            string adNumber = null;
            if (!string.IsNullOrEmpty(optionText))
            {
                var match = Regex.Match(optionText, @"\((\d+)\)");
                if (match.Success)
                {
                    adNumber = match.Groups[1].Value;
                    Console.WriteLine($"Extracted number: {adNumber}");
                }
                else
                {
                    Console.WriteLine("Number not found in option text.");
                }
            }

            if (adNumber != null && adNumber != "0")
            {
                var adNumberElement = Arguments.Page.Locator("[class^='FindJob_stillinger-text']");
                await Expect(adNumberElement).ToContainTextAsync(adNumber);
            }
            else
            {
                var noResultElement = Arguments.Page.Locator("[class^='FindJob_no-result-search-text-content']");
                await Expect(noResultElement).ToContainTextAsync("Der er ingen søgeresultater, der passer til dine søgekriterier.");
            }


        });
    }
}
//denne side er Find job af jobnet uden man er logget ind