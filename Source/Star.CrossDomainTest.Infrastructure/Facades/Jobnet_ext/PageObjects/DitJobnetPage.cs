using Humanizer;
using MassTransit.DependencyInjection;
using MassTransit.Futures.Contracts;
using Microsoft.Playwright;
using NUnit.Framework.Internal;
using System;
using System.Globalization;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class DitJobnetPage : JobnetPageObjectWithMenuBase<DitJobnetPage>
{
    private readonly ILocator _yourJobnetTopmenu, _yourCvInformationSidemenu, _yourPlansAndAgreementSidemenu,
                              _yourJobmatchSidemenu, _registerAndUnregisterSidemenu, _calenderAndMeetingsSidemenu,
                              _yourTasksSidemenu, _enrollmentAndDisenrollmentSideMenu, _meldDigSygRask, _ferieSideMenu
                              , _mobileYourJobnetTopmenu
                              , _mobileYourCvInformationSidemenu
                              , _mobileFillOutCVSidemenu
                              , _mobileYourPlansAndAgreementSidemenu
                              , _mobileYourJobmatchSidemenu
                              , _mobileFerieSideMenu
                              , _mobileRegisterAndUnregisterSidemenu
                              , _mobileCalenderAndMeetingsSidemenu
                              , _mobileYourTasksSidemenu
                              , _mobileMeldDigSygRask
                              , _mobileMessagesAndNotifications
                              , _mobileContactMunicipalityOrAkasse
                              , _mobileMyPlanSidemenu
                              , _mobileDagpengetaellere
                              , _mobileMenuCloseButton
                              , _mobileDropdownMenu;    




    public DitJobnetPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        //Mobile locators
        //Mobile topmenu-punkter
        _mobileYourJobnetTopmenu = Arguments.Page.GetByTestId("link-ditjobnet-topmenu");
        _mobileDropdownMenu = Arguments.Page.Locator("nav.nav.is-visible");
        _mobileYourCvInformationSidemenu = Arguments.Page.GetByTestId("mbl-link-cv-oplysninger-overflowmenu");
        _mobileFillOutCVSidemenu = Arguments.Page.GetByTestId("mbl-link-udfyld-cv-overflowmenu");
        _mobileYourPlansAndAgreementSidemenu = Arguments.Page.GetByTestId("mbl-link-planer-og-aftaler-overflowmenu");
        _mobileMyPlanSidemenu = Arguments.Page.GetByTestId("mbl-link-min-plan-overflowmenu");
        _mobileYourJobmatchSidemenu = Arguments.Page.GetByTestId("mbl-link-jobmatch-overflowmenu");
        _mobileFerieSideMenu = Arguments.Page.GetByTestId("mbl-link-ferie-overflowmenu");
        _mobileRegisterAndUnregisterSidemenu = Arguments.Page.GetByTestId("mbl-link-tilmeld-og-afmeld-overflowmenu");
        _mobileCalenderAndMeetingsSidemenu = Arguments.Page.GetByTestId("mbl-link-kalender-og-moeder-overflowmenu");       
        _mobileMeldDigSygRask = Arguments.Page.GetByTestId("mbl-link-meld-dig-syg/rask-overflowmenu");
        _mobileMessagesAndNotifications = Arguments.Page.GetByTestId("mbl-link-beskeder-og-notifikationer-overflowmenu");
        _mobileContactMunicipalityOrAkasse = Arguments.Page.GetByTestId("mbl-link-kontakt-kommunen-eller-a-kassen-overflowmenu");
        _mobileYourTasksSidemenu = Arguments.Page.GetByTestId("mbl-link-opgaver-overflowmenu");
        _mobileDagpengetaellere = Arguments.Page.GetByTestId("mbl-link-dagpengetaellere-overflowmenu");
        _mobileMenuCloseButton = Arguments.Page.GetByTestId("lukhamburger");

        //log ud

        //Desktop locators
        _yourJobnetTopmenu = Arguments.Page.GetByTestId("link-ditjobnet-topmenu");
        _yourCvInformationSidemenu = Arguments.Page.GetByTestId("link-dine-cv-oplysninger-sidemenu");
        _yourPlansAndAgreementSidemenu = Arguments.Page.GetByTestId("subnav-link-dine-planer-og-aftaler-sidemenu");
        _yourJobmatchSidemenu = Arguments.Page.GetByTestId("link-dit-jobmatch-sidemenu");
        _ferieSideMenu = Arguments.Page.GetByTestId("link-ferie-sidemenu");
        _registerAndUnregisterSidemenu = Arguments.Page.GetByTestId("link-tilmeld-og-afmeld-sidemenu");
        _calenderAndMeetingsSidemenu = Arguments.Page.GetByTestId("link-kalender-og-moeder-sub-sidemenu");
        _yourTasksSidemenu = Arguments.Page.GetByTestId("link-dine-opgaver-sub-sidemenu");
        _meldDigSygRask = Arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Meld dig syg/rask" });
    }
    public Task<DineCvOplysningerPage> OpenDineCvOplysninger(string? browser = null, string? device = null)
    {
        if ((!string.IsNullOrEmpty(device) && !device.Contains("Desktop")))
        {
            return Execute(async arguments =>
            {
                var mobileDropdownMenuCount = await _mobileDropdownMenu.CountAsync();
                if (mobileDropdownMenuCount == 0)
                {
                    await _mobileYourJobnetTopmenu.ClickAsync();
                    await _mobileYourCvInformationSidemenu.ClickAsync();
                    await _mobileFillOutCVSidemenu.ClickAsync();
                    await _mobileMenuCloseButton.ClickAsync();
                    return new DineCvOplysningerPage(Arguments);
                }
                else
                {
                    await _mobileYourCvInformationSidemenu.ClickAsync();
                    await _mobileFillOutCVSidemenu.ClickAsync();
                    await _mobileMenuCloseButton.ClickAsync();
                    return new DineCvOplysningerPage(Arguments);
                }
            });
        }

        else
        {
            return Execute(async arguments =>
            {
                await _yourJobnetTopmenu.ClickAsync();
                await _yourCvInformationSidemenu.ClickAsync();
                return new DineCvOplysningerPage(Arguments);
            }

        );
        }
    }
    public Task<DitJobmatchPage> OpenDitJobmatch(string? browser = null, string? device = null)
    {
        if ((!string.IsNullOrEmpty(device) && !device.Contains("Desktop")))
        {
            return Execute(async arguments =>
            {
                //await _mobileYourJobnetTopmenu.ClickAsync();
                await _mobileYourJobmatchSidemenu.ClickAsync();
                await _mobileMenuCloseButton.ClickAsync();
                return new DitJobmatchPage(Arguments);
            });
        }
        else
        {
            return Execute(async arguments =>
    {
        await _yourJobnetTopmenu.ClickAsync();
        await _yourJobmatchSidemenu.ClickAsync();
        return new DitJobmatchPage(Arguments);
    });

        }
    }
    public Task<KalenderOgMoederPage> OpenKalenderOgMoeder(string? device = null)
    {
        if ((!string.IsNullOrEmpty(device) && !device.Contains("Desktop")))
        {
            return Execute(async arguments =>
            {
                //await _mobileYourJobnetTopmenu.ClickAsync();
                await _mobileYourPlansAndAgreementSidemenu.ClickAsync();
                await _mobileCalenderAndMeetingsSidemenu.ClickAsync();
                await _mobileMenuCloseButton.ClickAsync();
                return new KalenderOgMoederPage(Arguments);
            });
        }

        else
        {
            return Execute(async arguments =>
            {
                await _yourJobnetTopmenu.ClickAsync();
                await _yourPlansAndAgreementSidemenu.ClickAsync();
                await _calenderAndMeetingsSidemenu.ClickAsync();
                return new KalenderOgMoederPage(Arguments);
            });
        }
       
    }

    public Task<DineOpgaverPage> OpenDineOpgaver(string? device = null)
    {
        if ((!string.IsNullOrEmpty(device) && !device.Contains("Desktop")))
        {
            return Execute(async arguments =>
            {
                await _mobileYourJobnetTopmenu.ClickAsync();
                await _mobileYourPlansAndAgreementSidemenu.ClickAsync(); 
                await _mobileYourTasksSidemenu.ClickAsync();
                await _mobileMenuCloseButton.ClickAsync();

                return new DineOpgaverPage(Arguments);
            });
        }

        else
        {
            return Execute(async arguments =>
            {
                await _yourJobnetTopmenu.ClickAsync();
                //await _yourPlansAndAgreementSidemenu.ClickAsync(); --> ikke nødvendig lige nu.
                //await _yourTasksSidemenu.ClickAsync(); --> ikke nødvendig lige nu.

                return new DineOpgaverPage(Arguments);
            });
        }
       
    }

    public Task<TilmeldOgAfmeldPage> OpenTilmeldogAfmeld(string? device = null)
    {
        if ((!string.IsNullOrEmpty(device) && !device.Contains("Desktop")))
        {
            return Execute(async arguments =>
            {
                await _mobileYourJobnetTopmenu.ClickAsync();
                await _mobileRegisterAndUnregisterSidemenu.ClickAsync();
                await _mobileMenuCloseButton.ClickAsync();
                return new TilmeldOgAfmeldPage(Arguments);
            });
        }

        else
        {
            return Execute(async arguments =>
            {
                await _yourJobnetTopmenu.ClickAsync();
                await _registerAndUnregisterSidemenu.ClickAsync();
                return new TilmeldOgAfmeldPage(Arguments);
            });
        }
        
    }

    public Task<MeldDigSygRaskPage> OpenMeldDigSygRask(string? device = null)
    {
        if ((!string.IsNullOrEmpty(device) && !device.Contains("Desktop")))
        {
            return Execute(async arguments =>
            {
                await _mobileMeldDigSygRask.WaitForAsync();
                await _mobileMeldDigSygRask.ClickAsync();
                await _mobileMenuCloseButton.ClickAsync();
                return new MeldDigSygRaskPage(Arguments);
            });
        }

        else
        {
            return Execute(async arguments =>
            {
                await _meldDigSygRask.WaitForAsync();
                await _meldDigSygRask.ClickAsync();
                return new MeldDigSygRaskPage(Arguments);
            });
        }
       
    }

    public Task<FeriePage> OpenFerie(string? device = null)
    {
        if ((!string.IsNullOrEmpty(device) && !device.Contains("Desktop")))
        {
            return Execute(async arguments =>
            {
                await _mobileYourJobnetTopmenu.ClickAsync();
                await _mobileFerieSideMenu.ClickAsync();
                 await _mobileMenuCloseButton.ClickAsync(); 
                return new FeriePage(Arguments);
            });
        }

        else
        {
            return Execute(async arguments =>
            {
                await _yourJobnetTopmenu.ClickAsync();
                await _ferieSideMenu.ClickAsync();
                return new FeriePage(Arguments);
            });

        }
      
    }
}
