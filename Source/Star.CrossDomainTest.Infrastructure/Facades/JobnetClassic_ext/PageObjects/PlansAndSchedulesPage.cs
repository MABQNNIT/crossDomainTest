using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Facades.JobnetClassic_ext.PageObjects;

public class PlansAndSchedulesPage : JobnetClassicPageObjectBase<PlansAndSchedulesPage>
{
    private readonly ILocator _registrationLink;

    // Extended timeouts for slow deployment environments
    private const int ELEMENT_TIMEOUT_MS = 30000; // 30 seconds for element visibility
    private const int NAVIGATION_TIMEOUT_MS = 60000; // 60 seconds for navigation

    public PlansAndSchedulesPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _registrationLink = Arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Til- og afmelding" });
    }

    public Task<RegistrationSelectionPage> NavigateToRegistrationSelection()
    {
        return Execute(async arguments =>
        {
            // Wait for the registration link to be visible and ready
            await _registrationLink.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = ELEMENT_TIMEOUT_MS
            });

            // Click the registration link
            await _registrationLink.ClickAsync();

            // Wait for navigation to complete
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new PageWaitForLoadStateOptions
            {
                Timeout = NAVIGATION_TIMEOUT_MS
            });

            return new RegistrationSelectionPage(arguments);
        });
    }
}