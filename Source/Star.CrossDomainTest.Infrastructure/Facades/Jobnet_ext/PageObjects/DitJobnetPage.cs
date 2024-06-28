using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class DitJobnetPage : JobnetPageObjectWithMenuBase<DitJobnetPage>
{
    private readonly ILocator _dineCvOplysninger;
    public DitJobnetPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        //_dineCvOplysninger = Arguments.Page.GetByTestId("link-dinecvoplysninger");
        _dineCvOplysninger = Arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Dine CV-oplysninger" });
    }
    public Task<DineCvOplysningerPage> OpenDineCvOplysninger()
    {
        return Execute(async arguments =>
        {
            await _dineCvOplysninger.ClickAsync();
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
//_yourJobnet = Arguments.Page.GetByTestId("link-dit-jobnet");