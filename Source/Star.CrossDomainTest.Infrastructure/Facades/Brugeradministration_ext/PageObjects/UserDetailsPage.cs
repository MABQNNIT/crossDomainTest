using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.UiTest;

namespace Star.CrossDomainTest.Infrastructure.Facades.Brugeradministration_ext.PageObjects;

public class UserDetailsPage : BrugeradministrationPageObjectBase<UserDetailsPage>
{
    public UserDetailsPage(UiTestArguments arguments) : base(arguments)
    {
    }

    public override async Task Goto()
    {
        // This page is reached by clicking on a user from the search results
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    /// <summary>
    /// Verifies that the user details page loaded successfully
    /// </summary>
    public async Task VerifyPageLoadedSuccessfully()
    {
        await Arguments.Page.WaitForSelectorAsync("h1:has-text('Detajler bruger')", new() { Timeout = 10000 });
        Console.WriteLine("User details page loaded successfully");
    }

    /// <summary>
    /// Gets the user's name from the page
    /// </summary>
    public async Task<string> GetUserName()
    {
        // The second h1 on the page contains the user's name
        var nameElements = Arguments.Page.Locator("h1");
        var count = await nameElements.CountAsync();
        
        if (count >= 2)
        {
            return await nameElements.Nth(1).TextContentAsync() ?? "";
        }
        
        // Fallback: try to get from the table
        var nameCell = Arguments.Page.Locator("tr:has-text('Navn') td").Last;
        return await nameCell.TextContentAsync() ?? "";
    }

    /// <summary>
    /// Gets the user's email from the details table
    /// </summary>
    public async Task<string> GetUserEmail()
    {
        var emailCell = Arguments.Page.Locator("tr:has-text('E-mail') td").Last;
        return await emailCell.TextContentAsync() ?? "";
    }

    /// <summary>
    /// Clicks the "Fjern AKasse" (or other org type) button to remove an organization
    /// </summary>
    public async Task RemoveOrganization(string orgType)
    {
        var removeButton = Arguments.Page.Locator($"button:has-text('Fjern {orgType}')");
        await removeButton.ClickAsync();
        Console.WriteLine($"Clicked remove button for {orgType}");
        
        // Wait for confirmation dialog or page update
        await Task.Delay(1000);
    }

    /// <summary>
    /// Checks if an organization type exists on the page
    /// </summary>
    public async Task<bool> HasOrganization(string orgType)
    {
        var orgHeading = Arguments.Page.Locator($"h3:has-text('Organisationstype: {orgType}')");
        return await orgHeading.CountAsync() > 0;
    }

    /// <summary>
    /// Checks if a specific role exists in the roles table
    /// </summary>
    public async Task<bool> HasRole(string roleName)
    {
        var roleCell = Arguments.Page.Locator($"td:has-text('{roleName}')");
        return await roleCell.CountAsync() > 0;
    }

    /// <summary>
    /// Selects a role checkbox by role name
    /// </summary>
    public async Task SelectRole(string roleName)
    {
        // Wait for the table to be visible
        await Arguments.Page.WaitForSelectorAsync("table", new() { Timeout = 5000 });
        
        // Find the row containing the role name
        var roleRow = Arguments.Page.Locator($"tr:has-text('{roleName}')").Last;
        
        // Scroll the row into view first
        await roleRow.ScrollIntoViewIfNeededAsync();
        await Task.Delay(500);
        
        // Find and click the checkbox using a more specific selector
        var checkbox = roleRow.Locator("input[type='checkbox']").First;
        
        // Force the click to avoid scrolling issues
        await checkbox.ClickAsync(new() { Force = true });
        Console.WriteLine($"Selected role: {roleName}");
        await Task.Delay(500);
    }

    /// <summary>
    /// Clicks the "Fjern rolle(r)" button to remove selected roles
    /// </summary>
    public async Task RemoveSelectedRoles()
    {
        var removeButton = Arguments.Page.Locator("button:has-text('Fjern rolle(r)')");
        await removeButton.ScrollIntoViewIfNeededAsync();
        await Task.Delay(300);
        await removeButton.ClickAsync(new() { Force = true });
        Console.WriteLine("Clicked remove selected roles button");
        
        // Wait for page update
        await Task.Delay(2000);
    }

    /// <summary>
    /// Clicks the "Tildel organisation" button to assign a new organization
    /// </summary>
    public async Task ClickAssignOrganization()
    {
        var assignButton = Arguments.Page.Locator("button:has-text('Tildel organisation')");
        await assignButton.ClickAsync();
        Console.WriteLine("Clicked assign organization button");
        
        // Wait for form to appear
        await Task.Delay(1000);
    }

    /// <summary>
    /// Checks if the "Tildel organisation" button is enabled
    /// </summary>
    public async Task<bool> IsAssignOrganizationEnabled()
    {
        var assignButton = Arguments.Page.Locator("button:has-text('Tildel organisation')");
        return await assignButton.IsEnabledAsync();
    }

    /// <summary>
    /// Opens the role selection dropdown
    /// </summary>
    public async Task OpenRoleDropdown()
    {
        var dropdown = Arguments.Page.Locator("div[class*='combobox']").First;
        await dropdown.ClickAsync();
        Console.WriteLine("Opened role dropdown");
        await Task.Delay(500);
    }

    /// <summary>
    /// Selects a role from the dropdown by role name
    /// </summary>
    public async Task SelectRoleFromDropdown(string roleName)
    {
        // Click the dropdown to open it
        await OpenRoleDropdown();
        
        // Select the role
        var roleOption = Arguments.Page.Locator($"li:has-text('{roleName}')");
        await roleOption.ClickAsync();
        Console.WriteLine($"Selected role from dropdown: {roleName}");
        await Task.Delay(500);
    }

    /// <summary>
    /// Clicks the "Tildel rolle(r)" button to assign selected roles
    /// </summary>
    public async Task AssignSelectedRoles()
    {
        var assignButton = Arguments.Page.Locator("button:has-text('Tildel rolle(r)')");
        await assignButton.ClickAsync();
        Console.WriteLine("Clicked assign selected roles button");
        
        // Wait for page update
        await Task.Delay(1000);
    }

    /// <summary>
    /// Gets all roles currently assigned to the user for a specific organization
    /// </summary>
    public async Task<List<string>> GetAssignedRoles()
    {
        var roles = new List<string>();
        var roleCells = Arguments.Page.Locator("table").Last.Locator("tbody tr td:nth-child(2)");
        var count = await roleCells.CountAsync();
        
        for (int i = 0; i < count; i++)
        {
            var roleText = await roleCells.Nth(i).TextContentAsync();
            if (!string.IsNullOrWhiteSpace(roleText))
            {
                roles.Add(roleText.Trim());
            }
        }
        
        return roles;
    }

    /// <summary>
    /// Verifies that a role was successfully removed
    /// </summary>
    public async Task VerifyRoleRemoved(string roleName)
    {
        var hasRole = await HasRole(roleName);
        if (hasRole)
        {
            throw new Exception($"Role '{roleName}' still exists after removal");
        }
        Console.WriteLine($"✅ Verified role '{roleName}' was removed");
    }

    /// <summary>
    /// Verifies that a role was successfully added
    /// </summary>
    public async Task VerifyRoleAdded(string roleName)
    {
        var hasRole = await HasRole(roleName);
        if (!hasRole)
        {
            throw new Exception($"Role '{roleName}' was not added");
        }
        Console.WriteLine($"✅ Verified role '{roleName}' was added");
    }

    /// <summary>
    /// Verifies that an organization was successfully removed
    /// </summary>
    public async Task VerifyOrganizationRemoved(string orgType)
    {
        var hasOrg = await HasOrganization(orgType);
        if (hasOrg)
        {
            throw new Exception($"Organization '{orgType}' still exists after removal");
        }
        Console.WriteLine($"✅ Verified organization '{orgType}' was removed");
    }

    /// <summary>
    /// Verifies that an organization exists
    /// </summary>
    public async Task VerifyOrganizationExists(string orgType)
    {
        var hasOrg = await HasOrganization(orgType);
        if (!hasOrg)
        {
            throw new Exception($"Organization '{orgType}' does not exist");
        }
        Console.WriteLine($"✅ Verified organization '{orgType}' exists");
    }

    /// <summary>
    /// Navigates back to search page
    /// </summary>
    public async Task<DashboardPage> NavigateToSearch()
    {
        await Arguments.Page.ClickAsync("a:has-text('Søg')");
        await Task.Delay(1000);
        return new DashboardPage(Arguments);
    }
}

