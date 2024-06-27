using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Facades.Lss.PageObjects;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class DitJobnetPage : JobnetPageObjectWithMenuBase<DitJobnetPage>
{
    private readonly ILocator _dineCvOplysninger;
    public DitJobnetPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _dineCvOplysninger = Arguments.Page.GetByTestId("link-dinecvoplysninger");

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
