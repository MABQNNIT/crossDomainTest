using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class ValgAfLogIndPage : JobnetPageObjectWithMenuBase<ValgAfLogIndPage>
{
    private readonly ILocator _nemLogInButton, _certifikatLogIndButton;
    public ValgAfLogIndPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _nemLogInButton = Arguments.Page.GetByTestId("btn-login-nemlogin");
        _certifikatLogIndButton = Arguments.Page.GetByTestId("btn-login-certifikat");

    }

    public async Task LogIndMedNemLogin()
    {
        await _nemLogInButton.ClickAsync();
    }
}