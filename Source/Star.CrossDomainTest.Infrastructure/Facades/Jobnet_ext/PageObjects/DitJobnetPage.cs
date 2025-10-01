using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class DitJobnetPage : JobnetPageObjectWithMenuBase<DitJobnetPage>
{
    private readonly ILocator _yourJobnetTopmenu, _yourCvInformationSidemenu, _yourPlansAndAgreementSidemenu, 
                              _yourJobmatchSidemenu, _registerAndUnregisterSidemenu, _calenderAndMeetingsSidemenu, 
                              _yourTasksSidemenu, _enrollmentAndDisenrollmentSideMenu, _meldDigSygRask, _ferieSideMenu;
    public DitJobnetPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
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
    public Task<DineCvOplysningerPage> OpenDineCvOplysninger()
    {
        return Execute(async arguments =>
        {
            await _yourJobnetTopmenu.ClickAsync();
            await _yourCvInformationSidemenu.ClickAsync();
            return new DineCvOplysningerPage(Arguments);
        });
    }
    public Task<DitJobmatchPage> OpenDitJobmatch()
    {
        return Execute(async arguments =>
        {
            await _yourJobnetTopmenu.ClickAsync();
            await _yourJobmatchSidemenu.ClickAsync();
            return new DitJobmatchPage(Arguments);
        });
    }
    public Task<KalenderOgMoederPage> OpenKalenderOgMoeder()
    {
        return Execute(async arguments =>
        {
            await _yourJobnetTopmenu.ClickAsync();
            await _yourPlansAndAgreementSidemenu.ClickAsync();
            await _calenderAndMeetingsSidemenu.ClickAsync();
            return new KalenderOgMoederPage(Arguments);
        });
    }

    public Task<DineOpgaverPage> OpenDineOpgaver()
    {
        return Execute(async arguments =>
        {
            await _yourJobnetTopmenu.ClickAsync();
            //await _yourPlansAndAgreementSidemenu.ClickAsync(); --> ikke nødvendig lige nu.
            //await _yourTasksSidemenu.ClickAsync(); --> ikke nødvendig lige nu.

            return new DineOpgaverPage(Arguments);
        });
    }

    public Task<TilmeldOgAfmeldPage> OpenTilmeldogAfmeld()
    {
        return Execute(async arguments =>
        {
            await _yourJobnetTopmenu.ClickAsync();
            await _registerAndUnregisterSidemenu.ClickAsync();            
            return new TilmeldOgAfmeldPage(Arguments);
        });
    }

    public Task<MeldDigSygRaskPage> OpenMeldDigSygRask()
    {
        return Execute(async arguments =>
        {
            await _meldDigSygRask.WaitForAsync();
            await _meldDigSygRask.ClickAsync();
            return new MeldDigSygRaskPage(Arguments);
        });
    }

    public Task<FeriePage> OpenFerie()
    {
        return Execute(async arguments =>
        {
            await _yourJobnetTopmenu.ClickAsync();
            await _ferieSideMenu.ClickAsync();
            return new FeriePage(Arguments);
        });
    }
}
