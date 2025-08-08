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

    public async Task CleanupExistingEnrollments()
    {
        // Navigate to status page first
        await Arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Status" }).ClickAsync();
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Expand Tilmeldinger accordion
        await ExpandTilmeldingerAccordion();

        // Get today's date for filtering recent enrollments
        string todayDate = DateTime.Now.ToString("dd-MM-yyyy");
        string yesterdayDate = DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy");

        // Find active enrollments (those without end dates from recent days)
        var activeEnrollmentRows = Arguments.Page.Locator("tr.bold")
            .Filter(new()
            {
                HasTextRegex = new Regex($"({todayDate}|{yesterdayDate})")
            })
            .Filter(new() { HasText = "Dagpengemodtager" });

        var rowCount = await activeEnrollmentRows.CountAsync();

        for (int i = 0; i < rowCount; i++)
        {
            var row = activeEnrollmentRows.Nth(i);
            var endDateCell = row.Locator("td").Nth(5); // Slutdato column
            var endDateText = await endDateCell.InnerTextAsync();

            // If end date is empty, this enrollment is active - cancel it
            if (string.IsNullOrWhiteSpace(endDateText.Trim()))
            {
                // Navigate to cancel enrollment
                var cancelPage = await GoToCancelEnrollment();
                await cancelPage.CancelEnrollment(1); // 1 = "I arbejde"

                // Return to status page for next iteration
                await Arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Status" }).ClickAsync();
                await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                await ExpandTilmeldingerAccordion();

                break; // Process one at a time to avoid stale element issues
            }
        }
    }

    private async Task ExpandTilmeldingerAccordion()
    {
        var accordionContainer = Arguments.Page.Locator(".simpleAccordionContainer")
            .Filter(new() { HasTextRegex = new Regex("^Tilmeldinger$") });

        if (await accordionContainer.IsVisibleAsync())
        {
            var accordionContent = accordionContainer.Locator(".simpleAccordionContent");
            if (!await accordionContent.IsVisibleAsync())
            {
                var accordionHeader = accordionContainer.Locator(".simpleAccordionHeader");
                await accordionHeader.ClickAsync();

                // Wait for the AJAX content to load
                await Arguments.Page.WaitForSelectorAsync(".listView tbody tr", new()
                {
                    Timeout = 45000 // Safe for deployment
                });

                // Wait for network to be idle (AJAX requests complete)
                await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new()
                {
                    Timeout = 45000 // Safe for deployment
                });

                // Give it a moment for all content to render
                await Arguments.Page.WaitForTimeoutAsync(5000); // Increased for deployment safety
            }
        }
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
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new()
        {
            Timeout = 45000 // Safe for deployment
        });

        // Expand accordion
        await ExpandTilmeldingerAccordion();

        // Get today's date in the format used in the table (dd-MM-yyyy)
        string todayDate = DateTime.Now.ToString("dd-MM-yyyy");

        // Use specific selector to find recent enrollments
        var recentEnrollmentRows = Arguments.Page.Locator("tr.bold")
            .Filter(new() { HasText = todayDate })
            .Filter(new() { HasText = "Dagpengemodtager" });

        var rowCount = await recentEnrollmentRows.CountAsync();
        if (rowCount == 0) return false;

        // Check if any matching row has an empty end date (active enrollment)
        for (int i = 0; i < rowCount; i++)
        {
            var row = recentEnrollmentRows.Nth(i);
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