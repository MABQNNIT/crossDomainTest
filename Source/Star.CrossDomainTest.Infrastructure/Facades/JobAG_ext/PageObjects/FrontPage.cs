using Elasticsearch.Net.Specification.WatcherApi;
using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;
using Star.VirksomhedsIndsats.Events.Jobannonce.Model;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobAG_ext.PageObjects;

public enum JobAgUser
{
    Company,
    JGM
}

public class FrontPage : JobAGPageObjectBase<FrontPage>
{
    private readonly ILocator _logUdButton;

    public FrontPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _logUdButton = Arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Log ud", Exact = true });
    }

    public static async Task<FrontPage> NavigateTo(UiTestArguments arguments)
    {
        return await ExecuteStatic(arguments, async args =>
        {
            await args.Page.GotoAsync(args.BaseUri.ToString());
            await args.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 60000 });
            return new FrontPage(args);
        });
    }

    public async Task AcceptCookies()
    {
        await Execute(async args =>
        {
            try
            {
                var acceptButton = args.Page.Locator("#cc-b-acceptall");
                await acceptButton.WaitForAsync(new() { Timeout = 5000 });
                await acceptButton.ClickAsync();
                await args.Page.WaitForTimeoutAsync(2000);
            }
            catch (TimeoutException)
            {
                throw;
            }
        });
    }

    public async Task<(ValgAfLogIndPage, NemLogIndPage)> ClickLogInd()
    {
        return await Execute(async args =>
        {
            var logIndLink = args.Page.GetByRole(AriaRole.Link, new() { Name = "Log ind", Exact = true });
            await logIndLink.ClickAsync();
            await args.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 60000 });
            var valgAfLogIndPage = new ValgAfLogIndPage(args);
            var nemLogIndPage = new NemLogIndPage(args);

            return (valgAfLogIndPage, nemLogIndPage);
        });
    }

    public async Task HandleOrganizationSelectionIfPresent(JobAgUser user)
    {
        string selectionText = string.Empty;

        switch (user)
        {
            case JobAgUser.Company:
                selectionText = "Virksomhed CVR";
                break;
            case JobAgUser.JGM:
                selectionText = "Star JGM";
                break;
        }

        await Execute(async args =>
        {
            await args.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await args.Page.WaitForSelectorAsync("h1.h1:has-text('Vælg organisation')");
            await args.Page.WaitForTimeoutAsync(1000); // Small delay

            if (args.Page.Url.Contains("choose-organisation"))
            {
                var orgSubmitButton = args.Page.Locator("button:has-text('Login med valgte organisation')");

                await orgSubmitButton.WaitForAsync(new() { Timeout = 15000 });

                // 2. Click on the control to open the dropdown
                var controlDiv = args.Page.Locator("div.css-jwdyoq-control"); // Adjust class if needed based on HTML
                await controlDiv.ClickAsync();
                await args.Page.WaitForTimeoutAsync(3000); // Wait for dropdown to open

                // Wait for options to appear
                await args.Page.Locator("div[role='option']").First.WaitForAsync(new() { Timeout = 10000 });

                // Find and select the first option that starts with "Virksomhed CVR:"
                var options = args.Page.Locator("div[role='option']");
                int count = await options.CountAsync();
                bool selected = false;
                for (int i = 0; i < count; i++)
                {
                    var opt = options.Nth(i);
                    string? text = await opt.TextContentAsync();
                    if (text != null && text.StartsWith(selectionText))
                    {
                        await opt.ClickAsync();
                        selected = true;
                        break;
                    }
                }

                if (!selected)
                {
                    throw new Exception("No option starting with 'Virksomhed CVR:' found.");
                }

                // Wait a moment after selection
                await args.Page.WaitForTimeoutAsync(1000);

                // Now click the "Login med valgte organisation" button
                await orgSubmitButton.ClickAsync();

                // Wait for authentication to complete and redirect
                await args.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            }
        });
    }

    public async Task WaitForLoggedInState()
    {
        await Execute(async args =>
        {
            await args.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 60000 });
            await _logUdButton.WaitForAsync(new() { Timeout = 10000 });
        });
    }

    public async Task NavigateToCvSearch()
    {
        await Execute(async args =>
        {
            await args.Page.GotoAsync($"{args.BaseUri.ToString()}/cv/cv-soegning");
            await args.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 60000 });
        });
    }

    public async Task<bool> CanSearchCvs()
    {
        Task<int> rows = Task.FromResult(0);

        await Execute(async args =>
        {
            var searchButton = args.Page.GetByRole(AriaRole.Button, new() { Name = "Søg", Exact = true });

            await searchButton.ClickAsync();

            // Wait for search results
            await args.Page.WaitForTimeoutAsync(10000);

            rows = args.Page.Locator("tr").CountAsync();
        });

        return await rows > 0;
    }

    public async Task NavigateToCreateJobAd()
    {
        await Execute(async args =>
        {
            await args.Page.GotoAsync($"{args.BaseUri.ToString()}/jobannoncer/opret/arbejdsstedet");
            await args.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 60000 });
        });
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
            await args.Page.GetByRole(AriaRole.Option, new() { Name = "Administrationschef", Exact = true }).ClickAsync();

            var jobHeaderInputText = args.Page.Locator("input.form-input.OccupationDescription_fullWidthFormInput__o0WG1");
            await jobHeaderInputText.ClickAsync();
            await InputText(jobHeaderInputText, "Administrationschef søges til afdeling");

            var jobBodyInputText = args.Page.Locator("div.tiptap.ProseMirror.form-input._editor_1sukb_1");
            await jobBodyInputText.ClickAsync();
            await InputText(jobBodyInputText, "Vi søger en administrationschef med masser af kompetencer");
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
            formResult = GetResult(args);
        });

        return await formResult;
    }

    public async Task NavigateToJobOrder()
    {
        await Execute(async args =>
        {
            await args.Page.GotoAsync($"{args.BaseUri.ToString()}/jobordrer/opret");
            await args.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 60000 });
        });
    }

    public async Task<bool> CreateJobOrderByForm()
    {
        Task<bool> isCreated = Task.FromResult(false);

        await Execute(async args =>
        {
            await args.Page.Locator(".css-u9a68f").ClickAsync();
            await args.Page.GetByRole(AriaRole.Option, new() { Name = "Administrationschef", Exact = true }).ClickAsync();

            await args.Page.Locator("input[name='organisationType'][value='8']").ClickAsync();

            await args.Page.WaitForTimeoutAsync(1500);

            await args.Page.GetByLabel("Ansvarlig jobcenter").SelectOptionAsync(new[] { "15100" });

            var numOfPositions = args.Page.Locator("input[name='numberOfPositions']");
            await numOfPositions.ClickAsync();
            await InputText(numOfPositions, "3");

            var jobDescription = args.Page.GetByTestId("testId-TextArea");
            await jobDescription.ClickAsync();
            await InputText(jobDescription, "Vi søger en administrationschef med masser af kompetencer");

            await args.Page.GetByLabel("Arbejdstid", new() { Exact = true }).SelectOptionAsync(new[] { "Fuldtid" });

            await args.Page.WaitForTimeoutAsync(1500);

            await args.Page.GetByRole(AriaRole.Button, new() { Name = "Send jobordre" }).Nth(1).ClickAsync();

            await args.Page.WaitForTimeoutAsync(1500);
            isCreated = GetResult(args);
        });

        return await isCreated;
    }

    private async static Task<bool> GetResult(UiTestArguments args)
    {

        // Confirm Job Ad is created 
        return await args.Page.Locator("div.alert.alert-success").IsVisibleAsync();
    }

    public async Task<bool> IsLoggedIn()
    {
        return await _logUdButton.IsVisibleAsync();
    }

    public async Task LogOut()
    {
        await _logUdButton.ClickAsync();
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 60000 });
    }

    private async Task NavigateToNextStep(UiTestArguments args)
    {
        var nextButton = args.Page.Locator("a.button.button-primary[href]");
        await nextButton.WaitForAsync(new() { Timeout = 10000 });
        await nextButton.ClickAsync();

        await args.Page.WaitForTimeoutAsync(2500);
        await args.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 60000 });
    }

    private async Task InputText(ILocator inputElement, string text)
    {
        await inputElement.WaitForAsync(new() { Timeout = 10000 });
        await inputElement.FillAsync(text);

        await Arguments.Page.WaitForTimeoutAsync(1000);
    }
}