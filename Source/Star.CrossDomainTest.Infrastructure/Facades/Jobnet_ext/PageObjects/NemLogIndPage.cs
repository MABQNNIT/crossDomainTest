using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class NemLogIndPage : JobnetPageObjectWithMenuBase<LogIndsidePage>
{
    private readonly ILocator _testLogin, _userIdField, _passwordField, _logOnButton;
    public NemLogIndPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _testLogin = Arguments.Page.GetByTestId("btn-test-login");
        _userIdField = Arguments.Page.GetByTestId("input-bruger-id");
        _passwordField = Arguments.Page.GetByTestId("input-adgangskode");
        _logOnButton = Arguments.Page.GetByTestId("btn-log-på");
    }

    public Task<FindJobPage> FindYourNewJobSearch()
    {
        return Execute(async arguments =>
        {
            await _testLogin.ClickAsync();
            await _userIdField.ClickAsync();
            await _passwordField.ClickAsync();
            await _logOnButton.ClickAsync();
            return new FindJobPage(Arguments);
        });
    }
}