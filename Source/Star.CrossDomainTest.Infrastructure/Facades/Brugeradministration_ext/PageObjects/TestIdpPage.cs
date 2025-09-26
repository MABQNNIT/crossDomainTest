using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.UiTest;

namespace Star.CrossDomainTest.Infrastructure.Facades.Brugeradministration_ext.PageObjects;

public enum LoginType
{
    CBA,
    LBA
}

public enum OrganizationType
{
    AKasse = 2,
    JobCenter = 8,
    Kommune = 7,
    Virksomhed = 24,
    Revisor = 22,
    Ministerie = 23,
    AndenAktoer = 4,
    Klientsystem = 25,
    Fagforbund = 17,
    Kriminalforsorgen = 14,
    Sygehusregion = 13,
    PrivatJobbankEllerVikarbureau = 20,
    Samarbejdspartner = 12,
    StyrelsenForITOgLaering = 15,
    StyrelsenForVideregaaendeUddannelser = 16,
    UdbetalingDanmarkUDK = 18,
    UdlaendingeIntegrationsOgBoligministerietUIBM = 19,
    AUB = 21,
    STAR = 5
}

public class OrganizationRoleMapping
{
    public OrganizationType OrgType { get; set; }
    public string[] AllowedBusinessRoles { get; set; } = Array.Empty<string>();
    public string[] ForbiddenSystemRoles { get; set; } = Array.Empty<string>();
    public string AccessRole { get; set; } = "STAR";
    public string OrganizationValue { get; set; } = "";

    public static OrganizationRoleMapping GetMapping(OrganizationType orgType)
    {
        return orgType switch
        {
            OrganizationType.AKasse => new OrganizationRoleMapping
            {
                OrgType = orgType,
                AllowedBusinessRoles = new[] { "5", "7" }, // LBA, Sagsbehandler
                ForbiddenSystemRoles = new[] { "8", "11", "26" }, // Webservices, LSS, Jobannonce-Portal
                AccessRole = "A-kasse",
                OrganizationValue = "10;2" // AJKS (10)
            },
            OrganizationType.JobCenter => new OrganizationRoleMapping
            {
                OrgType = orgType,
                AllowedBusinessRoles = new[] { "5", "7" }, // LBA, Sagsbehandler
                ForbiddenSystemRoles = new[] { "8", "11", "26" }, // Webservices, LSS, Jobannonce-Portal
                AccessRole = "Jobcenter",
                OrganizationValue = "18300;8" // Ishøj Jobcenter (18300)
            },
            OrganizationType.Kommune => new OrganizationRoleMapping
            {
                OrgType = orgType,
                AllowedBusinessRoles = new[] { "5", "7", "17", "18" }, // LBA, Sagsbehandler, Revi, ReviApprover
                ForbiddenSystemRoles = new[] { "8" }, // Webservices
                AccessRole = "Kommune",
                OrganizationValue = "101;7" // København (101)
            },
            OrganizationType.Virksomhed => new OrganizationRoleMapping
            {
                OrgType = orgType,
                AllowedBusinessRoles = new[] { "5", "26", "30", "31" }, // LBA, Jobannonce-Portal, Jobannonce-KunLaesning, Jobannonce-Medarbejder
                ForbiddenSystemRoles = new[] { "8" }, // Webservices
                AccessRole = "Virksomhed.jobannonce.portal",
                OrganizationValue = "29973334;24" // Example CVR
            },
            OrganizationType.Revisor => new OrganizationRoleMapping
            {
                OrgType = orgType,
                AllowedBusinessRoles = new[] { "5", "17", "18" }, // LBA, Revi, ReviApprover
                ForbiddenSystemRoles = Array.Empty<string>(), // No system roles
                AccessRole = "STAR",
                OrganizationValue = "20222670;22" // BDO Holding
            },
            OrganizationType.Ministerie => new OrganizationRoleMapping
            {
                OrgType = orgType,
                AllowedBusinessRoles = new[] { "5", "17", "19" }, // LBA, Revi, ReviAdmin
                ForbiddenSystemRoles = Array.Empty<string>(), // No system roles
                AccessRole = "STAR",
                OrganizationValue = "1;23" // Statsministeriet
            },
            OrganizationType.AndenAktoer => new OrganizationRoleMapping
            {
                OrgType = orgType,
                AllowedBusinessRoles = new[] { "5", "7" }, // LBA, Sagsbehandler
                ForbiddenSystemRoles = new[] { "8" }, // Webservices
                AccessRole = "Jobcenter.andenaktoer",
                OrganizationValue = "18500;8" // Tårnby (18500)
            },
            OrganizationType.Klientsystem => new OrganizationRoleMapping
            {
                OrgType = orgType,
                AllowedBusinessRoles = new[] { "5", "28" }, // LBA, WebServiceBeskedBruger
                ForbiddenSystemRoles = new[] { "8", "11" }, // Webservices, LSS
                AccessRole = "Klientsystem",
                OrganizationValue = "1;25" // Andet
            },
            OrganizationType.Fagforbund => new OrganizationRoleMapping
            {
                OrgType = orgType,
                AllowedBusinessRoles = new[] { "5" }, // LBA only
                ForbiddenSystemRoles = new[] { "8" }, // Webservices
                AccessRole = "STAR",
                OrganizationValue = "170000;2" // FOA
            },
            OrganizationType.Kriminalforsorgen => new OrganizationRoleMapping
            {
                OrgType = orgType,
                AllowedBusinessRoles = new[] { "5" }, // LBA only
                ForbiddenSystemRoles = new[] { "8" }, // Webservices
                AccessRole = "STAR",
                OrganizationValue = "10;5" // JobAG
            },
            OrganizationType.Sygehusregion => new OrganizationRoleMapping
            {
                OrgType = orgType,
                AllowedBusinessRoles = new[] { "5" }, // LBA only
                ForbiddenSystemRoles = new[] { "8" }, // Webservices
                AccessRole = "STAR",
                OrganizationValue = "10;5" // JobAG
            },
            OrganizationType.PrivatJobbankEllerVikarbureau => new OrganizationRoleMapping
            {
                OrgType = orgType,
                AllowedBusinessRoles = new[] { "5" }, // LBA only
                ForbiddenSystemRoles = Array.Empty<string>(), // No system roles
                AccessRole = "STAR",
                OrganizationValue = "10;5" // JobAG
            },
            OrganizationType.Samarbejdspartner => new OrganizationRoleMapping
            {
                OrgType = orgType,
                AllowedBusinessRoles = new[] { "5" }, // LBA only
                ForbiddenSystemRoles = Array.Empty<string>(), // No system roles
                AccessRole = "STAR",
                OrganizationValue = "10;5" // JobAG
            },
            OrganizationType.StyrelsenForITOgLaering => new OrganizationRoleMapping
            {
                OrgType = orgType,
                AllowedBusinessRoles = new[] { "5" }, // LBA only
                ForbiddenSystemRoles = new[] { "8" }, // Webservices
                AccessRole = "STAR",
                OrganizationValue = "10;5" // JobAG
            },
            OrganizationType.StyrelsenForVideregaaendeUddannelser => new OrganizationRoleMapping
            {
                OrgType = orgType,
                AllowedBusinessRoles = new[] { "5" }, // LBA only
                ForbiddenSystemRoles = new[] { "8" }, // Webservices
                AccessRole = "STAR",
                OrganizationValue = "10;5" // JobAG
            },
            OrganizationType.UdbetalingDanmarkUDK => new OrganizationRoleMapping
            {
                OrgType = orgType,
                AllowedBusinessRoles = new[] { "5" }, // LBA only
                ForbiddenSystemRoles = new[] { "8" }, // Webservices
                AccessRole = "UdbetalingDanmark",
                OrganizationValue = "13;2" // Udbetaling Danmark
            },
            OrganizationType.UdlaendingeIntegrationsOgBoligministerietUIBM => new OrganizationRoleMapping
            {
                OrgType = orgType,
                AllowedBusinessRoles = new[] { "5" }, // LBA only
                ForbiddenSystemRoles = new[] { "8" }, // Webservices
                AccessRole = "STAR",
                OrganizationValue = "41;23" // Udlændinge- og integrationsministeriet
            },
            OrganizationType.AUB => new OrganizationRoleMapping
            {
                OrgType = orgType,
                AllowedBusinessRoles = new[] { "5" }, // LBA only
                ForbiddenSystemRoles = new[] { "8" }, // Webservices
                AccessRole = "STAR",
                OrganizationValue = "10;5" // JobAG
            },
            OrganizationType.STAR => new OrganizationRoleMapping
            {
                OrgType = orgType,
                AllowedBusinessRoles = new[] { "1", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15", "16", "17", "18", "19", "20", "21", "25", "26", "27", "28", "29", "30", "31", "32", "33", "34" }, // All roles
                ForbiddenSystemRoles = Array.Empty<string>(), // CBA can assign all
                AccessRole = "STAR",
                OrganizationValue = "1;5" // DFDG
            },
            _ => new OrganizationRoleMapping { OrgType = orgType, AccessRole = "STAR", OrganizationValue = "10;5" }
        };
    }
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
        await loginButton.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 10000 });
        await Arguments.Page.ClickAsync("button[formaction='/Account/Login?handler=LoginUser']");
        Console.WriteLine("Clicked Create and login with user button");

        // Wait for navigation to complete and dashboard to load - increased timeout for stability
        await Arguments.Page.WaitForURLAsync(url => !url.Contains("Account") && !url.Contains("Login"), new() { Timeout = 60000 });

        return new DashboardPage(Arguments);
    }

    /// <summary>
    /// Performs organization-specific LBA login with correct roles and organization selection
    /// </summary>
    public async Task<DashboardPage> PerformOrganizationSpecificLbaLogin(OrganizationType orgType)
    {
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var mapping = OrganizationRoleMapping.GetMapping(orgType);

        Console.WriteLine($"Performing login for {orgType} with access role: {mapping.AccessRole}");

        // Select business roles based on organization type
        foreach (var roleValue in mapping.AllowedBusinessRoles)
        {
            await SelectBusinessRole(roleValue);
        }

        // Select access role
        await SelectAccessRole(mapping.AccessRole);

        // Select organization
        await SelectOrganization(mapping.OrganizationValue);

        // Set NemLogin Logon Type to professional
        await SelectNemLoginLogonType("professional");

        // Complete login
        return await CompleteLogin();
    }

    /// <summary>
    /// Verifies that forbidden system roles are not visible for LBA users
    /// </summary>
    public async Task VerifyForbiddenRolesNotVisible(OrganizationType orgType)
    {
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var mapping = OrganizationRoleMapping.GetMapping(orgType);

        foreach (var forbiddenRole in mapping.ForbiddenSystemRoles)
        {
            var forbiddenRoleElement = Arguments.Page.Locator($"input[name='Input.SelectedBusinessRoles'][value='{forbiddenRole}']");
            var isVisible = await forbiddenRoleElement.CountAsync() > 0;

            if (isVisible)
            {
                var labelElement = Arguments.Page.Locator($"input[name='Input.SelectedBusinessRoles'][value='{forbiddenRole}'] + label");
                var roleName = await labelElement.InnerTextAsync();
                throw new Exception($"Organization type {orgType}: Forbidden system role '{roleName}' (value: {forbiddenRole}) is visible to LBA user, but should not be");
            }
        }

        Console.WriteLine($"Verified that all forbidden system roles are not visible for {orgType}");
    }
}
