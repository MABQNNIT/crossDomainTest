using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;

public class StatusPage : LssPageObjectBase<StatusPage>
{
    private readonly ILocator _visCvLink;
    private readonly ILocator _enrollLink;
    private readonly ILocator _jobcenterTilknytningLink;

    public StatusPage(UiTestArguments arguments) : base(arguments)
    {
        _visCvLink = Arguments.Page.GetByText("Vis CV");
        _enrollLink = Arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Tilmeld", Exact = true });
        _jobcenterTilknytningLink = Arguments.Page.GetByText("Redigér jobcentertilknytning");
    }

    public async Task<CvPage> VisCv()
    {
        await _visCvLink.ClickAsync();
        return new CvPage(Arguments);
    }

    public async Task<EnrollPage> GoToEnroll()
    {
        await _enrollLink.ClickAsync();
        return new EnrollPage(Arguments);
    }

    public Task<JobcenterTilknytningPage> RedigerJobcentertilknytning()
    {
        return Execute(async arguments =>
        {
            await _jobcenterTilknytningLink.ClickAsync();
            return new JobcenterTilknytningPage(arguments);
        });
    }
}
