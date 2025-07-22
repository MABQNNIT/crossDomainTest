using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;

public class StatusPage : LssPageObjectBase<StatusPage>
{
    private readonly ILocator _visCvLink;
    private readonly ILocator _enrollLink;
    private readonly ILocator _jobcenterTilknytningLink;
    private readonly ILocator _cancelEnrollmentLink;

    public StatusPage(UiTestArguments arguments) : base(arguments)
    {
        _visCvLink = Arguments.Page.GetByText("Vis CV");
        _enrollLink = Arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Tilmeld", Exact = true });
        _jobcenterTilknytningLink = Arguments.Page.GetByText("Redigér jobcentertilknytning");
        _cancelEnrollmentLink = Arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Afmeld", Exact = true });
    }

    public async Task<CancelEnrollmentPage> GoToCancelEnrollment()
    {
        await _cancelEnrollmentLink.ClickAsync();
        return new CancelEnrollmentPage(Arguments);
    }
    public async Task<bool> VerifyEnrollmentStatus()
    {
        // Navigate back to status page
        await Arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Status" }).ClickAsync();
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Find and expand the Tilmeldinger accordion if needed
        var accordionContainer = Arguments.Page.Locator(".simpleAccordionContainer")
            .Filter(new() { HasTextRegex = new Regex("^Tilmeldinger$") });

        if (await accordionContainer.IsVisibleAsync())
        {
            var accordionContent = accordionContainer.Locator(".simpleAccordionContent");
            if (!await accordionContent.IsVisibleAsync())
            {
                var accordionHeader = accordionContainer.Locator(".simpleAccordionHeader");
                await accordionHeader.ClickAsync();
                await Arguments.Page.WaitForTimeoutAsync(30000);
            }
        }

        // Get today's date in the format used in the table (dd-MM-yyyy)
        string todayDate = DateTime.Now.ToString("dd-MM-yyyy");

        // Look for our new enrollment: today's date + Dagpengemodtager + empty end date
        var activeEnrollmentRow = Arguments.Page.Locator("tr.bold")
            .Filter(new() { HasText = todayDate })
            .Filter(new() { HasText = "Dagpengemodtager" });

        var rowCount = await activeEnrollmentRow.CountAsync();
        if (rowCount == 0) return false;

        // Check if any matching row has an empty end date (active enrollment)
        for (int i = 0; i < rowCount; i++)
        {
            var row = activeEnrollmentRow.Nth(i);
            var endDateCell = row.Locator("td").Nth(5); // Slutdato column
            var endDateText = await endDateCell.InnerTextAsync();

            if (string.IsNullOrWhiteSpace(endDateText.Trim()))
            {
                return true; // Found active enrollment
            }
        }

        return false;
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
