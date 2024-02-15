using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;

public class StatusPage : LssPageObjectBase<StatusPage>
{
    private readonly ILocator _visCvLink;
    private readonly ILocator _jobcenterTilknytningLink;

    public StatusPage(UiTestArguments arguments) : base(arguments)
    {
        _visCvLink = Arguments.Page.GetByText("Vis CV");
        _jobcenterTilknytningLink = Arguments.Page.GetByText("Redigér jobcentertilknytning");
    }

    public Task<CvPage> VisCv()
    {
        return Execute(async arguments =>
        {
            await _visCvLink.ClickAsync();
            return new CvPage(arguments);
        });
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