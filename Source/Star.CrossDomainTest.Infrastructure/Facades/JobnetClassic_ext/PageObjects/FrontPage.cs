using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobnetClassic_ext.PageObjects;

public class FrontPage : JobnetClassicPageObjectBase<FrontPage>
{
    private readonly ILocator _availablePositionsCount;
    private readonly ILocator _newAvailablePositionsCount;
    private readonly ILocator _mitIdLoginLink;
    private readonly ILocator _usernamePasswordLoginLink;

    public FrontPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _availablePositionsCount = Arguments.Page.Locator("#NoAvailablePositions strong");
        _newAvailablePositionsCount = Arguments.Page.Locator("#NoNewAvailablePositions strong");
        _mitIdLoginLink = Arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Log ind med MitID" });
        _usernamePasswordLoginLink = Arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Har du ikke MitID? Gå til log ind med brugerkoder" });
    }

    /// <summary>
    /// Checks that the number of available positions (ledige stillinger) is greater than 0
    /// This indirectly verifies that Ankiro job has run successfully
    /// ENTERPRISE VERSION: Includes retry logic and robust error handling for slow pipeline environments
    /// </summary>
    public async Task<int> GetAvailablePositionsCount()
    {
        const int maxRetries = 3;
        Exception? lastException = null;

        for (int attempt = 1; attempt <= maxRetries; attempt++)
        {
            try
            {
                // ENTERPRISE FIX: Wait for element to be available with extended timeout
                await _availablePositionsCount.WaitForAsync(new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 45000 // Extended timeout for pipeline environments
                });

                // Get the text content of the available positions count
                string? countText = await _availablePositionsCount.TextContentAsync();

                if (string.IsNullOrWhiteSpace(countText))
                {
                    throw new Exception("Available positions element found but text content is empty");
                }

                // Remove any formatting (dots, commas) and parse to int
                string cleanCountText = countText.Replace(".", "").Replace(",", "").Trim();

                if (int.TryParse(cleanCountText, out int count))
                {
                    Console.WriteLine($"✅ Successfully retrieved available positions count: {count}");
                    return count;
                }
                else
                {
                    throw new Exception($"Could not parse available positions count: '{countText}' (cleaned: '{cleanCountText}')");
                }
            }
            catch (Exception ex)
            {
                lastException = ex;
                if (attempt < maxRetries)
                {
                    Console.WriteLine($"⚠️ Attempt {attempt} failed to get available positions count: {ex.Message}. Retrying in 2 seconds...");
                    await Arguments.Page.WaitForTimeoutAsync(2000);
                }
            }
        }

        Console.WriteLine($"❌ Failed to get available positions count after {maxRetries} attempts");
        throw new Exception($"Failed to get available positions count after {maxRetries} attempts. Last error: {lastException?.Message}", lastException);
    }

    /// <summary>
    /// Verifies that there are available job positions (> 0) indicating Ankiro job ran successfully
    /// </summary>
    public async Task VerifyAnkiroJobStatus()
    {
        int availablePositions = await GetAvailablePositionsCount();

        if (availablePositions <= 0)
        {
            // TODO: Add reference to vejledning (guidance) if Ankiro fails and shows job count as #
            throw new Exception($"Ankiro job appears to have failed. Available positions count: {availablePositions}. " +
                              "Expected count > 0. TODO: Follow vejledning for when Ankiro fails.");
        }
    }

    /// <summary>
    /// Gets the count of new available positions since yesterday
    /// </summary>
    public async Task<int> GetNewAvailablePositionsCount()
    {
        try
        {
            string? countText = await _newAvailablePositionsCount.TextContentAsync();

            if (string.IsNullOrWhiteSpace(countText))
            {
                throw new Exception("Could not find new available positions count on front page");
            }

            string cleanCountText = countText.Replace(".", "").Replace(",", "").Trim();

            if (int.TryParse(cleanCountText, out int count))
            {
                return count;
            }
            else
            {
                throw new Exception($"Could not parse new available positions count: '{countText}' (cleaned: '{cleanCountText}')");
            }
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public Task<LoginPage> NavigateToUsernamePasswordLogin()
    {
        return Execute(async arguments =>
        {
            // ENTERPRISE FIX: Wait for login link to be available and clickable
            await _usernamePasswordLoginLink.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = 45000 // Extended timeout for pipeline environments
            });

            Console.WriteLine("🔗 Clicking username/password login link...");
            await _usernamePasswordLoginLink.ClickAsync();

            // Wait for navigation to complete and page to be ready
            // Extended timeout for slow deployment environments
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new PageWaitForLoadStateOptions { Timeout = 60000 });

            // ENTERPRISE FIX: Verify we're actually on the login page by waiting for username field
            try
            {
                await Arguments.Page.GetByRole(AriaRole.Textbox, new() { Name = "Indtast brugernavn" })
                    .WaitForAsync(new LocatorWaitForOptions
                    {
                        State = WaitForSelectorState.Visible,
                        Timeout = 30000
                    });
                Console.WriteLine("✅ Successfully navigated to login page");
            }
            catch (Exception)
            {
                throw new Exception("Failed to navigate to login page - username field not found");
            }

            return new LoginPage(arguments);
        });
    }
}