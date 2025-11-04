using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Ui;

namespace Star.CrossDomainTest.Infrastructure.Facades.Vitas_ext.PageObjects;

public class MunicipalityPage : VitasPageObjectBase<MunicipalityPage>
{
    private readonly ILocator _logOnAsMunicipalityButton;

    public MunicipalityPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _logOnAsMunicipalityButton = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Log på som kommune" });
    }

    public static Task<MunicipalityPage> NavigateTo(UiTestArguments arguments)
    {
        return ExecuteStatic(arguments, async args =>
        {
            // Navigate to root URL (BaseUri has /start/star, but we need the domain root)
            var baseUri = args.BaseUri;
            var rootUrl = $"{baseUri.Scheme}://{baseUri.Host}/";
            await args.Page.GotoAsync(rootUrl);
            await args.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 15000 });
            
            // Click the "Kommune" link to navigate to municipality page
            var kommuneLink = args.Page.GetByRole(AriaRole.Link, new() { Name = "Kommune" });
            await kommuneLink.WaitForAsync(new() { Timeout = 10000 });
            await kommuneLink.ClickAsync();
            await args.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 15000 });
            
            return new MunicipalityPage(args);
        });
    }

    public Task<KombitIdpSelectionPage> ClickLogOnAsMunicipality()
    {
        return Execute(async arguments =>
        {
            await _logOnAsMunicipalityButton.WaitForAsync(new() { Timeout = 10000 });
            await _logOnAsMunicipalityButton.ClickAsync();
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 15000 });
            return new KombitIdpSelectionPage(arguments);
        });
    }
}

