using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class KalenderOgMoederPage : JobnetPageObjectWithMenuBase<KalenderOgMoederPage>
{
    private readonly ILocator _bookNewMeeting, _calenderJoblogStatusApplied;

    public KalenderOgMoederPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _bookNewMeeting = Arguments.Page.GetByTestId("btn-");
        _calenderJoblogStatusApplied = Arguments.Page.Locator("[data-testid-Interview_']");   
    }

    public Task KalenderOversigtSoegteJob()
    {
        return Execute(async arguments =>
        {
            var firstElementCalenderJoblogStatusApplied = _calenderJoblogStatusApplied.First;
            await firstElementCalenderJoblogStatusApplied.ClickAsync();
            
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
