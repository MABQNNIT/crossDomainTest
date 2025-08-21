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
        const int maxRetries = 3;
        Exception? lastException = null;

        for (int attempt = 1; attempt <= maxRetries; attempt++)
        {
            try
            {
                Console.WriteLine($"🎯 Attempt {attempt}: Selecting unemployment level: {(fullyUnemployed ? "Full" : "Partial")}");
                
                // Wait for the unemployment level form to load with extended timeout
                await _fullUnemploymentRadio.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = 45000 });

                // Select full or partial unemployment with proper validation
                var selectedRadio = fullyUnemployed ? _fullUnemploymentRadio : _partialUnemploymentRadio;
                
                await selectedRadio.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = 30000 });
                await selectedRadio.CheckAsync();

                // Verify the selection was made
                bool isChecked = await selectedRadio.IsCheckedAsync();
                if (!isChecked)
                {
                    throw new Exception($"Failed to select {(fullyUnemployed ? "full" : "partial")} unemployment radio button");
                }

                Console.WriteLine("✅ Unemployment level selected successfully");

                // Wait for Next button to be available and enabled
                await _nextButton.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = 30000 });
                
                // Wait for button to be enabled with retry logic
                int enabledWaitCount = 0;
                while (!await _nextButton.IsEnabledAsync() && enabledWaitCount < 10)
                {
                    await Arguments.Page.WaitForTimeoutAsync(500);
                    enabledWaitCount++;
                }

                if (!await _nextButton.IsEnabledAsync())
                {
                    throw new Exception("Next button is disabled after unemployment level selection, cannot proceed");
                }

                Console.WriteLine("🔄 Clicking Next button...");
                await _nextButton.ClickAsync();

                // Wait for proper navigation completion instead of arbitrary Task.Delay
                await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 45000 });
                
                Console.WriteLine("✅ Successfully proceeded to next step");
                return this;
            }
            catch (Exception ex)
            {
                lastException = ex;
                if (attempt < maxRetries)
                {
                    Console.WriteLine($"⚠️ Attempt {attempt} failed: {ex.Message}. Retrying in 2 seconds...");
                    await Arguments.Page.WaitForTimeoutAsync(2000);
                }
            }
        }

        Console.WriteLine($"❌ Failed to select unemployment level and continue after {maxRetries} attempts");
        throw new Exception($"Failed to select unemployment level and continue after {maxRetries} attempts. Last error: {lastException?.Message}", lastException);
    }

    public async Task<UnemploymentRegistrationFlowPage> SelectBenefitTypeAndContinue(bool seekSocialSecurityBenefit = false)
    {
        const int maxRetries = 3;
        Exception? lastException = null;

        for (int attempt = 1; attempt <= maxRetries; attempt++)
        {
            try
            {
                Console.WriteLine($"🎯 Attempt {attempt}: Selecting benefit type: {(seekSocialSecurityBenefit ? "Social Security" : "Unemployment")}");
                
                // Wait for the form to be visible with extended timeout
                await _nextButton.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = 45000 });

                // Select the appropriate radio button with proper validation
                var selectedRadio = seekSocialSecurityBenefit ? _socialSecurityBenefitRadio : _unemploymentBenefitRadio;
                
                await selectedRadio.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = 30000 });
                await selectedRadio.CheckAsync();

                // Verify the selection was made
                bool isChecked = await selectedRadio.IsCheckedAsync();
                if (!isChecked)
                {
                    throw new Exception($"Failed to select radio button for {(seekSocialSecurityBenefit ? "social security" : "unemployment")} benefit");
                }

                Console.WriteLine("✅ Benefit type selected successfully");

                // Wait for the button to be enabled with extended timeout
                await _nextButton.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = 30000 });
                
                // Wait for button to be enabled with retry logic
                int enabledWaitCount = 0;
                while (!await _nextButton.IsEnabledAsync() && enabledWaitCount < 10)
                {
                    await Arguments.Page.WaitForTimeoutAsync(500);
                    enabledWaitCount++;
                }

                if (!await _nextButton.IsEnabledAsync())
                {
                    throw new Exception("Next button is disabled after selection, cannot proceed");
                }

                Console.WriteLine("🔄 Clicking Next button...");
                await _nextButton.ClickAsync();

                // Wait for proper navigation completion
                await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 45000 });
                
                Console.WriteLine("✅ Successfully proceeded to next step");
                return this;
            }
            catch (Exception ex)
            {
                lastException = ex;
                if (attempt < maxRetries)
                {
                    Console.WriteLine($"⚠️ Attempt {attempt} failed: {ex.Message}. Retrying in 2 seconds...");
                    await Arguments.Page.WaitForTimeoutAsync(2000);
                }
            }
        }

        Console.WriteLine($"❌ Failed to select benefit type and continue after {maxRetries} attempts");
        throw new Exception($"Failed to select benefit type and continue after {maxRetries} attempts. Last error: {lastException?.Message}", lastException);
    }

    public Task<UnemploymentRegistrationReceiptPage> SaveRegistration()
    {
        return Execute(async arguments =>
        {
            const int maxRetries = 3;
            Exception? lastException = null;

            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                try
                {
                    Console.WriteLine($"💾 Attempt {attempt}: Saving unemployment registration...");
                    
                    // Wait for save button to be visible and enabled with extended timeout
                    await _saveButton.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = 45000 });
                    
                    // Wait for button to be enabled with retry logic
                    int enabledWaitCount = 0;
                    while (!await _saveButton.IsEnabledAsync() && enabledWaitCount < 20)
                    {
                        await Arguments.Page.WaitForTimeoutAsync(500);
                        enabledWaitCount++;
                    }

                    if (!await _saveButton.IsEnabledAsync())
                    {
                        throw new Exception("Save button is disabled after waiting, cannot proceed");
                    }

                    // Set up response monitoring with extended timeout for slow environments
                    var responseTask = Arguments.Page.WaitForResponseAsync(response => 
                        response.Url.Contains("/CV/Citizen/Enrollment/Receipt") && response.Status == 200, 
                        new() { Timeout = 60000 }); // Extended timeout for pipeline

                    Console.WriteLine("🔄 Clicking Save button...");
                    await _saveButton.ClickAsync();
                    
                    Console.WriteLine("⏳ Waiting for enrollment receipt response...");
                    var response = await responseTask;

                    // Wait for page to fully load after save
                    await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 45000 });
                    
                    Console.WriteLine("✅ Registration saved successfully");
                    return new UnemploymentRegistrationReceiptPage(arguments);
                }
                catch (Exception ex)
                {
                    lastException = ex;
                    if (attempt < maxRetries)
                    {
                        Console.WriteLine($"⚠️ Attempt {attempt} failed to save registration: {ex.Message}. Retrying in 3 seconds...");
                        await Arguments.Page.WaitForTimeoutAsync(3000);
                    }
                }
            }

            Console.WriteLine($"❌ Failed to save registration after {maxRetries} attempts");
            throw new Exception($"Failed to save unemployment registration after {maxRetries} attempts. Last error: {lastException?.Message}", lastException);
        });
    }
}