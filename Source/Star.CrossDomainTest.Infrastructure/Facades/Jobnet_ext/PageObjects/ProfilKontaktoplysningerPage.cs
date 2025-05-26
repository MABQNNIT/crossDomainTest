using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class ProfilKontaktoplysningerPage : JobnetPageObjectWithMenuBase<ProfilKontaktoplysningerPage>
{
    private readonly ILocator _yourJobnetTopmenu, _yourCvInformationSidemenu, _yourPlansAndAgreementSidemenu, 
                              _yourJobmatchSidemenu, _registerAndUnregisterSidemenu, _calenderAndMeetingsSidemenu, 
                              _yourTasksSidemenu, _enrollmentAndDisenrollmentSideMenu;
    public ProfilKontaktoplysningerPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _profileContactInformationTopmenu = Arguments.Page.GetByTestId("link-ditjobnet-topmenu");
        _yourCvInformationSidemenu = Arguments.Page.GetByTestId("link-dine-cv-oplysninger-sidemenu");
        _yourPlansAndAgreementSidemenu = Arguments.Page.GetByTestId("link-dine-planer-og-aftaler-sidemenu");
        _yourJobmatchSidemenu = Arguments.Page.GetByTestId("link-dit-jobmatch-sidemenu");
        _registerAndUnregisterSidemenu = Arguments.Page.GetByTestId("link-tilmeld-og-afmeld-sidemenu");
        _calenderAndMeetingsSidemenu = Arguments.Page.GetByTestId("link-kalender-og-moeder-sub-sidemenu");
        _yourTasksSidemenu = Arguments.Page.GetByTestId("link-dine-opgaver-sub-sidemenu");
        
    }
    public Task<ProfilKontaktoplysningerPage> OpenKontaktoplysninger()
    {
        return Execute(async arguments =>
        {
            await _yourJobnetTopmenu.ClickAsync();
            await _yourCvInformationSidemenu.ClickAsync();
            return new ProfilKontaktoplysningerPage(Arguments);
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
            await _yourPlansAndAgreementSidemenu.ClickAsync();
            await _yourTasksSidemenu.ClickAsync();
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
}
