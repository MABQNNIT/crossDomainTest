using Microsoft.Playwright;
using NUnit.Framework;
using Star.CrossDomainTest.Infrastructure.UiTest;
using System.Composition;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class DineOpgaverPage : JobnetPageObjectWithMenuBase<DineOpgaverPage>
{
    private readonly ILocator _bookMeetingButton, _immediateBookingButton, _immediateBookingCard, _expiredOccupationsButton, _jobmatchCvButton, _informationCvButton;

    public DineOpgaverPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _bookMeetingButton = Arguments.Page.GetByTestId("");
        _immediateBookingButton = Arguments.Page.GetByTestId("");
        _immediateBookingCard = Arguments.Page.GetByTestId("");
        _expiredOccupationsButton = Arguments.Page.GetByTestId("");
        _jobmatchCvButton = Arguments.Page.GetByTestId("");
        _informationCvButton = Arguments.Page.GetByTestId("");
    }

    public Task TjekOgTilgåStraksbookingFlow()
    {
        return Execute(async arguments =>
        {
            await _immediateBookingCard.IsVisibleAsync();
            await _immediateBookingButton.ClickAsync();
            //TODO: kan først afsluttes når PLAN har afsluttet mødebookingflow
            
        });
    }

    public Task TjekStrakbookingOpgavekortForsvinder()
    {
        
        return Execute(async arguments =>
        {
           await (_immediateBookingCard.IsHiddenAsync()); //Hvordan verificerer vi at kortet ikke er der?
           var count = await _immediateBookingButton.CountAsync();
           Assert.That(count, Is.EqualTo(0));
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

   