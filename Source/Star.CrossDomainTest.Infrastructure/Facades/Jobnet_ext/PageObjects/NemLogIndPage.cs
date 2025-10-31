using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class NemLogIndPage : JobnetPageObjectWithMenuBase<NemLogIndPage>
{

    // Constructor to initialize locators and base class
    public NemLogIndPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
    }

    // Method to click on the "Test login" link
    public async Task OpenTestLogin(string? device = null)
    {
        if ((!string.IsNullOrEmpty(device) && !device.Contains("Desktop")))
        {
            await Arguments.Page.Locator("#menuButton").ClickAsync();
            var mobileTestLogin = Arguments.Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Test login" });
            await mobileTestLogin.WaitForAsync(new() { Timeout = 10000 });
            await mobileTestLogin.ClickAsync();
            return;
        }
        else
        {
            var testLogin = Arguments.Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Test login" });
            await testLogin.WaitForAsync(new() { Timeout = 10000 });
            await testLogin.ClickAsync();
        }
            
    }

    // Method to fill in credentials
    public async Task UdfyldloginOplysninger(TestUser user)
    {
        var userIdField = Arguments.Page.Locator("#MitIDSimulator_InputUsername");
        await userIdField.WaitForAsync(new() { Timeout = 10000 });

        var passwordField = Arguments.Page.Locator("#MitIDSimulator_InputPassword");
        await passwordField.WaitForAsync(new() { Timeout = 10000 });

        await userIdField.FillAsync(user.Username);
        await passwordField.FillAsync(user.Password);
    }

    // Method to click on the log on button
    public async Task SubmitLogInd()
    {
        var logOnButton = Arguments.Page.Locator("input#MitIDSimulator_Submit");
        await logOnButton.WaitForAsync(new() { Timeout = 10000 });
        await logOnButton.ClickAsync();
    }
}