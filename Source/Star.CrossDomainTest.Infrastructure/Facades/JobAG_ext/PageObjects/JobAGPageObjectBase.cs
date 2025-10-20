using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobAG_ext.PageObjects;

public class JobAGPageObjectBase<T> : PageObjectBase<T> where T : PageObjectBase<T>
{
    protected override string ExpectedTitleFragment => "Forside | Jobnet for Arbejdsgivere";

    public int _loadStateTimeout;

    public JobAGPageObjectBase(UiTestArguments args) : base(args)
    {
        _loadStateTimeout = 40000;
    }

    /// <summary>
    /// Execute as last step of the test
    /// </summary>
    /// <returns></returns>
    public async Task LogOut()
    {
        var logOutButton = Arguments.Page.Locator("section a.nav-link[href*='/auth/duendebff/logout']");
        await logOutButton.ClickAsync();
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = _loadStateTimeout });
    }

    public async Task<bool> WaitForLoggedInState()
    {
        var result = await Task.FromResult(false);

        await Execute(async args =>
        {
            await args.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = _loadStateTimeout });
            var logOutButton = Arguments.Page.Locator("section a.nav-link[href*='/auth/duendebff/logout']");
            await logOutButton.WaitForAsync(new() { Timeout = 15000 });
            result = await logOutButton.IsVisibleAsync();
        });

        return result;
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

    /// <summary>
    /// Trims URL for trailing slashes
    /// </summary>
    /// <param name="path"></param>
    /// <returns>URL without trailing slashes</returns>
    public string TrimUrl(string path)
    {
        var baseUrl = Arguments.BaseUri.ToString();
        var cleanUrl = baseUrl.EndsWith('/') ? baseUrl.TrimEnd('/') : baseUrl; //Make sure we clean URL path for trailing slashes
        return $"{cleanUrl}{path}";
    }
}