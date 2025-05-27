using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class ProfilKontaktoplysningerPage : JobnetPageObjectWithMenuBase<ProfilKontaktoplysningerPage>
{
    private readonly ILocator _profileNameTopBarLink, _profileContactInformationSidemenu, _usernameAndPasswordSidemenu,
    _deletePhoneNumber, _deleteEmail, _editPhoneNumber, _editEmail, _createPhoneNumber, _createEmail, _confirmEmail;

    private readonly Task _waitNetworkIdle, _waitDOMContentLoaded,
       _waitCallResponseOccupationSearch200BFF, _waitCallResponseGetPostalDistricy200BFF,
       _waitLoadStateLoad;
    public ProfilKontaktoplysningerPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        //navigation
        _profileNameTopBarLink = Arguments.Page.Locator("a[href='/profil']");
        _profileContactInformationSidemenu = Arguments.Page.GetByTestId("link-profil-kontaktoplysninger");
        _usernameAndPasswordSidemenu = Arguments.Page.GetByTestId("link-profil-adgangsoplysninger");
        _profileContactInformationSidemenu = Arguments.Page.GetByTestId("link-profil-kontaktinformationer");

        //Oprettelse
        _createEmail = Arguments.Page.GetByTestId("btn-opret-email");
        _createPhoneNumber = Arguments.Page.GetByTestId("btn-opret-telefonnummer");

        //Redigering
        _editEmail = Arguments.Page.GetByTestId("btn-rediger-email");
        _editPhoneNumber = Arguments.Page.GetByTestId("btn-rediger-telefonnummer");

        //Sletning
        _deletePhoneNumber = Arguments.Page.GetByTestId("btn-slet-telefonnummer");
        _deleteEmail = Arguments.Page.GetByTestId("btn-slet-email");

        //bekræftelsesdialog
        _confirmEmail = Arguments.Page.GetByTestId("btn-bekraeft-email");

        //waits
        //waits
        _waitLoadStateLoad = Arguments.Page.WaitForLoadStateAsync(LoadState.Load);
        _waitNetworkIdle = Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        _waitDOMContentLoaded = Arguments.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        _waitCallResponseOccupationSearch200BFF = Arguments.Page.WaitForResponseAsync(response => response.Url.Contains("/bff/OccupationSearch?") && response.Status == 200);
        _waitCallResponseGetPostalDistricy200BFF = Arguments.Page.WaitForResponseAsync(response => response.Url.Contains("bff/EksterneData/GetPostalDistricts?") && response.Status == 200);

    }
    public Task<ProfilKontaktoplysningerPage> OpenKontaktoplysninger()
    {
        return Execute(async arguments =>
        {
            await _profileNameTopBarLink.ClickAsync();            
            return new ProfilKontaktoplysningerPage(Arguments);
        });
    }
    public Task<BrugernavnOgPasswordPage> OpenBrugernavnOgPassword()
    {
        return Execute(async arguments =>
        {
            await _usernameAndPasswordSidemenu.ClickAsync();
            return new BrugernavnOgPasswordPage(Arguments);
        });
    }
    public Task<KontaktInformationerPage> OpenKontaktinformationer()
    {
        return Execute(async arguments =>
        {
            
            return new KontaktInformationerPage(Arguments);

        });
    }

    public Task RedigerTelefonnummer()
    {
        return Execute(async arguments =>
        {
        });
    }
}
