using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.TaxonomyAdmin_ext.PageObjects;

public partial class LoginPage : TaxonomyAdminPageObjectBase<LoginPage>
{
    public LoginPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        // Certificate authentication is handled automatically by browser context
        // No need to locate specific buttons since LSS uses automatic cert auth
    }

    public async Task<FrontPage> Login()
    {
        // Certificate authentication happens automatically like in LSS
        // Just wait for the authentication to complete and redirect
        await Arguments.Page.WaitForNavigationAsync();

        // Return to the main page after successful login
        return new FrontPage(Arguments);
    }
}