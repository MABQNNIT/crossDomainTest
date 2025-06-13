using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Facades.Lss.PageObjects;
using Star.VisiteringOgStatus.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;

public class EnrollPage : LssPageObjectBase<EnrollPage>
{
    private readonly ILocator _visCvLink;
    private readonly ILocator _jobcenterTilknytningLink;

    public EnrollPage(UiTestArguments arguments) : base(arguments)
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

    public Task<StatusPage> EnrollWithUnemploymentDegree(ClientCategoryTypeCodeList clientCategory, int unemploymentDegree)
    {
        return Execute(async arguments =>
        {
            await arguments.Page.GetById("clientCategoryChoice").SelectOptionAsync(new SelectOptionValue { Value = ((int)clientCategory).ToString() });
            await arguments.Page.GetById("unemploymentStatusChoice").SelectOptionAsync(new SelectOptionValue { Value = unemploymentDegree.ToString() });
            await arguments.Page.GetById("enrollmentDate").FillAsync(DateTime.Today.ToString("dd-MM-yyyy"));
            await arguments.Page.GetByRole(AriaRole.Button, new() { Name = "OK" }).ClickAsync();
            return new StatusPage(arguments);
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

    public Task<StatusPage> Enroll(ClientCategoryTypeCodeList clientCategory)
    {
        return Execute(async arguments =>
        {
            await arguments.Page.GetById("clientCategoryChoice").SelectOptionAsync(new SelectOptionValue { Value = ((int)clientCategory).ToString() });
            await arguments.Page.GetById("unemploymentStatusChoice").SelectOptionAsync(new SelectOptionValue { Value = "4" });
            await arguments.Page.GetById("enrollmentDate").FillAsync(DateTime.Today.ToString("dd-MM-yyyy"));

            await arguments.Page.GetByRole(AriaRole.Button).First.ClickAsync();

            return new StatusPage(arguments);
        });
    }
}