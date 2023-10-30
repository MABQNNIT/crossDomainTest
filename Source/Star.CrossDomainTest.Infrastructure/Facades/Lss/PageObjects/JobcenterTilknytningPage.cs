using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss.PageObjects;

public class JobcenterTilknytningPage : LssPageObjectBase<JobcenterTilknytningPage>
{
    private readonly UiTestArguments _arguments;

    public JobcenterTilknytningPage(UiTestArguments arguments) : base(arguments)
    {
        _arguments = arguments;
    }

    public async Task<StatusPage> SkiftJobcenter(string jobcenter)
    {
        await PerformUiAction(async page =>
        {
            await page.GetById("JobCenter").SelectOptionAsync(jobcenter);
            await page.GetByText("OK").ClickAsync();
        });

        await _arguments.Page.GetById("JobCenter").SelectOptionAsync(jobcenter);
        await _arguments.Page.GetByText("OK").ClickAsync();
        return new StatusPage(Arguments);
    }

    public async Task<StatusPage> Gem(string jobcenter)
    {
    }

    public async Task<StatusPage> GotoPage(string jobcenter)
    {
    }


}

public static class PlaywrightExtensions
{
    public static ILocator GetById(this IPage page, string id)
    {
        return page.Locator($"#{id}");
    }

    public static ILocator GetByName(this IPage page, string name)
    {
        return page.Locator($"[name='{name}']");
    }
}