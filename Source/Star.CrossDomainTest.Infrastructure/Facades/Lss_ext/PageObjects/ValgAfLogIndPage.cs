using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;

public class ValgAfLogIndPage : LssPageObjectBase<ValgAfLogIndPage>
{
    public ValgAfLogIndPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
    }

    public async Task<CertificateLogIndPage> LogIndMedCertifikat()
    {
        await Arguments.Page.GotoAsync(Arguments.BaseUri.ToString());
        await Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Certifikat" }).ClickAsync();
        return new CertificateLogIndPage(Arguments);
    }
}