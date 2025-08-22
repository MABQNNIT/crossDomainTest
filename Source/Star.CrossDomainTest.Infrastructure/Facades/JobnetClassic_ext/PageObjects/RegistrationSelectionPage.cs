using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Facades.JobnetClassic_ext.PageObjects;
public class RegistrationSelectionPage : JobnetClassicPageObjectBase<RegistrationSelectionPage>
{
    private readonly ILocator _registerUnemployedLink;
    private readonly ILocator _workRadioButton;
    // Extended timeouts for slow deployment environments
    private const int ELEMENT_TIMEOUT_MS = 30000; // 30 seconds for element visibility
    private const int NAVIGATION_TIMEOUT_MS = 60000; // 60 seconds for navigation
    public RegistrationSelectionPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        // Use the ID selector for the "Meld dig ledig" link
        _registerUnemployedLink = Arguments.Page.Locator("#TilmeldingLink");
        // Initialize the work radio button locator
        _workRadioButton = Arguments.Page.Locator("#removalCauseType1");
    }
    public async Task<bool> IsRegistrationAvailable()
    {
        try
        {
            await _registerUnemployedLink.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = 15000 // Increased from 5000 for better pipeline reliability
            });
            return true;
        }
        catch (TimeoutException)
        {
            return false;
        }
    }
    public Task<UnemploymentRegistrationFlowPage> NavigateToRegistration()
    {
        return Execute(async arguments =>
        {
            // Wait for the registration link to be visible and ready
            await _registerUnemployedLink.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = ELEMENT_TIMEOUT_MS
            });
            // Click the registration link
            await _registerUnemployedLink.ClickAsync();
            // Wait for navigation to complete
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new PageWaitForLoadStateOptions
            {
                Timeout = NAVIGATION_TIMEOUT_MS
            });
            // Wait for a specific element on the UnemploymentRegistrationFlowPage to ensure it's loaded
            // For example, wait for the benefit type radio buttons
            try
            {
                await Arguments.Page.GetByRole(AriaRole.Radio, new() { Name = "Kontanthjælp" })
                    .WaitForAsync(new LocatorWaitForOptions
                    {
                        State = WaitForSelectorState.Visible,
                        Timeout = ELEMENT_TIMEOUT_MS
                    });
            }
            catch (TimeoutException)
            {
                // Log but continue if the expected element doesn't appear
                await Console.Out.WriteLineAsync("Registration flow page loaded but benefit type radio not immediately visible");
            }
            return new UnemploymentRegistrationFlowPage(arguments);
        });
    }
    public Task<UnemploymentDeregistrationFlowPage> NavigateToDeregistration()
    {
        return Execute(async arguments =>
        {
            // Wait for the work radio button to be visible and ready
            await _workRadioButton.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = ELEMENT_TIMEOUT_MS
            });
            // Click the work radio button
            await _workRadioButton.ClickAsync();
            // Wait for any dynamic content to load after radio button selection
            // Radio buttons often trigger JavaScript that updates the page
            await Arguments.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
            // Additional wait to ensure any JavaScript-triggered changes are complete
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new PageWaitForLoadStateOptions
            {
                Timeout = NAVIGATION_TIMEOUT_MS
            });
            // Optionally wait for a specific element on the deregistration page
            // to ensure the form is ready
            try
            {
                // Wait for any element that indicates the deregistration form is ready
                // You might need to adjust this selector based on actual page elements
                await Arguments.Page.Locator("input[type='date']")
                    .First
                    .WaitForAsync(new LocatorWaitForOptions
                    {
                        State = WaitForSelectorState.Visible,
                        Timeout = ELEMENT_TIMEOUT_MS
                    });
            }
            catch (TimeoutException)
            {
                // Log but continue if the expected element doesn't appear
                await Console.Out.WriteLineAsync("Deregistration form loaded but date input not immediately visible");
            }
            return new UnemploymentDeregistrationFlowPage(arguments);
        });
    }
}