using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobnetClassic_ext.PageObjects;

public class UnemploymentDeregistrationFlowPage : JobnetClassicPageObjectBase<UnemploymentDeregistrationFlowPage>
{
    private readonly ILocator _deregisterButton;
    private readonly ILocator _foundJobRadio;
    private readonly ILocator _dateInput;
    private readonly ILocator _todayDatePicker;

    public UnemploymentDeregistrationFlowPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _deregisterButton = Arguments.Page.Locator("#btnSubmit"); // "Afmeld mig" button
        _foundJobRadio = Arguments.Page.Locator("#removalCauseType1"); // Found full-time job
        _dateInput = Arguments.Page.Locator("#StartDate"); // Date input field
        _todayDatePicker = Arguments.Page.Locator(".ui-datepicker-current-day a"); // Today's date in picker
    }

    public async Task<UnemploymentDeregistrationFlowPage> SelectDeregistrationReasonAndDate(string reason = "job")
    {
        // Ensure the radio button is selected (might already be selected from NavigateToDeregistration)
        if (!await _foundJobRadio.IsCheckedAsync())
        {
            await _foundJobRadio.ClickAsync();
            Console.Out.WriteLine("Selected: Jeg har fået arbejde på fuld tid i mindst 14 dage");
        }

        // Set today's date
        await SetTodaysDate();

        await Task.Delay(1000);
        return this;
    }

    private async Task SetTodaysDate()
    {
        try
        {
            // First try clicking today in the date picker (most reliable)
            await _todayDatePicker.ClickAsync();
            Console.Out.WriteLine("Selected today's date from date picker");
        }
        catch (Exception)
        {
            // Fallback: try filling the input field directly
            try
            {
                string todayDate = DateTime.Today.ToString("dd-MM-yyyy");
                await _dateInput.FillAsync(todayDate);
                await _dateInput.PressAsync("Tab"); // Trigger validation
                Console.Out.WriteLine($"Set date directly: {todayDate}");
            }
            catch (Exception ex)
            {
                Console.Out.WriteLine($"Could not set date: {ex.Message}");
                throw; // Re-throw since date is required
            }
        }
    }

    public Task<UnemploymentDeregistrationReceiptPage> CompleteDeregistration()
    {
        return Execute(async arguments =>
        {
            // Wait for any validation to complete
            await Task.Delay(500);

            // Ensure button is enabled before clicking
            await _deregisterButton.WaitForAsync(new() { State = WaitForSelectorState.Visible });

            await _deregisterButton.ClickAsync();
            Console.Out.WriteLine("Clicked 'Afmeld mig' button");

            await Task.Delay(3000);
            return new UnemploymentDeregistrationReceiptPage(arguments);
        });
    }
}