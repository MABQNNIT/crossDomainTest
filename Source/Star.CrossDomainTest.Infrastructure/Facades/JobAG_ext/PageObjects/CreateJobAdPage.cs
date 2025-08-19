using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobAG_ext.PageObjects;
public class CreateJobAdPage : JobAGPageObjectBase<CreateJobAdPage>
{
    private readonly ILocator _nextButton;
    public CreateJobAdPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _nextButton = uiTestArguments.Page.Locator("a.button.button-primary[href]");
    }

    public async Task<bool> CreateJobAdByForm()
    {
        Task<bool> formResult = Task.FromResult(false);

        await Execute(async args =>
        {
            // Form - Step 1
            await args.Page.GetByText("Statslig administrativ enhed").ClickAsync();
            await args.Page.WaitForTimeoutAsync(3000);
            await NavigateToNextStep(args);

            // Form - Step 2
            await NavigateToNextStep(args);

            // Form - Step 3
            await args.Page.Locator(".css-u9a68f").ClickAsync();

            await args.Page.GetByRole(AriaRole.Option).Nth(1).ClickAsync();

            var jobHeaderInputText = args.Page.Locator("input.form-input.OccupationDescription_fullWidthFormInput__o0WG1");
            await jobHeaderInputText.ClickAsync();
            await InputText(jobHeaderInputText, "Administrationschef søges til afdeling");

            var jobBodyInputText = args.Page.Locator("div.tiptap.ProseMirror.form-input._editor_1sukb_1");
            await jobBodyInputText.ClickAsync();
            await InputText(jobBodyInputText, "Vi søger en medarbejder med masser af kompetencer");
            await NavigateToNextStep(args);

            // Form - Step 4
            await args.Page.Locator("label").Filter(new() { HasText = "Dagarbejde" }).ClickAsync();
            await NavigateToNextStep(args);

            // Form - Step 5
            await args.Page.GetByRole(AriaRole.Button, new() { Name = "Tilføj kontaktperson" }).ClickAsync();
            await NavigateToNextStep(args);

            // Form - Step 6
            var emailField = args.Page.Locator("input[name='application.emailAddress']");
            var webPageField = args.Page.Locator("input[name='application.url']");
            var phoneField = args.Page.Locator("input[name='application.phoneNumber']");

            await emailField.ClickAsync();
            await InputText(emailField, "test@star.dk");

            await webPageField.ClickAsync();
            await InputText(webPageField, "https://star.dk");


            await phoneField.ClickAsync();
            await InputText(phoneField, "12345678");
            await NavigateToNextStep(args);

            // Form - Step 7
            await args.Page.Locator("button.button-primary[type='submit']").ClickAsync();
            await args.Page.WaitForTimeoutAsync(5000);

            // Confirm Job Ad is created 
            formResult = GetFormResult(args);
        });

        return await formResult;
    }

    private async Task NavigateToNextStep(UiTestArguments args)
    {
        await _nextButton.WaitForAsync(new() { Timeout = 10000 });
        await _nextButton.ClickAsync();

        await args.Page.WaitForTimeoutAsync(2500);
        await args.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 60000 });
    }
}
