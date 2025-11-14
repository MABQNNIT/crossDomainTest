using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Ui;

namespace Star.CrossDomainTest.Infrastructure.Facades.Vitas_ext.PageObjects;

public class MitIdLoginPage : VitasPageObjectBase<MitIdLoginPage>
{
    private readonly ILocator _testLoginLink;

    public MitIdLoginPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _testLoginLink = Arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Test login" });
    }

    public Task<MitIdTestLoginPage> ClickTestLogin()
    {
        return Execute(async arguments =>
        {
            await _testLoginLink.WaitForAsync(new() { Timeout = 10000 });
            await _testLoginLink.ClickAsync();
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 15000 });
            return new MitIdTestLoginPage(arguments);
        });
    }
}

