using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Login;

public class ValgAfLogIndPage : PageObjectBase<ValgAfLogIndPage>
{
    private readonly ILocator _nemLogInButton;
    public ValgAfLogIndPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _nemLogInButton = Arguments.Page.GetByTestId("btn-login-nemlogin");
    }

    public async Task LogIndMedNemLogin()
    {
        await _nemLogInButton.ClickAsync();
    }

    public async Task LogIndMedCertifikat()
    {
        await Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Certifikat" }).ClickAsync();
    }

    protected override string ExpectedTitleFragment => throw new NotImplementedException();
}