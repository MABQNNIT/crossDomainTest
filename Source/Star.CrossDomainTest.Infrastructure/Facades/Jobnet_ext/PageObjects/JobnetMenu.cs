using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class JobnetMenu : JobnetPageObjectBase<JobnetMenu>
{
    private readonly ILocator _findJobMenuItem;
    public JobnetMenu(UiTestArguments args) : base(args)
    {
        _findJobMenuItem = args.Page.GetByRole(AriaRole.Link, new() { Name = "Find job" });
    }

    public async Task<FindJobPage> OpenFindJob()
    {
        throw new NotImplementedException("No menu exists in the current jobnet version");
        //await _findJobMenuItem.ClickAsync();
        //return new FindJobPage(Arguments);
    }
} //todo: skal denne side ikke slettes?