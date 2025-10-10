using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;



namespace Star.CrossDomainTest.Infrastructure.Facades.JobAG_ext.PageObjects;
public class CreateJobAdPage : JobAGPageObjectBase<CreateJobAdPage>
{
    private readonly string Path = "/jobannoncer/opret/arbejdsstedet";

    public CreateJobAdPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
    }

    public override async Task Goto()
    {
        var url = TrimUrl(Path);
        await Arguments.Page.GotoAsync(url);
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = _loadStateTimeout });
    }

    public async Task<string> CreateJobAdByForm(string country = "DK")
    {
        Task<bool> formResult = Task.FromResult(false);
        var jobIdResult = string.Empty;

        await Execute(async args =>
        {
            // Form - Step 1 - Arbejdsstedet
            await args.Page.GetByText("Statslig administrativ enhed").ClickAsync();
            await Task.Delay(2500);

            // Form - Step 1 - Arbejdsstedet Land
            var countryDropdown = args.Page.Locator("select[name='job.address.countryCode']").SelectOptionAsync(country);
            await NavigateToNextStep(args);

            // Form - Step 2 - International rekruttering
            await NavigateToNextStep(args);

            // Form - Step 3 - Beskrivelse af stillingen
            await args.Page.Locator(".css-u9a68f").ClickAsync();

            var jobRole = args.Page.GetByRole(AriaRole.Option).Nth(1);
            await ClickAndWait(() => jobRole.ClickAsync(), 1);

            var jobTitle = args.Page.Locator("input.form-input.OccupationDescription_fullWidthFormInput__o0WG1"); // Add Job Header
            await ClickAndWait(() => jobTitle.ClickAsync(), 1);
            await InputTextAndWait(jobTitle, "Administrationschef søges til afdeling");

            var jobDescription = args.Page.Locator("div.tiptap.ProseMirror.form-input._editor_1sukb_1"); // Add Job Description
            await ClickAndWait(() => jobDescription.ClickAsync(), 1);
            await InputTextAndWait(jobDescription, "Vi søger en medarbejder med masser af kompetencer");
            await NavigateToNextStep(args);

            // Form - Step 4 - Krav, vilkaar mv
            await NavigateToNextStep(args);

            // Form - Step 5 - Kontaktpersoner
            var contactPerson = args.Page.Locator("form .button.button-secondary[type=button]:not(._stack_1y5va_1 button)"); // Add contact person

            await ClickAndWait(() => contactPerson.ClickAsync(), 1);
            await NavigateToNextStep(args);

            // Form - Step 6 - Annoncering
            var emailField = args.Page.Locator("input[name='application.emailAddress']");
            var webPageField = args.Page.Locator("input[name='application.url']");
            var phoneField = args.Page.Locator("input[name='application.phoneNumber']");

            await ClickAndWait(() => emailField.ClickAsync(), 1);
            await InputTextAndWait(emailField, "test@star.dk");

            await ClickAndWait(() => webPageField.ClickAsync(), 1);
            await InputTextAndWait(webPageField, "https://star.dk");

            await ClickAndWait(() => phoneField.ClickAsync(), 1);
            await InputTextAndWait(phoneField, "12345678");
            await NavigateToNextStep(args);

            // Form - Step 7 - Send til godkendelse
            var submitButton = args.Page.Locator("button.button-primary[type='submit']");

            await submitButton.WaitForAsync(new() { Timeout = 10000 });
            await ClickAndWait(() => submitButton.ClickAsync(), 1, 8000);

            //Form - step 8 - Gem JobId til brug i andre tests
            var jobAdLocator = args.Page.Locator("table > tbody > tr:nth-child(1) > td:nth-child(5)");
            jobIdResult = await jobAdLocator.TextContentAsync();

            // Confirm Job Ad is created 
            formResult = GetFormResult(args);
            await Expect(jobAdLocator).Not.ToBeEmptyAsync();
            
        });
        return jobIdResult;
    }

    private async Task NavigateToNextStep(UiTestArguments args)
    {
        var nextButton = args.Page.Locator("a.button.button-primary[href]");

        await nextButton.WaitForAsync(new() { Timeout = 5000 });
        await ClickAndWait(() => nextButton.ClickAsync(), 1, 2500);
        await args.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = _loadStateTimeout });
    }

}
