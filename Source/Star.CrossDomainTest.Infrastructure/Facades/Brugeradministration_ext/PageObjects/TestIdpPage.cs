using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.UiTest;

namespace Star.CrossDomainTest.Infrastructure.Facades.Brugeradministration_ext.PageObjects;

public enum LoginType
{
    CBA,
    LBA
}

public class TestIdpPage : BrugeradministrationPageObjectBase<TestIdpPage>
{
    public TestIdpPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
    }

    public override async Task Goto()
    {
        // This page is reached through navigation from LoginRedirectPage
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    /// <summary>
    /// Performs the complete test IDP login flow
    /// </summary>
    public async Task<DashboardPage> PerformTestIdpLogin(LoginType loginType = LoginType.LBA)
    {
        // Select Business Roles (checking checkboxes) - wait for elements to be ready
        var businessRoleCheckbox = Arguments.Page.Locator("input[name='Input.SelectedBusinessRoles'][value='5']");
        await businessRoleCheckbox.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 5000 });
        await Arguments.Page.CheckAsync("input[name='Input.SelectedBusinessRoles'][value='5']"); // LBA
        Console.WriteLine("Selected Business Roles");

        // Select an Access Role (radio button) - wait for element to be ready
        var accessRoleRadio = Arguments.Page.Locator("input[name='Input.SelectedAccessRoles'][value='STAR']");
        await accessRoleRadio.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 5000 });
        await Arguments.Page.CheckAsync("input[name='Input.SelectedAccessRoles'][value='STAR']");
        Console.WriteLine("Selected Access Role: STAR");

        // Select an Organization (radio button) - wait for element to be ready
        var organizationRadio = Arguments.Page.Locator("input[name='Input.SelectedOrganisations'][value='10;5']");
        await organizationRadio.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 5000 });
        await Arguments.Page.CheckAsync("input[name='Input.SelectedOrganisations'][value='10;5']");
        Console.WriteLine("Selected Organization: JobAG");

        // Select NemLogin Logon Type from dropdown - wait for element to be ready
        var nemLoginDropdown = Arguments.Page.Locator("select#Input_NemLoginLogonType");
        await nemLoginDropdown.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 5000 });
        await Arguments.Page.SelectOptionAsync("select#Input_NemLoginLogonType", "professional");
        Console.WriteLine("Selected NemLogin Logon Type: Professional");

        // Click the "Create and login with user" button - wait for it to be ready
        var loginButton = Arguments.Page.Locator("button[formaction='/Account/Login?handler=LoginUser']");
        await loginButton.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 5000 });
        await Arguments.Page.ClickAsync("button[formaction='/Account/Login?handler=LoginUser']");
        Console.WriteLine("Clicked Create and login with user button");

        // Wait for navigation to complete and dashboard to load
        await Arguments.Page.WaitForURLAsync(url => !url.Contains("Account") && !url.Contains("Login"), new() { Timeout = 30000 });

        return new DashboardPage(Arguments);
    }

    /// <summary>
    /// Selects specific business roles
    /// </summary>
    public async Task SelectBusinessRole(string roleValue)
    {
        var checkbox = Arguments.Page.Locator($"input[name='Input.SelectedBusinessRoles'][value='{roleValue}']");
        await checkbox.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 3000 });
        await Arguments.Page.CheckAsync($"input[name='Input.SelectedBusinessRoles'][value='{roleValue}']");
        Console.WriteLine($"Selected Business Role: {roleValue}");
    }

    /// <summary>
    /// Selects specific access role
    /// </summary>
    public async Task SelectAccessRole(string roleValue)
    {
        var radio = Arguments.Page.Locator($"input[name='Input.SelectedAccessRoles'][value='{roleValue}']");
        await radio.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 3000 });
        await Arguments.Page.CheckAsync($"input[name='Input.SelectedAccessRoles'][value='{roleValue}']");
        Console.WriteLine($"Selected Access Role: {roleValue}");
    }

    /// <summary>
    /// Selects specific organization
    /// </summary>
    public async Task SelectOrganization(string orgValue)
    {
        var radio = Arguments.Page.Locator($"input[name='Input.SelectedOrganisations'][value='{orgValue}']");
        await radio.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 3000 });
        await Arguments.Page.CheckAsync($"input[name='Input.SelectedOrganisations'][value='{orgValue}']");
        Console.WriteLine($"Selected Organization: {orgValue}");
    }

    /// <summary>
    /// Selects NemLogin logon type
    /// </summary>
    public async Task SelectNemLoginLogonType(string logonType)
    {
        var dropdown = Arguments.Page.Locator("select#Input_NemLoginLogonType");
        await dropdown.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 3000 });
        await Arguments.Page.SelectOptionAsync("select#Input_NemLoginLogonType", logonType);
        Console.WriteLine($"Selected NemLogin Logon Type: {logonType}");
    }

    /// <summary>
    /// Completes the login process
    /// </summary>
    public async Task<DashboardPage> CompleteLogin()
    {
        var loginButton = Arguments.Page.Locator("button[formaction='/Account/Login?handler=LoginUser']");
        await loginButton.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 5000 });
        await Arguments.Page.ClickAsync("button[formaction='/Account/Login?handler=LoginUser']");
        Console.WriteLine("Clicked Create and login with user button");

        // Wait for navigation to complete and dashboard to load
        await Arguments.Page.WaitForURLAsync(url => !url.Contains("Account") && !url.Contains("Login"), new() { Timeout = 30000 });

        return new DashboardPage(Arguments);
    }
}
