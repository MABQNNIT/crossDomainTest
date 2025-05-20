using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class GemteJobsPage : JobnetPageObjectWithMenuBase<GemteJobsPage>
{

    private readonly ILocator _searchfieldOccupationOrFirm, _searchfieldCityOrArea, _searchButton, _acceptRequiredCookiesButton, _sortBy,
                              _findJobCard, _saveJobButton;

    public GemteJobsPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _searchfieldOccupationOrFirm = Arguments.Page.Locator("[data-testid='testId-AsyncAutocomplete'] input[role='combobox']");
        //_searchfieldCityOrArea = Arguments.Page.GetByTestId("input-searchfield-by-eller-omraade");
        _searchButton = Arguments.Page.GetByTestId("btn-searchbutton-findjob");
        _sortBy = Arguments.Page.GetByTestId("input-sorter-annoncevisning");
        _acceptRequiredCookiesButton = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Accepter alle cookies" });
        _findJobCard = Arguments.Page.Locator("[class^='card-content']"); //todo sæt id i jobnet kode
        _saveJobButton = Arguments.Page.Locator("[data-testid^='btn-favorite']");
    }


    public Task OpretGemtJob(string stilling = "elektriker", string by = "københavn")
    {
        return Execute(async arguments =>
        {
            var firstElementVisibleFindJobCard = _findJobCard.First;
            await firstElementVisibleFindJobCard.IsVisibleAsync();
            await _searchfieldOccupationOrFirm.FillAsync(stilling + " " + by);
            await _searchButton.ClickAsync();
            await _saveJobButton.First.ClickAsync();

        });
    }

    public Task VerificerGemtJob(string gemteJobId)
    {
        return Execute(async arguments =>
        {
            var savedJobAds = await _findJobCard.AllAsync(); // await the task
            foreach (var job in savedJobAds)
            {

                var jobId = await job.Locator("[data-testid^='btn-favorite']").GetAttributeAsync("data-testid");
                if (jobId == gemteJobId)
                {
                    Console.WriteLine($"Found job with correct ID: {jobId}");
                    break;
                }
            }


        });
    }

    public async Task AcceptCookies()
    {
        await _acceptRequiredCookiesButton.ClickAsync();
    }
}

   