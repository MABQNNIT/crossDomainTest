using Microsoft.Playwright;
using NUnit.Framework;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;

public class ValgAfLogIndPage : LssPageObjectBase<ValgAfLogIndPage>
{
    public ValgAfLogIndPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
    }

    public async Task<CertificateLogIndPage> LogIndMedCertifikat()
    {
        await Arguments.Page.GotoAsync(Arguments.BaseUri.ToString());
        
        // Pipeline environments are slower and need time for authentication options to render
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new()
        {
            Timeout = 30000 // Extended timeout for pipeline environments
        });

        // Wait for certificate button to be available with retry logic
        var certificateButton = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Certifikat" });
        try
        {
            await certificateButton.WaitForAsync(new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 45000 // Extended timeout for slow pipeline rendering
            });
        }
        catch (TimeoutException)
        {
            Console.WriteLine("Timeout waiting for Certifikat; current URL: " + Arguments.Page.Url);
            var html = await Arguments.Page.ContentAsync();
            Console.WriteLine(html[..Math.Min(html.Length, 5000)]);
            TestContext.WriteLine(html);
            throw;
        }

        // Additional safety wait for any dynamic authentication content
        await Arguments.Page.WaitForTimeoutAsync(2000);
        
        await certificateButton.ClickAsync();
        return new CertificateLogIndPage(Arguments);
    }
}