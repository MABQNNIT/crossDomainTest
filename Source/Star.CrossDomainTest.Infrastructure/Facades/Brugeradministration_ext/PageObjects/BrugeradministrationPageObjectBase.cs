using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.UiTest;

namespace Star.CrossDomainTest.Infrastructure.Facades.Brugeradministration_ext.PageObjects;

public class BrugeradministrationPageObjectBase<T> : PageObjectBase<T> where T : PageObjectBase<T>
{
    protected override string ExpectedTitleFragment => "Brugeradministration";

    public BrugeradministrationPageObjectBase(UiTestArguments args) : base(args)
    {
    }

    protected async Task WaitForPageToLoad()
    {
        // Wait for the page to be fully loaded
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 15000 });

        // Wait for the main container to be visible
        try
        {
            await Arguments.Page.WaitForSelectorAsync("body", new() { Timeout = 10000 });
        }
        catch (Exception ex)
        {
            await Console.Out.WriteLineAsync($"Warning: Could not find main container: {ex.Message}");
            // Continue anyway for simple page load verification
        }
    }

    protected async Task HandleCertificateAuthentication()
    {
        // Certificate authentication should be handled automatically by the browser context
        // If there are any authentication dialogs or redirects, handle them here
        // Wait a moment for any potential redirects after certificate selection
        await Task.Delay(2000);

        // Check if we're on a login page or need to handle authentication
        var currentUrl = Arguments.Page.Url;
        if (currentUrl.Contains("login") || currentUrl.Contains("auth"))
        {
            // Wait for automatic redirect after certificate authentication
            await Arguments.Page.WaitForURLAsync(url => !url.Contains("login") && !url.Contains("auth"),
                new() { Timeout = 30000 });
        }
    }
}
