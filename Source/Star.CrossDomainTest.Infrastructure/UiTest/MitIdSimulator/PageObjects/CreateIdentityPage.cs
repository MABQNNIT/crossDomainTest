using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Ui;

namespace Star.CrossDomainTest.Infrastructure.UiTest.MitIdSimulator.PageObjects;

public class CreateIdentityPage : PageObjectBase<CreateIdentityPage>
{
    protected override string ExpectedTitleFragment => throw new NotSupportedException();

    public CreateIdentityPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
    }

    public override async Task Goto()
    {
        // Navigate to the URL (from config)
        await Arguments.Page.GotoAsync(Arguments.BaseUri.ToString());

        // Wait for the main page to load
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 40000 });
    }

    public async Task<string> CreateIdentity(string password)
    {
        await Arguments.Page.GetByText("Autofill").ClickAsync();

        string userName = await Arguments.Page.GetById("Username").InputValueAsync();

        await Arguments.Page.GetById("Password").ClickAsync();
        //await Arguments.Page.GetById("Password").FillAsync(password);
        //await Arguments.Page.GetById("Password").ClickAsync();

        await Arguments.Page.GetByRole(AriaRole.Textbox, new() { Name = "Password" }).ClickAsync();
        await Arguments.Page.GetByRole(AriaRole.Textbox, new() { Name = "Password" }).FillAsync(password);

        await Arguments.Page.GetById("cpr").ClickAsync();
        await Arguments.Page.GetById("cpr").FillAsync(Arguments.TestExecutor.TestPerson.CivilRegistrationIdentifier);

        await Arguments.Page.GetById("isPerson-label").ClickAsync();

        await Arguments.Page.GetById("adminEmail").ClickAsync();
        await Arguments.Page.GetById("adminEmail").FillAsync("no-reply@star.dk");

        await Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Create Identity" }).ClickAsync();

        return userName;
    }
}
