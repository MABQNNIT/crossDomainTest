using MassTransit.Contracts.Conductor;
using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class DitJobnetPage : JobnetPageObjectWithMenuBase<DitJobnetPage>
{
    private readonly ILocator _yourJobnetTopmenu, _yourCvInformation, _yourPlansAndAgreement, _yourJobmatch, _registerAndUnregister;
    public DitJobnetPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _yourJobnetTopmenu = Arguments.Page.GetByTestId("link-ditjobnet-topmenu");
        _yourCvInformation = Arguments.Page.GetByTestId("link-dine-cv-oplysninger-sidemenu");
        _yourPlansAndAgreement = Arguments.Page.GetByTestId("link-dine-planer-og-aftaler-sidemenu");
        _yourJobmatch = Arguments.Page.GetByTestId("link-dit-jobmatch-sidemenu");
        _registerAndUnregister = Arguments.Page.GetByTestId("link-tilmeld-og-afmeld-sidemenu");
    }
    public Task<DineCvOplysningerPage> OpenDineCvOplysninger()
    {
        return Execute(async arguments =>
        {
            await _yourJobnetTopmenu.ClickAsync();
            await _yourCvInformation.ClickAsync();
            return new DineCvOplysningerPage(Arguments);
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
