using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobAG_ext.PageObjects;

public class JobAGPageObjectBase<T> : PageObjectBase<T> where T : PageObjectBase<T>
{
    protected override string ExpectedTitleFragment => "Forside | Jobnet for Arbejdsgivere";

    public readonly ILocator _logOutButton;

    public readonly int _loadStateTimeout;

    public JobAGPageObjectBase(UiTestArguments args) : base(args)
    {
        _logOutButton = Arguments.Page.Locator("section a.nav-link[href]");
        _loadStateTimeout = 40000;
    }

    /// <summary>
    /// Execute as last step of the test
    /// </summary>
    /// <returns></returns>
    public async Task LogOut()
    {
        await _logOutButton.ClickAsync();
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = _loadStateTimeout });
    }

    /// <summary>
    /// Gets the result from submitted forms
    /// </summary>
    /// <param name="args"></param>
    /// <returns>true/false</returns>
    public async Task<bool> GetFormResult(UiTestArguments args)
    {
        return await args.Page.Locator("div.alert.alert-success").IsVisibleAsync();
    }
}