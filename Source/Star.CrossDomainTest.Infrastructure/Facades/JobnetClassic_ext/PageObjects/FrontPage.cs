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
    /// </summary>
    public async Task<int> GetAvailablePositionsCount()
    {
        try
        {
            // Get the text content of the available positions count
            string? countText = await _availablePositionsCount.TextContentAsync();

            if (string.IsNullOrWhiteSpace(countText))
            {
                throw new Exception("Could not find available positions count on front page");
            }

            // Remove any formatting (dots, commas) and parse to int
            string cleanCountText = countText.Replace(".", "").Replace(",", "").Trim();

            if (int.TryParse(cleanCountText, out int count))
            {
                return count;
            }
            else
            {
                throw new Exception($"Could not parse available positions count: '{countText}' (cleaned: '{cleanCountText}')");
            }
        }
        catch (Exception ex)
        {
            await Console.Out.WriteLineAsync($"Error getting available positions count: {ex.Message}");
            throw;
        }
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
            await _usernamePasswordLoginLink.ClickAsync();

            // Wait for navigation to complete and page to be ready
            // Extended timeout for slow deployment environments
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new PageWaitForLoadStateOptions { Timeout = 60000 });

            return new LoginPage(arguments);
        });
    }
}