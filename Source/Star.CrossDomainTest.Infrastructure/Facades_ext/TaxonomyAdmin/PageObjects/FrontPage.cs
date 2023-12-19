using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Facades.Lss.PageObjects;

namespace Star.CrossDomainTest.Infrastructure.Facades.TaxonomyAdmin.PageObjects;

public class FrontPage : TaxonomyAdminPageObjectBase<FrontPage>
{
    //private readonly ILocator _searchCprInput;
    private readonly ILocator _loginButton;

    public FrontPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _loginButton = Arguments.Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions{Name = "Log ind" });
    }

    public async Task<LoginPage> GotoLogin(string? cpr = null)
    {
        var buttons = Arguments.Page.GetByRole(AriaRole.Navigation);
        await _loginButton.ClickAsync();
        return new LoginPage(Arguments);
    }
}