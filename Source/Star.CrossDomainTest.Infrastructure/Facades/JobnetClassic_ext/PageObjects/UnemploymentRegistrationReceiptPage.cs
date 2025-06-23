using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobnetClassic_ext.PageObjects;

public class UnemploymentRegistrationReceiptPage : JobnetClassicPageObjectBase<UnemploymentRegistrationReceiptPage>
{
    private readonly ILocator _successHeading;
    private readonly ILocator _frontPageLink;

    public UnemploymentRegistrationReceiptPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _successHeading = Arguments.Page.GetByRole(AriaRole.Heading, new() { Name = "Du har tilmeldt dig som ledig - Kvittering" });
        _frontPageLink = Arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Til 'Forsiden'" });
    }

    public async Task<bool> IsRegistrationSuccessful()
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
        // Look for the date in the receipt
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
