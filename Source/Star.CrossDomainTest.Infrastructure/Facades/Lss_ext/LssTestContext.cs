using Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;
using Star.CrossDomainTest.Infrastructure.Ui;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext;

public class LssTestContext : UiTestContextBase
{
    public LssTestContext(UiTestArguments arguments) : base(arguments)
    {
    }

    public async Task<FrontPage> GotoFrontPage()
    {
        ValgAfLogIndPage valgAfLogInd = new ValgAfLogIndPage(Arguments);
        var certificatePage = await valgAfLogInd.LogIndMedCertifikat();
        await certificatePage.LoginAsDfdg();

        FrontPage fe = new FrontPage(Arguments);
        await fe.Goto();
        return fe;
    }
}