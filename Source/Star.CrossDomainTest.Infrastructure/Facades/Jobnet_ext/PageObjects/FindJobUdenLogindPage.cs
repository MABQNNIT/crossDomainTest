using FluentAssertions;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class FindJobUdenLogindPage : JobnetPageObjectWithMenuBase<FindJobUdenLogindPage>
{
    private readonly ILocator _searchfieldTypeAhead, _searchfieldCityOrArea, _searchButton, _sortBy, _moreFilterOptions, _employmentType,
                                _employmentTerms, _workHours, _workHoursSlider, _workHoursSliderRhs, _workHoursSliderLhs, _occupationArea,
                                _occupationGroup, _occupationName, _geographicType, _markedText, _mobileSearchfieldTypeAhead, _mobileSearchButton,
                                _dynamicJobAdNumberDisplay;
    private readonly Task _waitNetworkIdle, _waitDOMContentLoaded, _waitCallResponse200BFF, _waitForEmploymentTypeFiltersLoad, _waitForWorkHoursFiltersLoad, _waitJobAds;


    public FindJobUdenLogindPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        //Mobile locators
        _mobileSearchfieldTypeAhead = Arguments.Page.GetByTestId("mbl-input-soegefelt-findjob");
        _mobileSearchButton = Arguments.Page.GetByTestId("mbl-btn-soegeknap-findjob");

        //Locators
        _searchfieldTypeAhead = Arguments.Page.GetByTestId("input-searchfield-stilling-eller-virksomhed").Locator("input");
        _searchButton = Arguments.Page.GetByTestId("btn-searchbutton-findjob");
        _sortBy = Arguments.Page.Locator("#findjobsortdropdown");
        _moreFilterOptions = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Vis flere søgemuligheder" });
        _employmentType = Arguments.Page.Locator("#employment-type-dropdown");
        _employmentTerms = Arguments.Page.Locator("#employment-terms-dropdown");
        _workHours = Arguments.Page.Locator("#arbejdstid-dropdown-find-job");
        _workHoursSlider = Arguments.Page.Locator("#workHoursSlider");
        _workHoursSliderRhs = Arguments.Page.Locator("#workHoursSliderrhs");
        _workHoursSliderLhs = Arguments.Page.Locator("#workHoursSliderlhs");
        _occupationArea = Arguments.Page.Locator("#Occupation-area-dropdown");
        _occupationGroup = Arguments.Page.Locator("#Occupation-group-dropdown");
        _occupationName = Arguments.Page.Locator(".select__control").Last;
        _geographicType = Arguments.Page.Locator("#geographic-type-dropdown");
        _markedText = Arguments.Page.Locator("mark");
        _dynamicJobAdNumberDisplay = Arguments.Page.Locator("p.FindJob_stillinger-text__WaehM");
        _waitNetworkIdle = Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        _waitDOMContentLoaded = Arguments.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        _waitCallResponse200BFF = Arguments.Page.WaitForResponseAsync(response => response.Url.Contains("/bff/FindJob/Search?") && response.Status == 200);
        _waitForEmploymentTypeFiltersLoad = Arguments.Page.WaitForFunctionAsync(@"
() => {
    const options = document.querySelectorAll('#employment-terms-dropdown option');
    return Array.from(options).some(o => {
        const match = o.textContent.match(/\((\d+)\)/);
        return match && parseInt(match[1]) > 0;
    });
}
");
        _waitForWorkHoursFiltersLoad = Arguments.Page.WaitForFunctionAsync(@"
() => {
    const options = document.querySelectorAll('#arbejdstid-dropdown-find-job option');
    return Array.from(options).some(o => {
        const match = o.textContent.match(/\((\d+)\)/);
        return match && parseInt(match[1]) > 0;
    });
}
");
        _waitJobAds = Arguments.Page.WaitForSelectorAsync("[class^='card-content']", new() { State = WaitForSelectorState.Attached });

    }

    public Task SoegningFindJobUdenLogInd(string stilling = "Elektriker", string by = "Odense", string? device = null)
    {
        return Execute(async arguments =>
        {
            if ((!string.IsNullOrEmpty(device) && !device.Contains("Desktop")))
            {
                await _mobileSearchfieldTypeAhead.FillAsync(stilling + " " + by);
                await _mobileSearchButton.ClickAsync();
            }
            else
            {
                await _searchfieldTypeAhead.FillAsync(stilling + " " + by);
                await _searchButton.ClickAsync();
            }
        });
    }

    public Task FilterAnsaettelsesVarighedFindJobUdenLogInd()
    {
        return Execute(async arguments =>
        {
            await _moreFilterOptions.ClickAsync();
            await Expect(_employmentType).ToBeVisibleAsync();
            await _employmentType.SelectOptionAsync("Permanent");
            await Expect(_employmentType).ToHaveValueAsync("Permanent");
            await _employmentType.SelectOptionAsync("Temporary");
            await Expect(_employmentType).ToBeVisibleAsync();
            await Expect(_employmentType).ToHaveValueAsync("Temporary");

        });
    }

    public Task FilterAnsaettelsesVilkårFindJobUdenLogInd()
    {
        return Execute(async arguments =>
        {
            await _moreFilterOptions.ClickAsync();
            await Expect(_employmentTerms).ToBeVisibleAsync();
            await _waitNetworkIdle;
            await _waitDOMContentLoaded;
            await _waitForEmploymentTypeFiltersLoad;


            var optionTexts = await _employmentTerms
     .Locator("option:not([disabled])")
     .EvaluateAllAsync<string[]>("options => options.map(o => o.textContent).filter(t => t)");

            // Loop through and test each option by value, but parse number from text
            foreach (var optionText in optionTexts)
            {
                // Find the corresponding option value by matching text or get all options as a locator if needed
                var optionValue = await _employmentTerms
      .Locator("option")
      .Filter(new() { HasTextString = optionText })
      .EvaluateAsync<string>("o => o.value");

                await _employmentTerms.ScrollIntoViewIfNeededAsync();
                await Expect(_employmentTerms).ToBeVisibleAsync();
                await _employmentTerms.SelectOptionAsync(optionValue);
                await Expect(_employmentTerms).ToHaveValueAsync(optionValue);

                await Arguments.Page.WaitForSelectorAsync("[class^='card-content']", new() { State = WaitForSelectorState.Attached });
                await _waitForEmploymentTypeFiltersLoad;

                if (int.TryParse(Regex.Match(optionText, @"\((\d+)\)").Groups[1].Value, out int numberOfJobAds))
                {
                    await Console.Out.WriteLineAsync($"Number of job ads: {numberOfJobAds}");
                }
                else
                {
                    await Console.Out.WriteLineAsync("Failed to extract a valid number.");
                }

                await Arguments.Page.WaitForSelectorAsync("[class^='card-content']", new() { State = WaitForSelectorState.Attached });

                await Arguments.Page.WaitForTimeoutAsync(100);

                var match = Regex.Match(await _dynamicJobAdNumberDisplay.InnerTextAsync(), @"\d{1,3}(?:\.\d{3})*");
                int jobAdsNumber = 0;

                if (match.Success)
                {
                    var rawNumber = match.Value;                   // e.g. "5.216"
                    var cleanNumber = rawNumber.Replace(".", "");  // "5216"
                    jobAdsNumber = int.Parse(cleanNumber);         // parsed to int 5216
                }

                if (jobAdsNumber == 0)
                {
                    await Console.Out.WriteLineAsync("Ingen stillinger");
                }
                else
                {
                    Console.Out.WriteLine(jobAdsNumber);
                }

                if (jobAdsNumber == 1 && numberOfJobAds == 0)
                {
                    throw new Exception("No job ads found when choosen occupation show displays availble jobs");
                }
                else
                {
                    jobAdsNumber.Should().Be(numberOfJobAds);
                }
            }
        });
    }

    public Task FilterFagområdeFindJobUdenLogInd(string? device = null)
    {
        return Execute(async arguments =>
        {
            await _moreFilterOptions.ClickAsync();
            await Expect(_occupationArea).ToBeVisibleAsync();
            await _occupationArea.SelectOptionAsync("10000");
            await Expect(_occupationArea).ToHaveValueAsync("10000");
            await _occupationGroup.SelectOptionAsync("10010");
            await Expect(_occupationGroup).ToHaveValueAsync("10010");
            await _waitCallResponse200BFF;
            await _waitDOMContentLoaded;
            await _occupationName.ClickAsync();
            await Arguments.Page.GetByText(new Regex($@"Specialsygeplejerske \(\d+\)")).ClickAsync();
            await _waitCallResponse200BFF;
            await Arguments.Page.WaitForSelectorAsync("[class^='card-content']", new() { State = WaitForSelectorState.Attached });

            var text = "";
            int numberOfJobAds = 0; // <-- declare it BEFORE parsing
            if ((!string.IsNullOrEmpty(device) && !device.Contains("Desktop")))
            {
                text = await Arguments.Page.GetByText(new Regex($@"Specialsygeplejerske \(\d+\)")).InnerTextAsync();
            }
            else             
            {
                text = await Arguments.Page.GetByText(new Regex($@"Specialsygeplejerske \(\d+\)")).Last.InnerTextAsync();
            }

            var adsMatch = Regex.Match(text, @"\((\d+)\)");

            if (adsMatch.Success && int.TryParse(adsMatch.Groups[1].Value, out numberOfJobAds))
            {
                await Console.Out.WriteLineAsync($"Extracted number: {numberOfJobAds}");
            }
            else
            {
                await Console.Out.WriteLineAsync("Failed to extract number of job ads.");
            }

            await Arguments.Page.Keyboard.PressAsync("Tab");
            await _waitCallResponse200BFF;
            await Arguments.Page.WaitForSelectorAsync("[class^='card-content']", new() { State = WaitForSelectorState.Attached });

            var match = Regex.Match(await Arguments.Page.Locator("p.FindJob_stillinger-text__WaehM")
                .InnerTextAsync(), @"\d{1,3}(?:\.\d{3})*");

            int jobAdsNumber = 0;

            if (match.Success)
            {
                var rawNumber = match.Value;
                var cleanNumber = rawNumber.Replace(".", "");
                jobAdsNumber = int.Parse(cleanNumber);
            }

            await _waitJobAds;

            if (jobAdsNumber == 0)
            {
                await Console.Out.WriteLineAsync("Ingen stillinger");
            }
            else
            {
                Console.Out.WriteLine(jobAdsNumber);
            }

            if (jobAdsNumber == 1 && numberOfJobAds == 0)
            {
                throw new Exception("No job ads found when chosen occupation display shows available jobs");
            }
            else
            {
                jobAdsNumber.Should().Be(numberOfJobAds);
            }

        });
    }
    public Task FilterGeografiskInddelingFindJobUdenLogInd()
    {
        return Execute(async arguments =>
        {
            await _moreFilterOptions.ClickAsync();
            await Expect(_geographicType).ToBeVisibleAsync();
            await Expect(_geographicType).ToHaveValueAsync("Region");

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

            await _waitCallResponse200BFF;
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
            await _waitForWorkHoursFiltersLoad;
            await _waitDOMContentLoaded;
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
                    await Console.Out.WriteLineAsync($"Extracted number: {adNumber}");
                }
                else
                {
                    await Console.Out.WriteLineAsync("Number not found in option text.");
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

    public Task SorteringFindJobUdenLogInd(string stilling = "Elektriker", string by = "København", string? device = null)
    {
        return Execute(async arguments =>
        {
            if ((!string.IsNullOrEmpty(device) && !device.Contains("Desktop")))
            {
                await _mobileSearchfieldTypeAhead.FillAsync(stilling + " " + by);
                await _mobileSearchButton.ClickAsync();
            }
            else
            {
                await _searchfieldTypeAhead.FillAsync(stilling + " " + by);
                await _searchButton.ClickAsync();
            }
            await _waitNetworkIdle;
            await Expect(_sortBy).ToHaveValueAsync("PublicationDate");
            await _sortBy.SelectOptionAsync("BestMatch");
            await Expect(_sortBy).ToHaveValueAsync("BestMatch");
            await _sortBy.SelectOptionAsync("ApplicationDate");
            await Expect(_sortBy).ToHaveValueAsync("ApplicationDate");
            await _sortBy.SelectOptionAsync("PublicationDate");
            await Expect(_sortBy).ToHaveValueAsync("PublicationDate");
        });
    }

    public Task SøgningMarkeretMedFedFindJobUdenLogInd(string stilling = "Bager", string by = "")
    {
        return Execute(async arguments =>
        {
            string searchWordStringWithQuotsationMarks = "\"i Bageriet\"";
            string searchWordString = "i Bageriet";

            await _searchfieldTypeAhead.FillAsync(stilling + " " + by);
            await _searchButton.ClickAsync();
            await _waitNetworkIdle;

            var markedTexts = _markedText; // Locator
            var countOfMarkedText = await markedTexts.CountAsync();

            for (int i = 0; i < countOfMarkedText; i++)
            {
                // Verify that the <mark> elements contain the expected text
                await Expect(markedTexts.Nth(i)).ToHaveTextAsync(stilling, new() { IgnoreCase = true });

            }

            await _searchfieldTypeAhead.FillAsync(searchWordStringWithQuotsationMarks);
            await _searchButton.ClickAsync();
            await _waitNetworkIdle;

            markedTexts = _markedText;
            var countSearchWordString = await markedTexts.CountAsync();
            for (int i = 0; i < countSearchWordString; i++)
            {

                // Verify that the <mark> elements contain the expected text
                await Expect(markedTexts.Nth(i)).ToHaveTextAsync(searchWordString, new() { IgnoreCase = true });
            }

            await _waitJobAds;

            var ellipseslocator = Arguments.Page.Locator("[class^='jobadcard_description-paragraph']");

            // Get the count of elements that match the locator
            var ellipsesCount = await ellipseslocator.CountAsync();

            // Iterate through each element and verify the text content
            for (int i = 0; i < ellipsesCount; i++)
            {

                var textContent = await ellipseslocator.Nth(i).TextContentAsync();
                await Console.Out.WriteLineAsync($"Text inside element {i + 1}: {textContent}");

                textContent.Should().StartWith("...", $"because the text in element {i + 1} should start with ellipses");
                textContent.Should().EndWith("...", $"because the text in element {i + 1} should end with ellipses");

                // Verify that the text starts and ends with ellipses
                await Expect(ellipseslocator.Nth(i)).ToHaveTextAsync(new Regex(@"^\.\.\..*\.\.\.$"));
            }
        });
    }
}
//denne side er Find job af jobnet uden man er logget ind