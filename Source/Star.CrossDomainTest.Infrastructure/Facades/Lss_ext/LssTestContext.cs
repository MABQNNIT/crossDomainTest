using Star.CrossDomainTest.Infrastructure.Facades.Login;
using Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext;

public class LssTestContext : UiTestContextBase
{
    public LssTestContext(UiTestArguments arguments) : base(arguments)
    {
    }

    public async Task<FrontPage> GotoFrontPage()
    {
        FrontPage fe = new FrontPage(Arguments);
        await fe.Goto();
        return fe;
    }

    public async Task LogIn()
    {
        string tmpUrl = "https://landssupportt14.starcloud.dk/Security/LogIn";
        string realUrl = Arguments.BaseUri + "Security/LogIn";
        await Arguments.Page.GotoAsync(tmpUrl).WaitAsync(TimeSpan.FromSeconds(5));
        ValgAfLogIndPage valgAfLogIndPage = new(Arguments);
        await valgAfLogIndPage.LogIndMedCertifikat();

        /*
           var page = await context.NewPageAsync();
           await page.GotoAsync("https://landssupportt14.starcloud.dk/Security/LogIn");
           
           await page.GotoAsync("https://logint14.starcloud.dk/choose-organisation");
           await page.Locator("#choose-organisation path").ClickAsync();
           await page.GetByRole(AriaRole.Option, new() { Name = "Star DFDG" }).ClickAsync();
           await page.GetByRole(AriaRole.Button, new() { Name = "Login med valgte organisation" }).ClickAsync();
           */

    }
}