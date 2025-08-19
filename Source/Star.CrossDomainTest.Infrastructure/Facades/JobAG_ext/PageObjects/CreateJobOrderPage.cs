using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobAG_ext.PageObjects;
public class CreateJobOrderPage : JobAGPageObjectBase<CreateJobOrderPage>
{
    public CreateJobOrderPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
    }

    public async Task<bool> CreateJobOrderByForm()
    {
        Task<bool> isCreated = Task.FromResult(false);

        await Execute(async args =>
        {
            await args.Page.Locator(".css-u9a68f").ClickAsync();

            await args.Page.GetByRole(AriaRole.Option).Nth(1).ClickAsync();

            await args.Page.Locator("input[name='organisationType'][value='8']").ClickAsync();

            await args.Page.WaitForTimeoutAsync(1500);

            await args.Page.GetByLabel("Ansvarlig jobcenter").SelectOptionAsync(new[] { "15100" });

            var numOfPositions = args.Page.Locator("input[name='numberOfPositions']");
            await numOfPositions.ClickAsync();
            await InputText(numOfPositions, "3");

            var jobDescription = args.Page.GetByTestId("testId-TextArea");
            await jobDescription.ClickAsync();
            await InputText(jobDescription, "Vi søger en medarbejder med masser af kompetencer");

            await args.Page.GetByLabel("Arbejdstid", new() { Exact = true }).SelectOptionAsync(new[] { "Fuldtid" });

            await args.Page.WaitForTimeoutAsync(1500);

            await args.Page.GetByRole(AriaRole.Button, new() { Name = "Send jobordre" }).Nth(1).ClickAsync();

            await args.Page.WaitForTimeoutAsync(1500);

            isCreated = GetFormResult(args);
        });

        return await isCreated;
    }

}
