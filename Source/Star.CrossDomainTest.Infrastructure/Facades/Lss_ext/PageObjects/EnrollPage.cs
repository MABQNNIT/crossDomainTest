using Microsoft.Playwright;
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
                // Fill out the enrollment form
                await arguments.Page.GetById("clientCategoryChoice").SelectOptionAsync(new SelectOptionValue { Value = ((int)clientCategory).ToString() });
                await arguments.Page.GetById("unemploymentStatusChoice").SelectOptionAsync(new SelectOptionValue { Value = unemploymentDegree.ToString() });
                await arguments.Page.GetById("enrollmentDate").FillAsync(DateTime.Today.ToString("dd-MM-yyyy"));

                // Submit the enrollment
                await arguments.Page.GetByRole(AriaRole.Button, new() { Name = "OK" }).ClickAsync();

                // Wait for the enrollment to process with extended timeout for pipeline environments
                await arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new()
                {
                    Timeout = 90000 // Extended timeout for slow pipeline environments
                });

                // Extended wait to ensure backend processing is complete in slow pipeline environments
                await arguments.Page.WaitForTimeoutAsync(5000);

                // After enrollment submission, we need to explicitly navigate to Status page
                // because we might be on a confirmation page or intermediate page
                const int maxRetries = 3;
                Exception? lastException = null;

                for (int attempt = 1; attempt <= maxRetries; attempt++)
                {
                    try
                    {
                        // Wait for Status link to be available with extended timeout
                        var statusLink = arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Status" });
                        await statusLink.WaitForAsync(new LocatorWaitForOptions
                        {
                            State = WaitForSelectorState.Visible,
                            Timeout = 90000 // Extended timeout for slow pipeline environments
                        });

                        // Click the Status link to navigate to status page
                        await statusLink.ClickAsync();

                        // Wait for navigation to complete
                        await arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new()
                        {
                            Timeout = 90000 // Extended timeout for slow pipeline environments
                        });

                        // Additional wait to ensure page is fully rendered
                        await arguments.Page.WaitForTimeoutAsync(3000);

                        break; // Success - exit retry loop
                    }
                    catch (Exception ex)
                    {
                        lastException = ex;
                        Console.WriteLine($"EnrollWithUnemploymentDegree Status navigation attempt {attempt}/{maxRetries} failed: {ex.Message}");
                        
                        if (attempt < maxRetries)
                        {
                            // Wait before retry with exponential backoff
                            await arguments.Page.WaitForTimeoutAsync(3000 * attempt);
                        }
                    }
                }

                if (lastException != null)
                {
                    throw new Exception($"Failed to navigate to Status page after enrollment after {maxRetries} attempts. " +
                        $"Current URL: {arguments.Page.Url}. Last error: {lastException.Message}", lastException);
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