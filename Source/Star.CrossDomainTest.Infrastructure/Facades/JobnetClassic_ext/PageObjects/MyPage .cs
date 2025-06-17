using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobnetClassic_ext.PageObjects;

public class MyPage : JobnetClassicPageObjectBase<MyPage>
{
    private readonly ILocator _logoutLink;
    private readonly ILocator _closePopupButton;
    private readonly ILocator _plansAndSchedulesLink;

    public MyPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _logoutLink = Arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Log ud" });
        _closePopupButton = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Luk vindue" });
        _plansAndSchedulesLink = Arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Planer og Aftaler" });
    }

    public async Task<MyPage> NavigateToMyPage()
    {
        await Arguments.Page.GotoAsync($"{Arguments.BaseUri}CV/Citizen/MyPage");

        // Try to close popup if it appears
        try
        {
            await _closePopupButton.SafeClickAsync();
        }
        catch (Exception ex)
        {
            await Console.Out.WriteLineAsync($"No popup window appeared or failed to close it: {ex.Message}");
        }

        return this;
    }

    public Task<PlansAndSchedulesPage> NavigateToPlansAndSchedules()
    {
        return Execute(async arguments =>
        {
            await _plansAndSchedulesLink.SafeClickAsync();
            await Task.Delay(200);
            return new PlansAndSchedulesPage(arguments);
        });
    }

    public async Task<bool> IsLoggedIn()
    {
        await Task.Delay(1000);
        return await _logoutLink.IsVisibleAsync();
    }

    public async Task Logout()
    {
        if (await IsLoggedIn())
        {
            await _logoutLink.ClickAsync();
        }
    }
}
