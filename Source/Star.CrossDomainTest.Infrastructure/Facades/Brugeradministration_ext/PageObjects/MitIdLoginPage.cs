using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.UiTest;

namespace Star.CrossDomainTest.Infrastructure.Facades.Brugeradministration_ext.PageObjects;

public class MitIdLoginPage : BrugeradministrationPageObjectBase<MitIdLoginPage>
{
    public MitIdLoginPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
    }

    public override async Task Goto()
    {
        await Arguments.Page.GotoAsync(Arguments.BaseUri.ToString());
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 30000 });

        // Wait for the page to load
        var testLoginLink = Arguments.Page.Locator("a[href*='mitidsim']");
        await testLoginLink.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 15000 });
    }

    public async Task ClickTestLogin()
    {
        await Arguments.Page.ClickAsync("a[href*='mitidsim']");
        await Arguments.Page.WaitForURLAsync("**/*login/mitidsim*", new() { Timeout = 30000 });
    }

    public async Task PerformTestLogin(string username, string password)
    {
        // Wait for the form to be visible
        var usernameField = Arguments.Page.Locator("#MitIDSimulator_InputUsername");
        await usernameField.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 15000 });

        // Fill in credentials
        await Arguments.Page.FillAsync("#MitIDSimulator_InputUsername", username);
        await Arguments.Page.FillAsync("#MitIDSimulator_InputPassword", password);

        // Click log on
        await Arguments.Page.ClickAsync("#MitIDSimulator_Submit");

        // Wait for navigation to success page
        await Arguments.Page.WaitForURLAsync("**/*access-requested*", new() { Timeout = 60000 });
    }
}
