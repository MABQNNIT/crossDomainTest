using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Ui;

namespace Star.CrossDomainTest.Infrastructure.Facades.Vitas_ext.PageObjects;

public class AccessDeniedPage : VitasPageObjectBase<AccessDeniedPage>
{
    private readonly ILocator _heading;
    private readonly ILocator _messageText;

    public AccessDeniedPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _heading = Arguments.Page.GetByRole(AriaRole.Heading, new() { Name = "Adgangsanmodning afvist" });
        _messageText = Arguments.Page.Locator("p").Filter(new() { HasText = "Din adgangsanmodning er afvist" });
    }

    public Task<string> GetHeadingText()
    {
        return Execute(async arguments =>
        {
            await _heading.WaitForAsync(new() { Timeout = 10000 });
            return await _heading.TextContentAsync() ?? string.Empty;
        });
    }

    public Task<string> GetMessageText()
    {
        return Execute(async arguments =>
        {
            await _messageText.WaitForAsync(new() { Timeout = 10000 });
            return await _messageText.TextContentAsync() ?? string.Empty;
        });
    }

    public Task<bool> IsAccessDeniedMessageVisible()
    {
        return Execute(async arguments =>
        {
            await _heading.WaitForAsync(new() { Timeout = 10000 });
            return await _heading.IsVisibleAsync();
        });
    }
}




