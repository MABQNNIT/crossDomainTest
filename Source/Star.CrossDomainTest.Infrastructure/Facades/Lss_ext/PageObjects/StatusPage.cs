using Microsoft.Playwright;
using System.Text.RegularExpressions;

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
        // Enterprise-level navigation to status page with retry logic
        await NavigateToStatusPageSafely();

        // Expand Tilmeldinger accordion with robust error handling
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
                await NavigateToStatusPageSafely();
                await ExpandTilmeldingerAccordion();

                break; // Process one at a time to avoid stale element issues
            }
        }
    }

    /// <summary>
    /// Enterprise-level method to safely navigate to Status page with retry logic
    /// </summary>
    private async Task NavigateToStatusPageSafely()
    {
        const int maxRetries = 3;
        Exception? lastException = null;

        for (int attempt = 1; attempt <= maxRetries; attempt++)
        {
            try
            {
                // Wait for Status link to be available with extended timeout
                var statusLink = Arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Status" });
                await statusLink.WaitForAsync(new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 60000 // Extended timeout for slow pipeline environments
                });

                // Click the Status link
                await statusLink.ClickAsync();

                // Wait for navigation to complete with extended timeout
                await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new()
                {
                    Timeout = 90000 // Extended timeout for slow pipeline environments
                });

                // Additional wait to ensure page is fully rendered
                await Arguments.Page.WaitForTimeoutAsync(10000);

                // Verify we're on the status page by checking for the specific "Tilmeldinger" accordion
                // This is more specific than generic accordion containers and avoids strict mode violations
                var tilmeldingerAccordion = Arguments.Page.Locator(".simpleAccordionContainer")
                    .Filter(new() { HasTextRegex = new Regex("^Tilmeldinger$") });
                await tilmeldingerAccordion.WaitForAsync(new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Attached, // Use Attached instead of Visible to be less strict
                    Timeout = 30000
                });

                return; // Success - exit retry loop
            }
            catch (Exception ex)
            {
                lastException = ex;
                Console.WriteLine($"NavigateToStatusPageSafely attempt {attempt}/{maxRetries} failed: {ex.Message}");
                
                if (attempt < maxRetries)
                {
                    // Wait before retry with exponential backoff
                    await Arguments.Page.WaitForTimeoutAsync(2000 * attempt);
                }
            }
        }

        throw new Exception($"Failed to navigate to Status page after {maxRetries} attempts. " +
            $"This often indicates slow deployment environment or page structure changes. " +
            $"Last error: {lastException?.Message}", lastException);
    }

    private async Task ExpandTilmeldingerAccordion()
    {
        const int maxRetries = 3;
        Exception? lastException = null;

        for (int attempt = 1; attempt <= maxRetries; attempt++)
        {
            try
            {
                var accordionContainer = Arguments.Page.Locator(".simpleAccordionContainer")
                    .Filter(new() { HasTextRegex = new Regex("^Tilmeldinger$") });

                // Wait for accordion container to be visible with extended timeout
                await accordionContainer.WaitForAsync(new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 60000 // Extended timeout for slow pipeline environments
                });

                if (await accordionContainer.IsVisibleAsync())
                {
                    var accordionContent = accordionContainer.Locator(".simpleAccordionContent");
                    if (!await accordionContent.IsVisibleAsync())
                    {
                        var accordionHeader = accordionContainer.Locator(".simpleAccordionHeader");
                        
                        // Wait for header to be clickable
                        await accordionHeader.WaitForAsync(new LocatorWaitForOptions
                        {
                            State = WaitForSelectorState.Visible,
                            Timeout = 30000
                        });

                        await accordionHeader.ClickAsync();

                        // Wait for the AJAX content to load with extended timeout
                        await Arguments.Page.WaitForSelectorAsync(".listView tbody tr", new()
                        {
                            Timeout = 90000 // Extended timeout for slow pipeline environments
                        });

                        // Wait for network to be idle (AJAX requests complete)
                        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new()
                        {
                            Timeout = 90000 // Extended timeout for slow pipeline environments
                        });

                        // Give it extra time for all content to render in slow environments
                        await Arguments.Page.WaitForTimeoutAsync(15000); // Increased for deployment safety
                    }
                }

                return; // Success - exit retry loop
            }
            catch (Exception ex)
            {
                lastException = ex;
                Console.WriteLine($"ExpandTilmeldingerAccordion attempt {attempt}/{maxRetries} failed: {ex.Message}");
                
                if (attempt < maxRetries)
                {
                    // Wait before retry with exponential backoff
                    await Arguments.Page.WaitForTimeoutAsync(3000 * attempt);
                }
            }
        }

        throw new Exception($"Failed to expand Tilmeldinger accordion after {maxRetries} attempts. " +
            $"This often indicates slow deployment environment or page structure changes. " +
            $"Last error: {lastException?.Message}", lastException);
    }

    public async Task<CancelEnrollmentPage> GoToCancelEnrollment()
    {
        await _cancelEnrollmentLink.ClickAsync();

        // Wait for the cancel enrollment page to load completely
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new()
        {
            Timeout = 45000 // Safe for deployment
        });

        // Additional wait to ensure form elements are fully rendered
        await Arguments.Page.WaitForTimeoutAsync(5000);

        return new CancelEnrollmentPage(Arguments);
    }

    /// <summary>
    /// Verifies enrollment status on the current status page (assumes we're already on StatusPage)
    /// </summary>
    /// <returns>True if citizen is enrolled, false if not enrolled</returns>
    public async Task<bool> VerifyEnrollmentStatus()
    {
        // Small delay to ensure any pending UI updates are complete
        await Arguments.Page.WaitForTimeoutAsync(1000);

        // Expand accordion to see current enrollments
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

    /// <summary>
    /// Navigates to status page first, then verifies enrollment status
    /// Use this when you're not sure if you're already on the status page
    /// </summary>
    /// <returns>True if citizen is enrolled, false if not enrolled</returns>
    public async Task<bool> NavigateAndVerifyEnrollmentStatus()
    {
        // Navigate back to status page using enterprise-level safe navigation
        await NavigateToStatusPageSafely();

        return await VerifyEnrollmentStatus();
    }

    public async Task<CvPage> VisCv()
    {
        await _visCvLink.ClickAsync();

        // Wait for the CV page to load completely
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new()
        {
            Timeout = 45000 // Safe for deployment
        });

        // Additional wait to ensure CV content is fully rendered
        await Arguments.Page.WaitForTimeoutAsync(5000);

        return new CvPage(Arguments);
    }

    public async Task<EnrollPage> GoToEnroll()
    {
        await _enrollLink.ClickAsync();

        // Wait for the enrollment page to load completely
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new()
        {
            Timeout = 45000 // Safe for deployment
        });

        // Additional wait to ensure form elements are fully rendered
        await Arguments.Page.WaitForTimeoutAsync(5000);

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