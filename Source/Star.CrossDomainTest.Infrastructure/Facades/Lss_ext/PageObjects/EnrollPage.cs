using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Ui;
using Star.VisiteringOgStatus.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;

public class EnrollPage : LssPageObjectBase<EnrollPage>
{
    private readonly ILocator _visCvLink;
    private readonly ILocator _jobcenterTilknytningLink;

    public EnrollPage(UiTestArguments arguments) : base(arguments)
    {
        _visCvLink = Arguments.Page.GetByText("Vis CV");
        _jobcenterTilknytningLink = Arguments.Page.GetByText("Redigér jobcentertilknytning");
    }

    public Task<CvPage> VisCv()
    {
        return Execute(async arguments =>
        {
            await _visCvLink.ClickAsync();
            return new CvPage(arguments);
        });
    }

    public Task<StatusPage> EnrollWithUnemploymentDegree(ClientCategoryTypeCodeList clientCategory, int unemploymentDegree)
    {
        return Execute(async arguments =>
        {
            try
            {
                await arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new()
                {
                    Timeout = 5000 // Extended timeout for slow pipeline environments
                });

                // Fill out the enrollment form
                await arguments.Page.GetById("clientCategoryChoice").SelectOptionAsync(new SelectOptionValue { Value = ((int)clientCategory).ToString() });
                await arguments.Page.GetById("unemploymentStatusChoice").SelectOptionAsync(new SelectOptionValue { Value = unemploymentDegree.ToString() });
                await arguments.Page.GetByRole(AriaRole.Cell, new() { Name = "Tilmelding Personoplysninger" }).Locator("a").ClickAsync();
                await arguments.Page.Locator("#jobDesignations_chosen").GetByText("Account manager", new() { Exact = true }).ClickAsync();
                await arguments.Page.GetById("enrollmentDate").FillAsync(DateTime.Today.ToString("dd-MM-yyyy"));

                // Submit the enrollment
                await arguments.Page.GetByRole(AriaRole.Button, new() { Name = "OK" }).ClickAsync();

                // Wait for the enrollment to process with extended timeout for pipeline environments

                // Extended wait to ensure backend processing is complete in slow pipeline environments
                await arguments.Page.WaitForTimeoutAsync(5000);

                // Handle post-enrollment navigation robustly
                // After enrollment, LSS may redirect us to different pages (/home, confirmation, etc.)
                Console.WriteLine($"📍 Post-enrollment: Current URL is {arguments.Page.Url}");

                // Handle different post-enrollment scenarios
                if (arguments.Page.Url.Contains("/home"))
                {
                    Console.WriteLine("🏠 Detected redirect to /home - Status link should be in navigation");

                    // On home page, Status link is in the main navigation
                    var statusLink = arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Status" });

                    // Wait for the page to be fully loaded before looking for Status link
                    await arguments.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded, new()
                    {
                        Timeout = 45000
                    });

                    // Wait for Status link to be available
                    await statusLink.WaitForAsync(new LocatorWaitForOptions
                    {
                        State = WaitForSelectorState.Visible,
                        Timeout = 45000
                    });

                    // Click Status to navigate to status page
                    await statusLink.ClickAsync();

                    // Wait for navigation to complete
                    await arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new()
                    {
                        Timeout = 45000
                    });
                }
                else
                {
                    Console.WriteLine("📄 On different page - using standard Status navigation");

                    // Try standard Status link approach
                    const int maxRetries = 3;
                    Exception? lastException = null;

                    for (int attempt = 1; attempt <= maxRetries; attempt++)
                    {
                        try
                        {
                            var statusLink = arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Status" });
                            await statusLink.WaitForAsync(new LocatorWaitForOptions
                            {
                                State = WaitForSelectorState.Visible,
                                Timeout = 30000
                            });

                            await statusLink.ClickAsync();
                            await arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new()
                            {
                                Timeout = 45000
                            });

                            break; // Success
                        }
                        catch (Exception ex)
                        {
                            lastException = ex;
                            Console.WriteLine($"Status navigation attempt {attempt}/{maxRetries} failed: {ex.Message}");

                            if (attempt < maxRetries)
                            {
                                await arguments.Page.WaitForTimeoutAsync(2000 * attempt);
                            }
                        }
                    }

                    if (lastException != null)
                    {
                        throw new Exception($"Failed to navigate to Status page after {maxRetries} attempts. " +
                            $"Current URL: {arguments.Page.Url}. Last error: {lastException.Message}", lastException);
                    }
                }

                return new StatusPage(arguments);
            }
            catch (TimeoutException ex)
            {
                throw new Exception($"EnrollWithUnemploymentDegree failed due to timeout. " +
                    $"This often indicates slow deployment environment. " +
                    $"Error details: {ex.Message}. Current URL: {arguments.Page.Url}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"EnrollWithUnemploymentDegree failed: {ex.Message}. Current URL: {arguments.Page.Url}", ex);
            }
        });
    }

    public Task<JobcenterTilknytningPage> RedigerJobcentertilknytning()
    {
        return Execute(async arguments =>
        {
            await _jobcenterTilknytningLink.ClickAsync();
            return new JobcenterTilknytningPage(arguments);
        });
    }

    public Task<StatusPage> Enroll(ClientCategoryTypeCodeList clientCategory)
    {
        return Execute(async arguments =>
        {
            await arguments.Page.GetById("clientCategoryChoice").SelectOptionAsync(new SelectOptionValue { Value = ((int)clientCategory).ToString() });
            await arguments.Page.GetById("unemploymentStatusChoice").SelectOptionAsync(new SelectOptionValue { Value = "4" });
            await arguments.Page.GetById("enrollmentDate").FillAsync(DateTime.Today.ToString("dd-MM-yyyy"));

            await arguments.Page.GetByRole(AriaRole.Button).First.ClickAsync();

            return new StatusPage(arguments);
        });
    }
}