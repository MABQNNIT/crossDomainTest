using MassTransit.Contracts.Conductor;
using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class DitJobnetPage : JobnetPageObjectWithMenuBase<DitJobnetPage>
{
    private readonly ILocator _yourJobnetTopmenu, _yourCvInformationSidemenu, _yourPlansAndAgreementSidemenu, 
                              _yourJobmatchSidemenu, _registerAndUnregisterSidemenu;
    public DitJobnetPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _yourJobnetTopmenu = Arguments.Page.GetByTestId("link-ditjobnet-topmenu");
        _yourCvInformationSidemenu = Arguments.Page.GetByTestId("link-dine-cv-oplysninger-sidemenu");
        _yourPlansAndAgreementSidemenu = Arguments.Page.GetByTestId("link-dine-planer-og-aftaler-sidemenu");
        _yourJobmatchSidemenu = Arguments.Page.GetByTestId("link-dit-jobmatch-sidemenu");
        _registerAndUnregisterSidemenu = Arguments.Page.GetByTestId("link-tilmeld-og-afmeld-sidemenu");
    }
    public Task<DineCvOplysningerPage> OpenDineCvOplysninger()
    {
        return Execute(async arguments =>
        {
            await _yourJobnetTopmenu.ClickAsync();
            await _yourCvInformationSidemenu.ClickAsync();
            return new DineCvOplysningerPage(Arguments);
        });
    }
    public Task<DitJobmatchPage> OpenDitJobmatch()
    {
        return Execute(async arguments =>
        {
            await _yourJobnetTopmenu.ClickAsync();
            await _yourJobmatchSidemenu.ClickAsync();
            return new DitJobmatchPage(Arguments);
        });
    }
}
