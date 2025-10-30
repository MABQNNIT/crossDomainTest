using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class KalenderOgMoederPage : JobnetPageObjectWithMenuBase<KalenderOgMoederPage>
{
    private readonly ILocator _bookNewMeeting, _calenderJoblogStatusApplied, _closeCurrentModal;

    private readonly Task _waitNetworkIdle, _waitDOMContentLoaded, _waitCallResponseOccupationSearch200BFF, _waitCallResponseGetPostalDistricy200BFF;

    public KalenderOgMoederPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _bookNewMeeting = Arguments.Page.Locator("a[href*='BookMeeting'][href*='CitizenInitiatedBooking']");
        _calenderJoblogStatusApplied = Arguments.Page.Locator("[data-testid^='btn-']");
        _closeCurrentModal = Arguments.Page.Locator("button.modal-close:has(svg[aria-hidden='false'])");

        _waitNetworkIdle = Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        _waitDOMContentLoaded = Arguments.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
    }

    public Task KalenderOversigtSoegteJob()
    {
        return Execute(async arguments =>
        {
            await _waitNetworkIdle;
            await _waitDOMContentLoaded;
            var firstElementCalenderJoblogStatusApplied = _calenderJoblogStatusApplied.First;
            await firstElementCalenderJoblogStatusApplied.ClickAsync();
            await _closeCurrentModal.ClickAsync();

            //tjek at den joblog vi har oprettet (og har status søgt) vises i kalenderen den dag stillingen er søgt.
            //herefter indsæt trin som tager os tilbage til jobloggen
        });
    }

    public Task GennemfoerMoedebookingFlow()
    {
        return Execute(async arguments =>
        {
            var firstElementCalenderJoblogStatusApplied = _calenderJoblogStatusApplied.First;
            await firstElementCalenderJoblogStatusApplied.ClickAsync();

        });
    }

}
