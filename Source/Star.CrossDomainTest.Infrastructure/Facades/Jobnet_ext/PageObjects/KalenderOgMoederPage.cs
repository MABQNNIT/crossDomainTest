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
}
