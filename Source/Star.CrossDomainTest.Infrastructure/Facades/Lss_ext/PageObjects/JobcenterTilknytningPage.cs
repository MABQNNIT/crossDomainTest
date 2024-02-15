using Star.CrossDomainTest.Infrastructure.Facades.Lss.PageObjects;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;

public class JobcenterTilknytningPage : LssPageObjectBase<JobcenterTilknytningPage>
{
    public JobcenterTilknytningPage(UiTestArguments arguments)
        : base(arguments)
    {
    }

    public Task<StatusPage> SkiftJobcenter(string jobcenter)
    {
        return Execute(async arguments =>
        {
            await arguments.Page.GetById("JobCenter").SelectOptionAsync(jobcenter);
            await arguments.Page.GetByText("OK").ClickAsync();
            return new StatusPage(arguments);
        });
    }
}