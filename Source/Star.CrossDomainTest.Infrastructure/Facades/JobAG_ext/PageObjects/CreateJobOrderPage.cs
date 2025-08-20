using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobAG_ext.PageObjects;
public class CreateJobOrderPage : JobAGPageObjectBase<CreateJobOrderPage>
{
    private readonly string Path = "/jobordrer/opret";

    public CreateJobOrderPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
    }

    public override async Task Goto()
    {
        await Arguments.Page.GotoAsync($"{Arguments.BaseUri.ToString()}{Path}");
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = _loadStateTimeout });
    }

    public async Task<bool> CreateJobOrderByForm()
    {
        Task<bool> isCreated = Task.FromResult(false);

        await Execute(async args =>
        {
            await args.Page.Locator(".css-u9a68f").ClickAsync(); // Input Job Role

            var jobRole = args.Page.GetByRole(AriaRole.Option).Nth(1);

            await ClickAndWait(() => jobRole.ClickAsync(), 1);

            var organisationType = args.Page.Locator("input[name='organisationType'][value='8']");

            await ClickAndWait(() => organisationType.ClickAsync(), 1); // Input Organisation Type

            await args.Page.WaitForTimeoutAsync(1500);

            await args.Page.GetByLabel("Ansvarlig jobcenter").SelectOptionAsync(new[] { "15100" }); // Input Jobcenter

            var numOfPositions = args.Page.Locator("input[name='numberOfPositions']");
            await ClickAndWait(() => numOfPositions.ClickAsync(), 1);
            await InputTextAndWait(numOfPositions, "3"); // Input number of positions needed for the job

            var jobDescription = args.Page.GetByTestId("testId-TextArea");
            await ClickAndWait(() => jobDescription.ClickAsync(), 1);
            await InputTextAndWait(jobDescription, "Vi søger en medarbejder med masser af kompetencer"); // Input Job Description

            await args.Page.GetByLabel("Arbejdstid", new() { Exact = true }).SelectOptionAsync(new[] { "Fuldtid" }); // Input Work Hours

            await args.Page.WaitForTimeoutAsync(1500);

            var submitButton = args.Page.Locator(".button.button-primary[type=submit]").Nth(0);

            await ClickAndWait(() => submitButton.ClickAsync(), 1); // Submit Form

            await args.Page.WaitForTimeoutAsync(1500);

            isCreated = GetFormResult(args);
        });

        return await isCreated;
    }

}
