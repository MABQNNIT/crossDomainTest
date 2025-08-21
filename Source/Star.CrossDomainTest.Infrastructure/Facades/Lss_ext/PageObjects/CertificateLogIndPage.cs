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
        
        // Wait for certificate page to fully load
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle, new()
        {
            Timeout = 45000 // Extended timeout for pipeline environments
        });
        
        // Wait for certificate selector to be available
        var certificateSelector = page.Locator(".css-u9a68f");
        await certificateSelector.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = 30000
        });
        
        await certificateSelector.ClickAsync();
        
        // Wait for organization combobox to be available and fill it
        var orgCombobox = page.GetByRole(AriaRole.Combobox, new() { Name = "Organisationskode*" });
        await orgCombobox.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = 30000
        });
        
        await orgCombobox.FillAsync("star dfdg");
        await orgCombobox.PressAsync("Enter");
        
        // Wait for login button to be available
        var loginButton = page.GetByRole(AriaRole.Button, new() { Name = "Login med valgte organisation" });
        await loginButton.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = 30000
        });
        
        await loginButton.ClickAsync();
        
        // Wait for login to complete
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle, new()
        {
            Timeout = 60000 // Extended timeout for authentication process
        });
    }
}