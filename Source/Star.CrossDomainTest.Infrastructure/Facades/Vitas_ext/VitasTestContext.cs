using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Facades.Vitas_ext.PageObjects;

namespace Star.CrossDomainTest.Infrastructure.Facades.Vitas_ext;

public class VitasTestContext
{
    private readonly UiTestArguments _arguments;

    public VitasTestContext(UiTestArguments arguments)
    {
        _arguments = arguments;
    }

    public Task<LoginPage> GotoLoginPage()
    {
        return LoginPage.NavigateTo(_arguments);
    }
}