using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.UiTest;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet.PageObjects;

public class JobnetMenu : JobnetPageObjectBase<JobnetMenu>
{
    private readonly ILocator _findJobMenuItem, _joblogMenuItem, _ditJobnetMenuItem;
    public JobnetMenu(UiTestArguments args) : base(args)
    {
        _findJobMenuItem = args.Page.GetByRole(AriaRole.Link, new() { Name = "Find job" });
        _joblogMenuItem = args.Page.GetByRole(AriaRole.Link, new() { Name = "Joblog" });
        _ditJobnetMenuItem = args.Page.GetByRole(AriaRole.Link, new() { Name = "Dit Jobnet" });
    }

    public async Task<FindJobPage> OpenFindJob()
    {
        await _findJobMenuItem.ClickAsync();
        return new FindJobPage(Arguments);
    }

    public async Task<JoblogPage> OpenJoblog()
    {
        await _joblogMenuItem.ClickAsync();
        return new JoblogPage(Arguments);
    }

    public async Task<DitJobnetPage> OpenDitJobnet()
    {
        await _ditJobnetMenuItem.ClickAsync();
        return new DitJobnetPage(Arguments);
    }
}