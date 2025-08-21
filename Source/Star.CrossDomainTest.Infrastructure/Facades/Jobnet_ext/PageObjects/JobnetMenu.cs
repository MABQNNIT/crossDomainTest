using Microsoft.Playwright;
namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class JobnetMenu : JobnetPageObjectBase<JobnetMenu>
{
    private readonly ILocator _yourJobnetTopmenu, _joblogTopmenu, _savedJobTopmenu, _findJobTopmenu, _logOutButton, _confirmLogout;

    private readonly Task _waitForMenu, _waitForUrl;
    public JobnetMenu(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        //topmenu-punkter
        _yourJobnetTopmenu = Arguments.Page.GetByTestId("link-ditjobnet-topmenu");
        _joblogTopmenu = Arguments.Page.GetByTestId("link-joblog-topmenu");
        _savedJobTopmenu = Arguments.Page.GetByTestId("link-gemt-topmenu");
        _findJobTopmenu = Arguments.Page.GetByTestId("link-findjob-topmenu");
        

        //log ud
        _logOutButton = Arguments.Page.GetByTestId("btn-logud");
        _confirmLogout = Arguments.Page.GetByTestId("btn-bekraeft-logud");

        // Wait for the menu to be ready
        _waitForMenu = Arguments.Page.WaitForSelectorAsync("[data-testid='link-ditjobnet-topmenu']", new() { State = WaitForSelectorState.Visible });
        _waitForUrl = Arguments.Page.WaitForURLAsync(Arguments.BaseUri + "/find-job/automatch");
    }

    public Task<LogIndsidePage> LogUd()
    {
        return Execute(async arguments =>
        {
            await _logOutButton.ClickAsync();
            await _confirmLogout.ClickAsync();
            return new LogIndsidePage(Arguments);
        });
    }

    public Task<DitJobnetPage> OpenDitJobnet()
    {
        return Execute(async arguments =>
        {
            
            await _waitForMenu; // Ensure the menu is loaded before clicking
            await _findJobTopmenu.ClickAsync();
            await _yourJobnetTopmenu.ClickAsync();
            return new DitJobnetPage(Arguments);
        });
    }

    public Task<JoblogPage> OpenJoblog()
    {
        return Execute(async arguments =>
        {
            
            await _waitForMenu; // Ensure the menu is loaded before clicking
            await _findJobTopmenu.ClickAsync();
            await _joblogTopmenu.ClickAsync();
            return new JoblogPage(Arguments);
        });
    }

    public Task<GemteJobsPage> OpenGemteJob()
    {
        return Execute(async arguments =>
        {
            
            await _waitForMenu; // Ensure the menu is loaded before clicking
            await _findJobTopmenu.ClickAsync();
            await _savedJobTopmenu.ClickAsync();
            return new GemteJobsPage(Arguments);
        });
    }

    public Task<DitJobnetPage> OpenFindJob()
    {
        return Execute(async arguments =>
        {
            
            await _waitForMenu; // Ensure the menu is loaded before clicking
            await _findJobTopmenu.ClickAsync();
            return new DitJobnetPage(Arguments);
        });
    }
}