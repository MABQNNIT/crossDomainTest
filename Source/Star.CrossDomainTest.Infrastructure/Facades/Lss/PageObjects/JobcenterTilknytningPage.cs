namespace Star.CrossDomainTest.Infrastructure.Facades.Lss.PageObjects;

public class JobcenterTilknytningPage : LssPageObjectBase<JobcenterTilknytningPage>
{
    public JobcenterTilknytningPage(UiTestArguments arguments)
        : base(arguments)
    {
    }

    public async Task<StatusPage> SkiftJobcenter(string jobcenter)
    {
        return await Execute(async arguments =>
        {
            await arguments.Page.GetById("JobCenter").SelectOptionAsync(jobcenter);
            await arguments.Page.GetByText("OK").ClickAsync();
            return new StatusPage(arguments);
        });
    }
}