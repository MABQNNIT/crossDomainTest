using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Facades.JobnetClassic_ext.PageObjects;

public class RegistrationSelectionPage : JobnetClassicPageObjectBase<RegistrationSelectionPage>
{
    private readonly ILocator _registerUnemployedLink;

    public RegistrationSelectionPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        // Use the ID selector for the "Meld dig ledig" link
        _registerUnemployedLink = Arguments.Page.Locator("#TilmeldingLink");
    }

    public Task<UnemploymentRegistrationFlowPage> NavigateToRegistration()
    {
        return Execute(async arguments =>
        {
            await _registerUnemployedLink.ClickAsync();
            await Task.Delay(2000);
            return new UnemploymentRegistrationFlowPage(arguments);
        });
    }

    public Task<UnemploymentDeregistrationFlowPage> NavigateToDeregistration()
    {
        return Execute(async arguments =>
        {
            var workRadioButton = Arguments.Page.Locator("#removalCauseType1");
            await workRadioButton.ClickAsync();

            await Task.Delay(500);

            return new UnemploymentDeregistrationFlowPage(arguments);
        });
    }
}