using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.UiTest;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet.PageObjects;

public class HomePage : JobnetPageObjectWithMenuBase<HomePage>
{
    private readonly ILocator _helloAndersButton, _okButton;
    public HomePage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _helloAndersButton = uiTestArguments.Page.GetByRole(AriaRole.Button, new() { Name = "Hello Anders, klik her" });
        _okButton = uiTestArguments.Page.GetByRole(AriaRole.Button, new() { Name = "Ok" });
        uiTestArguments.Page.Dialog += page_Dialog_EventHandler;
    }

    public async Task ClickHello()
    {
        await _helloAndersButton.ClickAsync().WaitAsync(TimeSpan.FromSeconds(2));
        await _okButton.ClickAsync();
    }

    private void page_Dialog_EventHandler(object? sender, IDialog dialog)
    {
        dialog.DismissAsync();
        Arguments.Page.Dialog -= page_Dialog_EventHandler;
    }
}