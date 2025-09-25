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
        // Select Business Roles (checking checkboxes)
        // For example "LBA bruger"
        await Arguments.Page.CheckAsync("input[name='Input.SelectedBusinessRoles'][value='5']"); // LBA
        Console.WriteLine("Selected Business Roles");
        await Task.Delay(3000);

        // Select an Access Role (radio button)
        await Arguments.Page.CheckAsync("input[name='Input.SelectedAccessRoles'][value='STAR']");
        Console.WriteLine("Selected Access Role: STAR");
        await Task.Delay(3000);

        // Select an Organization (radio button)
        // For example, select "JobAG (10)"
        await Arguments.Page.CheckAsync("input[name='Input.SelectedOrganisations'][value='10;5']");
        Console.WriteLine("Selected Organization: JobAG");
        await Task.Delay(3000);

        // Select NemLogin Logon Type from dropdown
        await Arguments.Page.SelectOptionAsync("select#Input_NemLoginLogonType", "professional");
        Console.WriteLine("Selected NemLogin Logon Type: Professional");
        await Task.Delay(3000);

        // Click the "Create and login with user" button
        await Arguments.Page.ClickAsync("button[formaction='/Account/Login?handler=LoginUser']");
        Console.WriteLine("Clicked Create and login with user button");

        // Wait for login to complete and redirect to dashboard
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Task.Delay(10000); // Additional wait for login processing

        return new DashboardPage(Arguments);
    }

    /// <summary>
    /// Selects specific business roles
    /// </summary>
    public async Task SelectBusinessRole(string roleValue)
    {
        await Arguments.Page.CheckAsync($"input[name='Input.SelectedBusinessRoles'][value='{roleValue}']");
        Console.WriteLine($"Selected Business Role: {roleValue}");
        await Task.Delay(1000);
    }

    /// <summary>
    /// Selects specific access role
    /// </summary>
    public async Task SelectAccessRole(string roleValue)
    {
        await Arguments.Page.CheckAsync($"input[name='Input.SelectedAccessRoles'][value='{roleValue}']");
        Console.WriteLine($"Selected Access Role: {roleValue}");
        await Task.Delay(1000);
    }

    /// <summary>
    /// Selects specific organization
    /// </summary>
    public async Task SelectOrganization(string orgValue)
    {
        await Arguments.Page.CheckAsync($"input[name='Input.SelectedOrganisations'][value='{orgValue}']");
        Console.WriteLine($"Selected Organization: {orgValue}");
        await Task.Delay(1000);
    }

    /// <summary>
    /// Selects NemLogin logon type
    /// </summary>
    public async Task SelectNemLoginLogonType(string logonType)
    {
        await Arguments.Page.SelectOptionAsync("select#Input_NemLoginLogonType", logonType);
        Console.WriteLine($"Selected NemLogin Logon Type: {logonType}");
        await Task.Delay(1000);
    }

    /// <summary>
    /// Completes the login process
    /// </summary>
    public async Task<DashboardPage> CompleteLogin()
    {
        await Arguments.Page.ClickAsync("button[formaction='/Account/Login?handler=LoginUser']");
        Console.WriteLine("Clicked Create and login with user button");

        // Wait for login to complete and redirect to dashboard
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Task.Delay(5000); // Wait for login processing

        return new DashboardPage(Arguments);
    }
}
