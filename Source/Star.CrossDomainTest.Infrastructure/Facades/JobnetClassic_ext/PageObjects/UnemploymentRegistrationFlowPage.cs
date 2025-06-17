using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobnetClassic_ext.PageObjects;

public class UnemploymentRegistrationFlowPage : JobnetClassicPageObjectBase<UnemploymentRegistrationFlowPage>
{
    private readonly ILocator _nextButton;
    private readonly ILocator _saveButton;
    private readonly ILocator _fullUnemploymentRadio;
    private readonly ILocator _partialUnemploymentRadio;
    private readonly ILocator _socialSecurityBenefitRadio;
    private readonly ILocator _noBenefitRadio;

    public UnemploymentRegistrationFlowPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _nextButton = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Næste" });
        _saveButton = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Gem" });

        // Radio buttons for benefit type (first step)
        _socialSecurityBenefitRadio = Arguments.Page.Locator("#BenefitType_2"); // Kontanthjælp option
        _noBenefitRadio = Arguments.Page.Locator("#BenefitType_6"); // No benefit option

        // Radio buttons for unemployment level (second step)
        _fullUnemploymentRadio = Arguments.Page.Locator("#Level_1"); // Fuldt ledig
        _partialUnemploymentRadio = Arguments.Page.Locator("#Level_2"); // Delvist ledig
    }

    /// <summary>
    /// Step 1: Select benefit type and proceed to next step
    /// </summary>
    public async Task<UnemploymentRegistrationFlowPage> SelectBenefitTypeAndContinue(bool seekSocialSecurityBenefit = true)
    {
        if (seekSocialSecurityBenefit)
        {
            await _socialSecurityBenefitRadio.ClickAsync();
            await Console.Out.WriteLineAsync("Selected: Jeg søger om kontanthjælp, uddannelseshjælp, selvforsørgelses- og hjemrejseydelse eller overgangsydelse");
        }
        else
        {
            await _noBenefitRadio.ClickAsync();
            await Console.Out.WriteLineAsync("Selected: Jeg melder mig ledig uden at søge om en ydelse");
        }

        await _nextButton.ClickAsync();
        await Task.Delay(2000);

        return this;
    }

    /// <summary>
    /// Step 2: Select unemployment level and proceed to next step
    /// </summary>
    public async Task<UnemploymentRegistrationFlowPage> SelectUnemploymentLevelAndContinue(bool fullyUnemployed = true)
    {
        if (fullyUnemployed)
        {
            await _fullUnemploymentRadio.ClickAsync();
            await Console.Out.WriteLineAsync("Selected: Jeg er fuldt ledig");
        }
        else
        {
            await _partialUnemploymentRadio.ClickAsync();
            await Console.Out.WriteLineAsync("Selected: Jeg er delvist ledig");
        }

        await _nextButton.ClickAsync();
        await Task.Delay(2000);

        return this;
    }

    /// <summary>
    /// Final step: Save/submit the registration
    /// </summary>
    public Task<UnemploymentRegistrationReceiptPage> SaveRegistration()
    {
        return Execute(async arguments =>
        {
            await _saveButton.ClickAsync();
            await Task.Delay(3000); // Wait for processing
            return new UnemploymentRegistrationReceiptPage(arguments);
        });
    }
}