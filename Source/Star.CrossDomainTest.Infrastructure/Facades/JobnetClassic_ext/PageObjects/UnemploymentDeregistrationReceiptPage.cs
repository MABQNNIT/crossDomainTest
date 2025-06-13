using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobnetClassic_ext.PageObjects;

public class UnemploymentDeregistrationReceiptPage : JobnetClassicPageObjectBase<UnemploymentDeregistrationReceiptPage>
{
    private readonly ILocator _successHeading;
    private readonly ILocator _frontPageLink;

    public UnemploymentDeregistrationReceiptPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _successHeading = Arguments.Page.GetByRole(AriaRole.Heading, new() { Name = "Afmeld dig jobcentret - Kvittering" });
        _frontPageLink = Arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Til 'Forsiden'" });
    }

    public async Task<bool> IsDeregistrationSuccessful()
    {
        try
        {
            return await _successHeading.IsVisibleAsync();
        }
        catch (Exception)
        {
            return false;
        }
    }

    public async Task<string> GetReceiptDate()
    {
        var dateElement = Arguments.Page.Locator("span:has-text('Dato:')");
        return await dateElement.TextContentAsync() ?? "";
    }

    public Task<MyPage> ReturnToFrontPage()
    {
        return Execute(async arguments =>
        {
            await _frontPageLink.ClickAsync();
            await Task.Delay(2000);
            return new MyPage(arguments);
        });
    }
}
