using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class GemteJobsPage : JobnetPageObjectWithMenuBase<GemteJobsPage>
{

    private readonly ILocator _searchfieldOccupationOrFirm, _searchfieldCityOrArea, _searchButton, _acceptRequiredCookiesButton, _sortBy,
                              _findJobCard, _saveJobButton;

    private readonly Task _waitNetworkIdle, _waitDOMContentLoaded, _waitCallResponse200BFF;



    public GemteJobsPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _searchfieldOccupationOrFirm = Arguments.Page.Locator("[data-testid='testId-AsyncAutocomplete'] input[role='combobox']");
        //_searchfieldCityOrArea = Arguments.Page.GetByTestId("input-searchfield-by-eller-omraade");
        _searchButton = Arguments.Page.GetByTestId("btn-searchbutton-findjob");
        _sortBy = Arguments.Page.GetByTestId("input-sorter-annoncevisning");
        _acceptRequiredCookiesButton = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Accepter alle cookies" });
        _findJobCard = Arguments.Page.Locator("[class^='card-content']"); //todo sæt id i jobnet kode
        _saveJobButton = Arguments.Page.Locator("[data-testid^='btn-favorite']");

        //waits
        _waitNetworkIdle = Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        _waitDOMContentLoaded = Arguments.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        _waitCallResponse200BFF = Arguments.Page.WaitForResponseAsync(response => response.Url.Contains("/bff/OccupationSearch?searchString") && response.Status == 200);
        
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
            var favoriteBtn = Arguments.Page.Locator($"[data-testid='{gemteJobId}']");

            await favoriteBtn.WaitForAsync(new() { State = WaitForSelectorState.Visible});

            // Get all job cards
            var savedJobAds = await _findJobCard.AllAsync();

            if (savedJobAds.Count == 0)
                Assert.Fail("No saved job ads found.");

            //  Look for the correct job ID
            bool found = false;
            foreach (var job in savedJobAds)
            {
                var btn = job.Locator("[data-testid^='btn-favorite']");
                await btn.WaitForAsync(new() { State = WaitForSelectorState.Visible });

                var jobId = await btn.GetAttributeAsync("data-testid");
                if (jobId == gemteJobId)
                {
                    await Console.Out.WriteLineAsync($"Found job with correct ID: {jobId}");
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                Assert.Fail($"Job with ID {gemteJobId} not found among saved jobs.");
            }

        });
    }

    public async Task AcceptCookies()
    {
        await _acceptRequiredCookiesButton.ClickAsync();
    }
}

   