using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.UiTest;
using Star.CrossDomainTest.Common.Helpers;

namespace Star.CrossDomainTest.Infrastructure.Facades.Brugeradministration_ext.PageObjects;

public class LandssupportLoginPage : BrugeradministrationPageObjectBase<LandssupportLoginPage>
{
    public LandssupportLoginPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
    }

    public override async Task Goto()
    {
        var landssupportUrl = CrossDomainConfigurationExtensions.GetExternalEnvironmentUrl("landssupport");
        await Arguments.Page.GotoAsync(landssupportUrl);
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 30000 });

        // Wait for login options to be visible
        var mitIdButton = Arguments.Page.Locator("input[value='MitID Erhverv']");
        await mitIdButton.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 15000 });
    }

    public async Task ClickMitIdErhverv()
    {
        await Arguments.Page.ClickAsync("input[value='MitID Erhverv']");
        await Arguments.Page.WaitForURLAsync("**/*login/mitid*", new() { Timeout = 30000 });
    }
}
