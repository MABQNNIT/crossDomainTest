using Microsoft.Playwright;
namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class JobnetMenu : JobnetPageObjectBase<JobnetMenu>
{
    private readonly ILocator _yourJobnetTopmenu, _joblogTopmenu, _savedJobTopmenu, _findJobTopmenu, _logOutButton, _confirmLogout,
                              _MobileTopmenuBurger, _MobileYourJobnetTopmenu, _MobileJoblogTopmenu, _MobileSavedJobTopmenu, _MobileFindJobTopmenu;

    private readonly Task _waitForMenu, _waitForUrl, _waitForMobileMenu;
    public JobnetMenu(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        //Desktop topmenu-punkter
        _yourJobnetTopmenu = Arguments.Page.GetByTestId("link-ditjobnet-topmenu");
        _joblogTopmenu = Arguments.Page.GetByTestId("link-joblog-topmenu");
        _savedJobTopmenu = Arguments.Page.GetByTestId("link-gemt-topmenu");
        _findJobTopmenu = Arguments.Page.GetByTestId("link-findjob-topmenu");

        //Mobile topmenu-punkter
        _MobileTopmenuBurger = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Fold menu ud" });
        _MobileYourJobnetTopmenu = Arguments.Page.GetByTestId("mbl-link-mit-jobnet-topmenu");
        _MobileJoblogTopmenu = Arguments.Page.GetByTestId("mbl-link-joblog-topmenu");
        _MobileSavedJobTopmenu = Arguments.Page.GetByTestId("mbl-link-gemte-job-topmenu");
        _MobileFindJobTopmenu = Arguments.Page.GetByTestId("mbl-link-find-job-topmenu");

        //log ud
        _logOutButton = Arguments.Page.GetByTestId("btn-logud");
        _confirmLogout = Arguments.Page.GetByTestId("btn-bekraeft-logud");

        // Wait for the menu to be ready        
        _waitForMobileMenu = _MobileTopmenuBurger.WaitForAsync(new() { State = WaitForSelectorState.Visible });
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

    public Task<DitJobnetPage> OpenDitJobnet(string? device = null)
    {
        if ((!string.IsNullOrEmpty(device) && !device.Contains("Desktop")))
        {
            return Execute(async arguments =>
            {
                await _waitForMobileMenu; // Ensure the menu is loaded before clicking
                await _MobileTopmenuBurger.ClickAsync();
                await _MobileFindJobTopmenu.ClickAsync();
                await _MobileYourJobnetTopmenu.ClickAsync();
                return new DitJobnetPage(Arguments);
            });
        }

        else
        {
            return Execute(async arguments =>
            {
                await _waitForMenu; // Ensure the menu is loaded before clicking
                await _findJobTopmenu.ClickAsync();
                await _yourJobnetTopmenu.ClickAsync();
                return new DitJobnetPage(Arguments);
            });
        }
    }

    public Task<JoblogPage> OpenJoblog(string? device = null)
    {
        if ((!string.IsNullOrEmpty(device) && !device.Contains("Desktop")))
        {
            return Execute(async arguments =>
            {
                await _waitForMobileMenu; // Ensure the menu is loaded before clicking
                await _MobileTopmenuBurger.ClickAsync();
                await _MobileJoblogTopmenu.ClickAsync();
                await _MobileYourJobnetTopmenu.ClickAsync();
                return new JoblogPage(Arguments);
            });
        }

        else
        {
            return Execute(async arguments =>
            {
                await _waitForMenu; // Ensure the menu is loaded before clicking
                await _findJobTopmenu.ClickAsync();
                await _joblogTopmenu.ClickAsync();
                return new JoblogPage(Arguments);
            });
        }        
    }

    public Task<GemteJobsPage> OpenGemteJob(string? device = null)
    {
        if ((!string.IsNullOrEmpty(device) && !device.Contains("Desktop")))
        {
            return Execute(async arguments =>
            {
                await _waitForMobileMenu; // Ensure the menu is loaded before clicking
                await _MobileTopmenuBurger.ClickAsync();
                await _MobileJoblogTopmenu.ClickAsync();
                await _MobileSavedJobTopmenu.ClickAsync();
                return new GemteJobsPage(Arguments);
            });
        }

        else
        {
            return Execute(async arguments =>
            {
                await _waitForMenu; // Ensure the menu is loaded before clicking
                await _findJobTopmenu.ClickAsync();
                await _savedJobTopmenu.ClickAsync();
                return new GemteJobsPage(Arguments);
            });
        }       
    }

    public Task<DitJobnetPage> OpenFindJob(string? device = null)
    {
        if ((!string.IsNullOrEmpty(device) && !device.Contains("Desktop")))
        {
            return Execute(async arguments =>
            {
                await _waitForMobileMenu; // Ensure the menu is loaded before clicking
                await _MobileTopmenuBurger.ClickAsync();                
                await _MobileFindJobTopmenu.ClickAsync();
                return new DitJobnetPage(Arguments);
            });
        }

        else
        {
            return Execute(async arguments =>
            {
                await _waitForMenu; // Ensure the menu is loaded before clicking
                await _findJobTopmenu.ClickAsync();
                return new DitJobnetPage(Arguments);
            });
        }        
    }
}