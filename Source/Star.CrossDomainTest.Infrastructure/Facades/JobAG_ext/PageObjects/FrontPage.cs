using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Facades.JobAG_ext.Helpers;
using Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobAG_ext.PageObjects;
public class FrontPage : JobAGPageObjectBase<FrontPage>
{

    public FrontPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {

    }

    public override async Task Goto()
    {
        await Arguments.Page.GotoAsync(Arguments.BaseUri.ToString());
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = _loadStateTimeout });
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

    public async Task<NemLogIndPage> ClickLogInd()
    {
        return await Execute(async args =>
        {
            var logIndLink = args.Page.GetByRole(AriaRole.Link, new() { Name = "Log ind", Exact = true }); // Add better exact
            await logIndLink.ClickAsync();
            await args.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = _loadStateTimeout });
            var nemLogIndPage = new NemLogIndPage(args);

            return nemLogIndPage;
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
                await args.Page.WaitForTimeoutAsync(1500); // Wait for dropdown to open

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
            await args.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = _loadStateTimeout });
            await _logOutButton.WaitForAsync(new() { Timeout = 10000 });
        });
    }

    public async Task<bool> IsLoggedIn()
    {
        return await _logOutButton.IsVisibleAsync();
    }

    public async Task<SearchCvsPage> NavigateToCvSearch()
    {
        var searchCvsPage = new SearchCvsPage(Arguments);
        await searchCvsPage.Goto();
        return searchCvsPage;
    }

    public async Task<CreateJobAdPage> NavigateToCreateJobAd()
    {
        var createJobAdPage = new CreateJobAdPage(Arguments);
        await createJobAdPage.Goto();
        return createJobAdPage;
    }

    public async Task<CreateJobOrderPage> NavigateToJobOrder()
    {
        var createJobOrderPage = new CreateJobOrderPage(Arguments);
        await createJobOrderPage.Goto();
        return createJobOrderPage;
    }


}