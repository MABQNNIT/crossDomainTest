using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class KalenderOgMoederPage : JobnetPageObjectWithMenuBase<KalenderOgMoederPage>
{
    private readonly ILocator _bookNewMeating, _calenderJoblogStatusApplied;

    public KalenderOgMoederPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _bookNewMeating = Arguments.Page.GetByTestId("btn-");
        _calenderJoblogStatusApplied = Arguments.Page.GetByTestId("");
    }

    public Task KalenderOversigtSoegteJob()
    {
        return Execute(async arguments =>
        {
            //tjek at den joblog vi har oprettet (og har status søgt) vises i kalenderen den dag stillingen er søgt.
            //herefter indsæt trin som tager os tilbage til jobloggen
        });
    }

}
