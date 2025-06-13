using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Facades.JobnetClassic_ext.PageObjects;

public class PlansAndSchedulesPage : JobnetClassicPageObjectBase<PlansAndSchedulesPage>
{
    private readonly ILocator _registrationLink;

    public PlansAndSchedulesPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _registrationLink = Arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Til- og afmelding" });
    }

    // This should return RegistrationSelectionPage, not UnemploymentRegistrationFlowPage
    public Task<RegistrationSelectionPage> NavigateToRegistrationSelection()
    {
        return Execute(async arguments =>
        {
            await _registrationLink.ClickAsync();
            await Task.Delay(2000);
            return new RegistrationSelectionPage(arguments);
        });
    }
}