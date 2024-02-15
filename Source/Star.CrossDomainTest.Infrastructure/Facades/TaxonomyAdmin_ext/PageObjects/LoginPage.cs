using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

namespace Star.CrossDomainTest.Infrastructure.Facades.TaxonomyAdmin_ext.PageObjects;

public partial class LoginPage : TaxonomyAdminPageObjectBase<LoginPage>
{
    private readonly ILocator _nemLoginButton;
    private readonly ILocator _certLoginButton;

    public LoginPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _nemLoginButton = Arguments.Page.GetByTestId("login-button-nemlogin");
        _certLoginButton = Arguments.Page.GetByTestId("login-button-cert");
    }

    public async Task VerifyButtonsExist()
    {
        await Assertions.Expect(_nemLoginButton).ToBeVisibleAsync();
        await Assertions.Expect(_certLoginButton).ToBeVisibleAsync();
    }

    public async Task<HomePage> Login()
    {
        await _certLoginButton.ClickAsync();
        await Arguments.Page.WaitForNavigationAsync(); // wait for navigation to the home page

        return new HomePage(Arguments);
    }


}
