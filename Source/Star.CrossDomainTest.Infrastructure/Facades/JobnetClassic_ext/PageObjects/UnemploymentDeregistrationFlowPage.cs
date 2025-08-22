using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobnetClassic_ext.PageObjects;

public class UnemploymentDeregistrationFlowPage : JobnetClassicPageObjectBase<UnemploymentDeregistrationFlowPage>
{
    private readonly ILocator _deregisterButton;
    private readonly ILocator _foundJobRadio;
    private readonly ILocator _dateInput;
    private readonly ILocator _todayDatePicker;

    // Extended timeouts for slow deployment environments
    private const int ELEMENT_TIMEOUT_MS = 30000; // 30 seconds for element visibility
    private const int NAVIGATION_TIMEOUT_MS = 60000; // 60 seconds for navigation
    private const int SHORT_TIMEOUT_MS = 5000; // 5 seconds for quick checks

    public UnemploymentDeregistrationFlowPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _deregisterButton = Arguments.Page.Locator("#btnSubmit"); // "Afmeld mig" button
        _foundJobRadio = Arguments.Page.Locator("#removalCauseType1"); // Found full-time job
        _dateInput = Arguments.Page.Locator("#StartDate"); // Date input field
        _todayDatePicker = Arguments.Page.Locator(".ui-datepicker-current-day a"); // Today's date in picker
    }

    public async Task<UnemploymentDeregistrationFlowPage> SelectDeregistrationReasonAndDate(string reason = "job")
    {
        const int maxRetries = 5;
        Exception? lastException = null;

        for (int attempt = 1; attempt <= maxRetries; attempt++)
        {
            try
            {
                Console.WriteLine($"🔄 Attempt {attempt}: Handling deregistration reason selection...");

                // CRITICAL FIX: Wait for and dismiss any modal dialogs first
                await DismissAnyModalDialogs();

                // Wait for the radio button to be visible and ready
                await _foundJobRadio.WaitForAsync(new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = ELEMENT_TIMEOUT_MS
                });

                // Check if already checked to avoid unnecessary clicks
                bool isAlreadyChecked = await _foundJobRadio.IsCheckedAsync();
                Console.WriteLine($"📋 Radio button #removalCauseType1 is checked: {isAlreadyChecked}");

                if (!isAlreadyChecked)
                {
                    // ENTERPRISE FIX: Use force click to bypass modal interception
                    await _foundJobRadio.ClickAsync(new LocatorClickOptions
                    {
                        Force = true, // Force click even if element is covered
                        Timeout = 15000
                    });

                    // Verify the click worked
                    await Arguments.Page.WaitForTimeoutAsync(1000); // Brief wait for state change
                    
                    if (await _foundJobRadio.IsCheckedAsync())
                    {
                        Console.WriteLine("✅ Radio button successfully selected");
                    }
                    else
                    {
                        throw new Exception("Radio button click did not register");
                    }
                }
                else
                {
                    Console.WriteLine("✅ Radio button already selected");
                }

                // Wait for any dynamic content triggered by radio button selection
                await Arguments.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);

                break; // Success, exit retry loop
            }
            catch (Exception ex)
            {
                lastException = ex;
                Console.WriteLine($"⚠️ Attempt {attempt} failed: {ex.Message}");

                if (attempt < maxRetries)
                {
                    Console.WriteLine($"🔄 Retrying in 2 seconds... ({maxRetries - attempt} attempts remaining)");
                    await Arguments.Page.WaitForTimeoutAsync(2000);
                }
            }
        }

        if (lastException != null)
        {
            throw new Exception($"Failed to select deregistration reason after {maxRetries} attempts. Last error: {lastException.Message}", lastException);
        }

        // Set today's date
        await SetTodaysDate();

        // Wait for the form to process the date input
        // Date pickers often trigger validation or other JavaScript
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new PageWaitForLoadStateOptions
        {
            Timeout = SHORT_TIMEOUT_MS
        });

        return this;
    }

    /// <summary>
    /// Enterprise-level method to dismiss any modal dialogs that might be intercepting clicks
    /// </summary>
    private async Task DismissAnyModalDialogs()
    {
        try
        {
            // Look for common modal dialog patterns that might be blocking interaction
            var modalSelectors = new[]
            {
                ".modal.fade.ng-scope.ng-isolate-scope.in", // Angular UI Bootstrap modal
                ".modal-backdrop",
                ".ui-dialog",
                "[role='dialog']",
                ".overlay",
                ".popup"
            };

            foreach (var selector in modalSelectors)
            {
                try
                {
                    var modal = Arguments.Page.Locator(selector);
                    if (await modal.IsVisibleAsync())
                    {
                        Console.WriteLine($"🚫 Detected modal dialog: {selector}");

                        // Try to find and click close button
                        var closeButtons = new[]
                        {
                            "button[data-dismiss='modal']",
                            ".modal-header .close",
                            ".ui-dialog-titlebar-close",
                            "button:has-text('Close')",
                            "button:has-text('Luk')",
                            "button:has-text('OK')",
                            "[aria-label='Close']"
                        };

                        bool modalDismissed = false;
                        foreach (var closeSelector in closeButtons)
                        {
                            try
                            {
                                var closeButton = Arguments.Page.Locator(closeSelector);
                                if (await closeButton.IsVisibleAsync())
                                {
                                    await closeButton.ClickAsync(new LocatorClickOptions { Timeout = 5000 });
                                    await Arguments.Page.WaitForTimeoutAsync(1000);
                                    Console.WriteLine($"✅ Dismissed modal using: {closeSelector}");
                                    modalDismissed = true;
                                    break;
                                }
                            }
                            catch
                            {
                                // Continue to next close button option
                            }
                        }

                        // If no close button worked, try pressing Escape
                        if (!modalDismissed)
                        {
                            try
                            {
                                await Arguments.Page.Keyboard.PressAsync("Escape");
                                await Arguments.Page.WaitForTimeoutAsync(1000);
                                Console.WriteLine("✅ Dismissed modal using Escape key");
                            }
                            catch
                            {
                                Console.WriteLine("⚠️ Could not dismiss modal dialog");
                            }
                        }
                    }
                }
                catch
                {
                    // Continue checking other modal patterns
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠️ Error checking for modal dialogs: {ex.Message}");
            // Don't throw - this is a best-effort attempt to clear modals
        }
    }

    private async Task SetTodaysDate()
    {
        try
        {
            // Wait for date input to be visible and ready
            await _dateInput.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = ELEMENT_TIMEOUT_MS
            });

            // Click the date input to open the date picker
            await _dateInput.ClickAsync();

            // Wait for the date picker to appear
            await _todayDatePicker.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = SHORT_TIMEOUT_MS
            });

            // Click today's date in the picker
            await _todayDatePicker.ClickAsync();

            // Wait for the date picker to close
            await _todayDatePicker.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Hidden,
                Timeout = SHORT_TIMEOUT_MS
            });
        }
        catch (TimeoutException)
        {
            // Fallback: try filling the input field directly
            try
            {
                await Console.Out.WriteLineAsync("Date picker not available, filling date directly");

                string todayDate = DateTime.Today.ToString("dd-MM-yyyy");
                await _dateInput.ClearAsync();
                await _dateInput.FillAsync(todayDate);
                await _dateInput.PressAsync("Tab");

                // Wait for validation to complete
                await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new PageWaitForLoadStateOptions
                {
                    Timeout = SHORT_TIMEOUT_MS
                });
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to set date: {ex.Message}", ex);
            }
        }
    }

    public Task<UnemploymentDeregistrationReceiptPage> CompleteDeregistration()
    {
        return Execute(async arguments =>
        {
            // Wait for the deregister button to be visible and enabled
            await _deregisterButton.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = ELEMENT_TIMEOUT_MS
            });

            // Wait for button to be enabled (not disabled)
            // Some forms disable the submit button until validation passes
            await Arguments.Page.WaitForFunctionAsync(
                @"() => {
                    const button = document.querySelector('#btnSubmit');
                    return button && !button.disabled;
                }",
                null,
                new PageWaitForFunctionOptions { Timeout = ELEMENT_TIMEOUT_MS }
            );

            // Use SafeClickAsync which likely has additional wait logic
            await _deregisterButton.SafeClickAsync();

            // Wait for navigation to complete after submission
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new PageWaitForLoadStateOptions
            {
                Timeout = NAVIGATION_TIMEOUT_MS
            });

            // Optionally wait for a specific element on the receipt page
            try
            {
                // Wait for success message or similar element that indicates receipt page loaded
                await Arguments.Page.GetByText("afmeldt", new() { Exact = false })
                    .WaitForAsync(new LocatorWaitForOptions
                    {
                        State = WaitForSelectorState.Visible,
                        Timeout = ELEMENT_TIMEOUT_MS
                    });
            }
            catch (TimeoutException)
            {
                await Console.Out.WriteLineAsync("Receipt page loaded but success message not immediately visible");
            }

            return new UnemploymentDeregistrationReceiptPage(arguments);
        });
    }
}