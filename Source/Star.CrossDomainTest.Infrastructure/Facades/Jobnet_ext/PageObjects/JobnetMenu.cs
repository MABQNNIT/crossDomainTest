using Microsoft.Playwright;
namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class JobnetMenu : JobnetPageObjectBase<JobnetMenu>
{
    private readonly ILocator _yourJobnetTopmenu, _joblogTopmenu, _savedJobTopmenu, _findJobTopmenu, _logOutButton, _confirmLogout, _profileTopMenu,
                              _MobileTopmenuBurger, _MobileYourJobnetTopmenu, _MobileJoblogTopmenu, _MobileSavedJobTopmenu, _MobileFindJobTopmenu,
                              _mobileprofileTopMenu, _mobileMenuCloseButton, _toastCloseButton;

    private readonly Task _waitForMenu, _waitForUrl, _waitForMobileMenu, _waitDOMContentLoaded, _waitForBffResponse, _waitForSavedUrl;
    public JobnetMenu(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        //Desktop topmenu-punkter
        _yourJobnetTopmenu = Arguments.Page.GetByTestId("link-ditjobnet-topmenu");
        _joblogTopmenu = Arguments.Page.GetByTestId("link-joblog-topmenu");
        _savedJobTopmenu = Arguments.Page.GetByTestId("link-gemt-topmenu");
        _findJobTopmenu = Arguments.Page.GetByTestId("link-findjob-topmenu");
        _profileTopMenu = Arguments.Page.Locator("a[href='/profil']");

        //Mobile topmenu-punkter
        _MobileTopmenuBurger = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Fold menu ud" });
        _MobileYourJobnetTopmenu = Arguments.Page.GetByTestId("mbl-link-mit-jobnet-topmenu");
        _MobileJoblogTopmenu = Arguments.Page.GetByTestId("mbl-link-joblog-topmenu");
        _MobileSavedJobTopmenu = Arguments.Page.GetByTestId("mbl-link-gemte-job-topmenu");
        _MobileFindJobTopmenu = Arguments.Page.GetByTestId("mbl-link-find-job-topmenu");
        _mobileprofileTopMenu = Arguments.Page.GetByTestId("mbl-link-kontaktinformation-topmenu");
        _mobileMenuCloseButton = Arguments.Page.GetByTestId("lukhamburger");

        //Toast luk
        _toastCloseButton = Arguments.Page.Locator("button[class='toast-close']");

        //log ud
        _logOutButton = Arguments.Page.GetByTestId("btn-logud");
        _confirmLogout = Arguments.Page.GetByTestId("btn-bekraeft-logud");

        // Wait for the menu to be ready        
        _waitForMobileMenu = _MobileTopmenuBurger.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        _waitForMenu = Arguments.Page.WaitForSelectorAsync("[data-testid='link-ditjobnet-topmenu']", new() { State = WaitForSelectorState.Visible });
        _waitForUrl = Arguments.Page.WaitForURLAsync(Arguments.BaseUri + "/find-job/automatch");
        _waitForSavedUrl = Arguments.Page.WaitForURLAsync(url => url.Contains("/gemt"));
        _waitDOMContentLoaded = Arguments.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        _waitForBffResponse = Arguments.Page.WaitForResponseAsync(response => response.Url.Contains("/bff/") && response.Status == 200);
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

    public Task<ProfilKontaktoplysningerPage> OpenProfilPage(string? browser = null, string? device = null)
    {
        if ((!string.IsNullOrEmpty(device) && !device.Contains("Desktop")))
        {
            return Execute(async arguments =>
            {
                await _waitDOMContentLoaded;
                await _waitForMobileMenu; // Ensure the menu is loaded before clicking
                await _MobileTopmenuBurger.ClickAsync();                
                await _mobileprofileTopMenu.ClickAsync();
                await _mobileMenuCloseButton.ClickAsync();
                return new ProfilKontaktoplysningerPage(Arguments);
            });
        }

        else
        {
            return Execute(async arguments =>
            {
                await _waitDOMContentLoaded;
                await _waitForMenu; // Ensure the menu is loaded before clicking                
                await _profileTopMenu.ClickAsync();
                return new ProfilKontaktoplysningerPage(Arguments);
            });
        }
    }

    public Task<DitJobnetPage> OpenDitJobnet(string? browser = null, string? device = null)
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
                await _waitForSavedUrl;
                await _mobileMenuCloseButton.ClickAsync();              

                return new GemteJobsPage(Arguments);
            });
        }

        else
        {
            return Execute(async arguments =>
            {
                await _waitForMenu; // Ensure the menu is loaded before clicking
                //await _findJobTopmenu.ClickAsync();
                await _savedJobTopmenu.ClickAsync();
                await _waitForSavedUrl;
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