using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Facades.Lss.PageObjects;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class NemLogIndPage : JobnetPageObjectWithMenuBase<NemLogIndPage>
{
    private readonly ILocator _testLogin, _userIdField, _passwordField, _logOnButton;

    // Constructor to initialize locators and base class
    public NemLogIndPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        var page = uiTestArguments.Page;

        _testLogin = page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Test login" });
        _userIdField = page.Locator("#MitIDSimulator_InputUsername");
        _passwordField = page.Locator("#MitIDSimulator_InputPassword");
        _logOnButton = page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Log on" });
    }

    // Method to click on the "Test login" link
    public async Task OpenTestLogin()
    {
        await _testLogin.ClickAsync();
    }

    // Method to fill in credentials
    public async Task UdfyldloginOplysninger(string username, string password)
    {
        await _userIdField.FillAsync(username);
        await _passwordField.FillAsync(password);
    }

    // Method to click on the log on button
    public async Task SubmitLogInd()
    {
        await _logOnButton.ClickAsync();
    }
}