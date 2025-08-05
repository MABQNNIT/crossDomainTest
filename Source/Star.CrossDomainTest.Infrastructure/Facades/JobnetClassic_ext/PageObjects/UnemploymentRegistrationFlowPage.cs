using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobnetClassic_ext.PageObjects;

public class UnemploymentRegistrationFlowPage : JobnetClassicPageObjectBase<UnemploymentRegistrationFlowPage>
{
    private readonly ILocator _unemploymentBenefitRadio; // Dagpenge
    private readonly ILocator _socialSecurityBenefitRadio; // Kontanthjælp, etc.
    private readonly ILocator _noBenefitRadio; // No benefit
    private readonly ILocator _nextButton; // Næste button
    private readonly ILocator _fullUnemploymentRadio; // Fully unemployed
    private readonly ILocator _partialUnemploymentRadio; // Partially unemployed
    private readonly ILocator _saveButton; // Save registration button

    public UnemploymentRegistrationFlowPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _unemploymentBenefitRadio = Arguments.Page.Locator("#BenefitType_1"); // Jeg søger om dagpenge
        _socialSecurityBenefitRadio = Arguments.Page.Locator("#BenefitType_3"); // Jeg søger om kontanthjælp
        _noBenefitRadio = Arguments.Page.Locator("#BenefitType_6"); // Uden ydelse
        _nextButton = Arguments.Page.Locator("#DirectionNext"); // Næste button
        _fullUnemploymentRadio = Arguments.Page.Locator("input[name='Level'][value='Full']"); // Fully unemployed
        _partialUnemploymentRadio = Arguments.Page.Locator("input[name='Level'][value='Partial']"); // Partially unemployed
        _saveButton = Arguments.Page.Locator("#DirectionNext"); // Corrected selector for "Gem"
    }

    public async Task<UnemploymentRegistrationFlowPage> SelectUnemploymentLevelAndContinue(bool fullyUnemployed = true)
    {
        try
        {
            // Wait for the unemployment level form to load
            await _fullUnemploymentRadio.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = 10000 });

            // Select full or partial unemployment
            if (fullyUnemployed)
            {
                await _fullUnemploymentRadio.CheckAsync();
            }
            else
            {
                await _partialUnemploymentRadio.CheckAsync();
            }

            // Click Next button
            await _nextButton.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = 5000 });
            await _nextButton.ClickAsync();

            await Task.Delay(2000);
            return this;
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<UnemploymentRegistrationFlowPage> SelectBenefitTypeAndContinue(bool seekSocialSecurityBenefit = false)
    {
        try
        {
            // Wait for the form to be visible
            await _nextButton.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = 10000 });

            // Select the appropriate radio button
            if (seekSocialSecurityBenefit)
            {
                await _socialSecurityBenefitRadio.CheckAsync();
            }
            else
            {
                await _unemploymentBenefitRadio.CheckAsync();
            }

            // Wait for the button to be enabled
            await _nextButton.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = 5000 });
            if (!await _nextButton.IsEnabledAsync())
            {
                throw new Exception("Next button is disabled, cannot proceed.");
            }

            // Click the Next button
            await _nextButton.ClickAsync();

            // Wait for navigation or page update
            await Task.Delay(2000);
            return this;
        }
        catch (Exception ex)
        {
            throw new Exception($"Exception: {ex.Message}");
        }
    }

    public Task<UnemploymentRegistrationReceiptPage> SaveRegistration()
    {
        return Execute(async arguments =>
        {
            try
            {
                // Wait for save button to be visible and enabled
                await _saveButton.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = 10000 });
                if (!await _saveButton.IsEnabledAsync())
                {
                    throw new Exception("Save button is disabled, cannot proceed.");
                }

                var responseTask = Arguments.Page.WaitForResponseAsync(response => response.Url.Contains("/CV/Citizen/Enrollment/Receipt") && response.Status == 200, new() { Timeout = 30000 });
                await _saveButton.ClickAsync();
                var response = await responseTask;

                await Task.Delay(3000);
                return new UnemploymentRegistrationReceiptPage(arguments);
            }
            catch (Exception ex)
            {
                throw new Exception($"Exception: {ex.Message}");
            }
        });
    }
}