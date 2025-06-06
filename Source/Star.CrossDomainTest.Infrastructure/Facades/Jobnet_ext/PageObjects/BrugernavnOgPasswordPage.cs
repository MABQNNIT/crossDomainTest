using Microsoft.Playwright;
using NUnit.Framework;
using Star.CrossDomainTest.Infrastructure.UiTest;
using System.Composition;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class BrugernavnOgPasswordPage : JobnetPageObjectWithMenuBase<BrugernavnOgPasswordPage>
{
    private readonly ILocator _bookMeetingButton, _immediateBookingButton, _immediateBookingCard, _expiredOccupationsButton, _jobmatchCvButton, _informationCvButton;

    public BrugernavnOgPasswordPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _bookMeetingButton = Arguments.Page.GetByTestId("");
        _immediateBookingButton = Arguments.Page.GetByTestId("");
        _immediateBookingCard = Arguments.Page.GetByTestId("");
        _expiredOccupationsButton = Arguments.Page.GetByTestId("");
        _jobmatchCvButton = Arguments.Page.GetByTestId("");
        _informationCvButton = Arguments.Page.GetByTestId("");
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
    public Task AcceptCookies()
    {
        if (!Arguments.IsHeadLess)
        {
        }

        return Task.CompletedTask;
    }


}

