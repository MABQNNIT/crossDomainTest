using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class LogUdPage : JobnetPageObjectWithMenuBase<LogUdPage>
{
    private readonly ILocator _logOutButton;
    public LogUdPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _logOutButton = Arguments.Page.GetByTestId("btn-logout");
    }

    public async Task LogUd()
    {
        await _logOutButton.ClickAsync();
    }
}