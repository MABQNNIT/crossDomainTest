using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;

public class CancelEnrollmentPage : LssPageObjectBase<CancelEnrollmentPage>
{
    public CancelEnrollmentPage(UiTestArguments arguments) : base(arguments)
    {
    }

    public Task<StatusPage> CancelEnrollment(int removalReason = 1)
    {
        return Execute(async arguments =>
        {
            // Set removal date to today
            await arguments.Page.GetById("removalDate").FillAsync(DateTime.Today.ToString("dd-MM-yyyy"));

            // Set removal reason
            await arguments.Page.GetById("removalCause").SelectOptionAsync(new SelectOptionValue { Value = removalReason.ToString() });

            // Submit the cancellation
            await arguments.Page.GetByRole(AriaRole.Button, new() { Name = "OK" }).ClickAsync();

            // Wait for the cancellation to process and navigate back to status page
            await arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new()
            {
                Timeout = 45000 // Safe for deployment
            });

            // This addresses the race condition where UI updates before backend processing finishes
            await arguments.Page.WaitForTimeoutAsync(3000);

            return new StatusPage(arguments);
        });
    }
}