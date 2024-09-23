using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class ValgAfLogIndPage : JobnetPageObjectWithMenuBase<LogIndsidePage>
{
    private readonly ILocator _nemLogInButton, _certifikatLogIndButton;
    public ValgAfLogIndPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _nemLogInButton = Arguments.Page.GetByTestId("btn-login-nemlogin");
        _certifikatLogIndButton = Arguments.Page.GetByTestId("btn-login-certifikat");

    }

    public Task<FindJobPage> FindYourNewJobSearch()
    {
        return Execute(async arguments =>
        {
            await _nemLogInButton.ClickAsync();
            return new FindJobPage(Arguments);
        });
    }
}