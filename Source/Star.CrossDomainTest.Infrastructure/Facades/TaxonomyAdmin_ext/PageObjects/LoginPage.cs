using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

namespace Star.CrossDomainTest.Infrastructure.Facades.TaxonomyAdmin_ext.PageObjects;

public partial class LoginPage : TaxonomyAdminPageObjectBase<LoginPage>
{
    private readonly ILocator _testIdpButton;

    public LoginPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _testIdpButton = Arguments.Page.Locator("button").GetByText("Test IDP");
    }

    public async Task VerifyButtonsExist()
    {
        await Assertions.Expect(_testIdpButton).ToBeVisibleAsync();
    }

    public async Task<LogIndsidePage> Login()
    {
        await _testIdpButton.ClickAsync();
        await Arguments.Page.WaitForNavigationAsync(); // wait for navigation to the home page

        return new LogIndsidePage(Arguments);
    }


}
