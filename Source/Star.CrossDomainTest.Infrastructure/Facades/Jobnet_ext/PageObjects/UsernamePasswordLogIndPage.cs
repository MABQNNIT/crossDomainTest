using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class UsernamePassowordIndPage : JobnetPageObjectWithMenuBase<UsernamePassowordIndPage>
{
    private readonly ILocator _testLogin, _userIdField, _passwordField, _logOnButton;

    // Constructor to initialize locators and base class
    public UsernamePassowordIndPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        var page = uiTestArguments.Page;
        
        _userIdField = page.Locator("#MitIDSimulator_InputUsername");
        _passwordField = page.Locator("#MitIDSimulator_InputPassword");

        _logOnButton = page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Log on" });
    }
    

    // Method to fill in credentials
    public async Task UdfyldloginOplysninger(TestUser user)
    {
        await _userIdField.FillAsync(user.Username);
        await _passwordField.FillAsync(user.Password);
    }

    // Method to click on the log on button
    public async Task SubmitLogInd()
    {
        await _logOnButton.ClickAsync();
    }
}