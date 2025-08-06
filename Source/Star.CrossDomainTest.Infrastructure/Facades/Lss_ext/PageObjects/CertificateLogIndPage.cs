using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;

public class CertificateLogIndPage : LssPageObjectBase<NemLogIndPage>
{
    public CertificateLogIndPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
    }

    public async Task LoginAsDfdg()
    {
        var page = Arguments.Page;
        await page.Locator(".css-u9a68f").ClickAsync();
        await page.GetByRole(AriaRole.Combobox, new() { Name = "Organisationskode*" }).FillAsync("star dfdg");
        await page.GetByRole(AriaRole.Combobox, new() { Name = "Organisationskode*" }).PressAsync("Enter");
        await page.GetByRole(AriaRole.Button, new() { Name = "Login med valgte organisation" }).ClickAsync();
    }
}