using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.UiTest;
using Star.CrossDomainTest.Common.Helpers;
using System.Text.RegularExpressions;

namespace Star.CrossDomainTest.Infrastructure.Facades.Brugeradministration_ext.PageObjects;

public class TestPortalPage : BrugeradministrationPageObjectBase<TestPortalPage>
{
    public TestPortalPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
    }

    public override async Task Goto()
    {
        var testPortalUrl = CrossDomainConfigurationExtensions.GetExternalEnvironmentUrl("testportal");
        await Arguments.Page.GotoAsync(testPortalUrl);
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 30000 });

        // Wait for the form to be visible
        var form = Arguments.Page.Locator("form[action='/BO']");
        await form.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 15000 });
    }

    public async Task CreateTestOrganization(string email, string password)
    {
        // Fill in the form
        await Arguments.Page.FillAsync("#AdminEmail", email);
        await Arguments.Page.FillAsync("#Password", password);

        // Check the qualified certificates checkbox
        await Arguments.Page.CheckAsync("#EnableQualifiedCertificates");

        // Select organization type (Private)
        await Arguments.Page.SelectOptionAsync("#OrganizationType", "Private");

        // Select security level (None)
        await Arguments.Page.SelectOptionAsync("#PhysicalPersonIAL", "");

        // Submit the form
        await Arguments.Page.ClickAsync("button[type='submit']");

        // Wait for the success page to load - look for the success message
        await Arguments.Page.WaitForSelectorAsync("h1:has-text('Ny BO testorganisation er oprettet med følgende data')", new() { Timeout = 30000 });
    }

    public async Task<(string Username, string Password, string Cvr)> ExtractOrganizationData()
    {
        // Wait for the success page to load
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Extract the data from the table
        var usernameElement = Arguments.Page.Locator("#username");
        var passwordElement = Arguments.Page.Locator("#password");
        var cvrElement = Arguments.Page.Locator("#cvr");

        var username = await usernameElement.InnerTextAsync();
        var password = await passwordElement.InnerTextAsync();
        var cvr = await cvrElement.InnerTextAsync();

        return (username, password, cvr);
    }
}
