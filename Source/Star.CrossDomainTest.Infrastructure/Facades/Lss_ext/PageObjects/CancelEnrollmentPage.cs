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
            try
            {
                var removalDateField = arguments.Page.Locator("#removalDate");
                await removalDateField.WaitForAsync(new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 60000 // Extended timeout for slow pipeline environments
                });

                // Additional wait to ensure field is interactable
                await arguments.Page.WaitForTimeoutAsync(2000);

                // Set removal date to today with retry logic
                var dateString = DateTime.Today.ToString("dd-MM-yyyy");
                await removalDateField.FillAsync(dateString);

                // Verify the date was actually set
                var fieldValue = await removalDateField.InputValueAsync();
                if (fieldValue != dateString)
                {
                    // Retry once if the value wasn't set properly
                    await arguments.Page.WaitForTimeoutAsync(1000);
                    await removalDateField.ClearAsync();
                    await removalDateField.FillAsync(dateString);
                }

                var removalCauseField = arguments.Page.Locator("#removalCause");
                await removalCauseField.WaitForAsync(new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 30000
                });

                // Set removal reason with error handling
                await removalCauseField.SelectOptionAsync(new SelectOptionValue { Value = removalReason.ToString() });

                // Wait for form to be ready for submission
                await arguments.Page.WaitForTimeoutAsync(1000);

                // Wait for OK button
                var okButton = arguments.Page.GetByRole(AriaRole.Button, new() { Name = "OK" });
                await okButton.WaitForAsync(new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 30000
                });

                // Submit the cancellation
                await okButton.ClickAsync();

                // Wait for the cancellation to process with extended timeout for pipeline environments
                await arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new()
                {
                    Timeout = 90000 // Extended timeout for slow pipeline environments
                });

                // Additional wait to ensure backend processing is complete
                // This addresses the race condition where UI updates before backend processing finishes
                await arguments.Page.WaitForTimeoutAsync(5000);

                return new StatusPage(arguments);
            }
            catch (TimeoutException ex)
            {
                throw new Exception($"CancelEnrollment failed due to timeout. This often indicates slow deployment environment. " +
                    $"Error details: {ex.Message}. " +
                    $"Current URL: {arguments.Page.Url}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"CancelEnrollment failed: {ex.Message}. Current URL: {arguments.Page.Url}", ex);
            }
        });
    }
}