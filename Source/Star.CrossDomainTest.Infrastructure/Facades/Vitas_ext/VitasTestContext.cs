using Star.CrossDomainTest.Infrastructure.Facades.Vitas_ext.PageObjects;

namespace Star.CrossDomainTest.Infrastructure.Facades.Vitas_ext;

public class VitasTestContext
{
    private readonly UiTestArguments _arguments;

    public VitasTestContext(UiTestArguments arguments)
    {
        _arguments = arguments;
    }

    public Task<LoginPage> GotoLoginPage()
    {
        return LoginPage.NavigateTo(_arguments);
    }

    public async Task<KorsbaekLoginPage> GotoKorsbaekLoginPage()
    {
        var municipalityPage = await MunicipalityPage.NavigateTo(_arguments);
        var idpSelectionPage = await municipalityPage.ClickLogOnAsMunicipality();
        return await idpSelectionPage.SelectKorsbaekKommune();
    }

    public async Task<MitIdTestLoginPage> GotoVirksomhedLoginPage()
    {
        var startPage = await VirksomhedStartPage.NavigateTo(_arguments);
        var mitIdLoginPage = await startPage.ClickLogOnMedMitId();
        return await mitIdLoginPage.ClickTestLogin();
    }
}