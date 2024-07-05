using MassTransit.Contracts.Conductor;
using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class DitJobnetPage : JobnetPageObjectWithMenuBase<DitJobnetPage>
{
    private readonly ILocator _yourJobnetTopmenu, _yourCvInformation;
    public DitJobnetPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _yourJobnetTopmenu = Arguments.Page.GetByTestId("link-ditjobnet-topmenu");
        _yourCvInformation = Arguments.Page.GetByTestId("link-dine-cv-oplysninger-sidemenu");
    }
    public Task<DineCvOplysningerPage> OpenDineCvOplysninger()
    {
        return Execute(async arguments =>
        {
            await _yourJobnetTopmenu.ClearAsync();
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
