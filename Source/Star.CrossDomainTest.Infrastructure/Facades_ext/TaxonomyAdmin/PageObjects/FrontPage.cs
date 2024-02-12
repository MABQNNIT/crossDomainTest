using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Facades.TaxonomyAdmin.PageObjects;

namespace Star.CrossDomainTest.Infrastructure.Facades_ext.TaxonomyAdmin.PageObjects;

public partial class FrontPage : TaxonomyAdminPageObjectBase<FrontPage>
{
    private readonly ILocator _loginButton;

    public FrontPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _loginButton = Arguments.Page.GetByText("Log ind");
    }

    public async Task<LoginPage> GotoLogin()
    {
        await _loginButton.ClickAsync();

        //await Arguments.Page.WaitForURLAsync(new Regex(@"login.star")); 

        await Arguments.Page.WaitForURLAsync(StarLoginRegex());



        return new LoginPage(Arguments);
    }

    [GeneratedRegex("https://star.localhost:\\d+/login")]
    private static partial Regex StarLoginRegex();
}

