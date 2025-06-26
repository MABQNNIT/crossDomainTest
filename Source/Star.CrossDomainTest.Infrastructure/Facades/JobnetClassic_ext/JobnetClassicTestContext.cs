using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Facades.JobnetClassic_ext.PageObjects;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobnetClassic_ext;

public class JobnetClassicTestContext
{
    private readonly UiTestArguments _arguments;

    public JobnetClassicTestContext(UiTestArguments arguments)
    {
        _arguments = arguments;
    }

    public async Task<FrontPage> NavigateToFrontPage()
    {
        await _arguments.Page.GotoAsync(_arguments.BaseUri.ToString());
        await Task.Delay(5000);

        return new FrontPage(_arguments);
    }

    public async Task<LoginPage> NavigateToLoginPage()
    {
        await _arguments.Page.GotoAsync(_arguments.BaseUri.ToString());
        await Task.Delay(5000);

        // Click the "Har du ikke MitID? Gå til log" link to go to username/password login
        await _arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Har du ikke MitID? Gå til log" }).ClickAsync();
        await Task.Delay(5000);

        return new LoginPage(_arguments);
    }
}