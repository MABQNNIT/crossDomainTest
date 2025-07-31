using FluentAssertions;
using Microsoft.Playwright;
using NUnit.Framework;
using FluentAssertions;
using Star.CrossDomainTest.Infrastructure.UiTest;
using System.Composition;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class DineOpgaverPage : JobnetPageObjectWithMenuBase<DineOpgaverPage>
{

    private readonly ILocator _bookMeetingButton, _immediateBookingButton, _immediateBookingCard, _expiredOccupationsButton, _jobmatchCvButton, _informationCvButton
        , _findTaskCards;

    private readonly Task _waitNetworkIdle, _waitDOMContentLoaded, _waitCallResponseYourTasks200BFF, _waitCallResponseGetPostalDistricy200BFF, _waitForLoadedContent;


    public DineOpgaverPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _bookMeetingButton = Arguments.Page.GetByTestId("");
        _immediateBookingButton = Arguments.Page.GetByTestId("");
        _immediateBookingCard = Arguments.Page.GetByTestId("");
        _expiredOccupationsButton = Arguments.Page.GetByTestId("");
        _jobmatchCvButton = Arguments.Page.GetByTestId("");
        _informationCvButton = Arguments.Page.GetByTestId("");

        _findTaskCards = Arguments.Page.Locator(".card");

        //waits
        _waitNetworkIdle = Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        _waitDOMContentLoaded = Arguments.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        _waitCallResponseYourTasks200BFF = Arguments.Page.WaitForResponseAsync(response => response.Url.Contains("/bff/YourTasks") && response.Status == 200);
        _waitCallResponseGetPostalDistricy200BFF = Arguments.Page.WaitForResponseAsync(response => response.Url.Contains("bff/EksterneData/GetPostalDistricts?") && response.Status == 200);
        _waitForLoadedContent = Arguments.Page.WaitForSelectorAsync("[class^='card-content']", new() { State = WaitForSelectorState.Attached });

    }

    public Task GennemfoerOgTjekOpgavekortStraksbooking()
    {
        return Execute(async arguments =>
        {
            MoedebookingModal m = await TjekOgTilgåStraksbookingFlow();
            await m.GennemfoerMoedebooking();
            await TjekStrakbookingOpgavekortForsvinder();
        });
    }

    private Task<MoedebookingModal> TjekOgTilgåStraksbookingFlow()
    {
        return Execute(async arguments =>
        {
            await _immediateBookingCard.IsVisibleAsync();
            await _immediateBookingButton.ClickAsync();
            //TODO: kan først afsluttes når PLAN har afsluttet mødebookingflow
            return new MoedebookingModal(Arguments);
        });
    }

    private Task TjekStrakbookingOpgavekortForsvinder()
    {
        return Execute(async arguments =>
        {
            await (_immediateBookingCard.IsHiddenAsync()); //Hvordan verificerer vi at kortet ikke er der?
            var count = await _immediateBookingButton.CountAsync();
            Assert.That(count, Is.EqualTo(0));
        });
    }



    public Task TjekOgTilgåUdløbneStillinger()
    {
        return Execute(async arguments =>
        {
            await _expiredOccupationsButton.ClickAsync();
        });
    }

    public Task TjekOgTilgåInformationCV()
    {
        return Execute(async arguments =>
        {
            await _informationCvButton.ClickAsync();
        });
    }

    public Task FindOpgaver()
    {
        return Execute(async arguments =>
        {           
            
            await _waitCallResponseYourTasks200BFF;
            await _waitForLoadedContent;

            var taskCards = await _findTaskCards.AllAsync();

            taskCards.Count.Should().BeGreaterThan(0, "der er ingen opgaver at finde på siden Dine Opgaver. Kontroller at der er opgaver tilgængelige i testmiljøet.");
            //Assert.That(taskCards.Count, Is.GreaterThan(0), "Der er ingen opgaver at finde på siden Dine Opgaver. Kontroller at der er opgaver tilgængelige i testmiljøet.");
        });
    }
    public Task AcceptCookies()
    {
        if (TestExecutor.ShowRunningBrowser)
        {
        }

        return Task.CompletedTask;
    }
}

