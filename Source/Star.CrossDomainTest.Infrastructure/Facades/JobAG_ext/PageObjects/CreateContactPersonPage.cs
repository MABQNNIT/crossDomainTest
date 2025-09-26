using Microsoft.OpenApi.Validations;
using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobAG_ext.PageObjects;
public class CreateContactPersonPage : JobAGPageObjectBase<CreateContactPersonPage>
{
    private readonly string Path = "/tilknyt-kontaktperson/opret";

    public CreateContactPersonPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {

    }

    public override async Task Goto()
    {
        var url = TrimUrl(Path);
        await Arguments.Page.GotoAsync(url);
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = _loadStateTimeout });
    }

    public async Task<bool> CreateContactPerson()
    {
        var result = Task.FromResult(false);

        await Task.Delay(3000);

        await Execute(async args =>
        {
            var nameField = args.Page.Locator("input[name='firstNames']");
            await nameField.WaitForAsync(new() { Timeout = 4000 });

            var lastNameField = args.Page.Locator("input[name='lastName']");
            await lastNameField.WaitForAsync(new() { Timeout = 4000 });

            var positionField = args.Page.Locator("input[name='title']");
            await positionField.WaitForAsync(new() { Timeout = 4000 });

            var phoneField = args.Page.Locator("input[name='phoneNumber']");
            await phoneField.WaitForAsync(new() { Timeout = 4000 });

            var emailField = args.Page.Locator("input[name='emailAddress']");
            await emailField.WaitForAsync(new() { Timeout = 4000 });

            await ClickAndWait(() => nameField.ClickAsync(), 1);
            await InputTextAndWait(nameField, "Marley");

            await ClickAndWait(() => lastNameField.ClickAsync(), 1);
            await InputTextAndWait(lastNameField, "Nissen");

            await ClickAndWait(() => positionField.ClickAsync(), 1);
            await InputTextAndWait(positionField, "Tester");

            await ClickAndWait(() => phoneField.ClickAsync(), 1);
            await InputTextAndWait(phoneField, "12345678");

            await ClickAndWait(() => emailField.ClickAsync(), 1);
            await InputTextAndWait(emailField, "test@star.dk");

            var pUnitSelector = args.Page.GetByTestId("testId-MultiSelect");

            if (pUnitSelector.AllInnerTextsAsync().Result.Contains("Vælg"))
            {
                await ClickAndWait(() => pUnitSelector.Locator("div.select__control").ClickAsync(), 1);

                var pUnit = args.Page.GetByRole(AriaRole.Option).Nth(0);

                await ClickAndWait(() => pUnit.ClickAsync(), 1);

                //Click random section to close pUnit selector
                var section = args.Page.Locator(".text-allow-newline");

                await ClickAndWait(() => section.ClickAsync(), 1);
            }

            var consentMark = args.Page.Locator("div.form-group.form-limit.form-group-checkbox > label");
            await consentMark.WaitForAsync(new() { Timeout = 3000 });
            await ClickAndWait(() => consentMark.ClickAsync(), 1, 1000);

            var submitButton = args.Page.Locator("button.button-primary[type='submit']");
            await submitButton.WaitForAsync(new() { Timeout = 3000 });
            await ClickAndWait(() => submitButton.ClickAsync(), 1, 15000); // Creating contact person can take time, so we put a long delay. This should only run once for the test environment, however.

            // Confirm Job Ad is created 
            result = GetFormResult(args);
        });

        return await result;
    }
}
