using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Ui;

namespace Star.CrossDomainTest.Infrastructure.Facades.Vitas_ext.PageObjects;

public class VirksomhedStartPage : VitasPageObjectBase<VirksomhedStartPage>
{
    private readonly ILocator _logOnMedMitIdButton;

    public VirksomhedStartPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _logOnMedMitIdButton = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Log på med MitID" });
    }

    public static Task<VirksomhedStartPage> NavigateTo(UiTestArguments arguments)
    {
        return ExecuteStatic(arguments, async args =>
        {
            // Navigate to root URL (BaseUri has /start/star, but we need the domain root)
            var baseUri = args.BaseUri;
            var rootUrl = $"{baseUri.Scheme}://{baseUri.Host}/";
            await args.Page.GotoAsync(rootUrl);
            await args.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 15000 });
            return new VirksomhedStartPage(args);
        });
    }

    public Task<MitIdLoginPage> ClickLogOnMedMitId()
    {
        return Execute(async arguments =>
        {
            await _logOnMedMitIdButton.WaitForAsync(new() { Timeout = 10000 });
            await _logOnMedMitIdButton.ClickAsync();
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 15000 });
            return new MitIdLoginPage(arguments);
        });
    }
}

