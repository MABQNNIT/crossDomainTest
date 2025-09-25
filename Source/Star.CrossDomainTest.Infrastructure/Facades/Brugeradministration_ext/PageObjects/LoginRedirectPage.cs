using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.UiTest;

namespace Star.CrossDomainTest.Infrastructure.Facades.Brugeradministration_ext.PageObjects;

public class LoginRedirectPage : BrugeradministrationPageObjectBase<LoginRedirectPage>
{
    public LoginRedirectPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
    }

    public override async Task Goto()
    {
        // This page is reached through navigation from FrontPage
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    /// <summary>
    /// Clicks the "Test IDP" button to proceed with test authentication
    /// </summary>
    public async Task<TestIdpPage> ClickTestIdpButton()
    {
        await Task.Delay(5000); // Wait for page to fully load
        
        // On the login page, click the "Test IDP" button
        await Arguments.Page.ClickAsync("button[data-testid='login-button-idp']");
        Console.WriteLine("Clicked Test IDP button");

        // Wait for the test IDP page to load
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        return new TestIdpPage(Arguments);
    }
}
