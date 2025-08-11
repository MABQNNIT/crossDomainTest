using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;

public class FrontPage : LssPageObjectBase<FrontPage>
{
    private readonly ILocator _searchCprInput;
    private readonly ILocator _searchButton;

    public FrontPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _searchCprInput = Arguments.Page.GetByTestId("PersonSearchTextBox").First;
        _searchButton = Arguments.Page.GetByTestId("PersonSearchButton").First;
    }

    public override async Task Goto()
    {
        // Navigate to the URL (from config)
        await Arguments.Page.GotoAsync(Arguments.BaseUri.ToString());
        // Wait for the main page to load
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 40000 });
    }

    public async Task<StatusPage> LookupPerson(string? cpr = null)
    {
        await _searchCprInput.FillAsync(cpr ?? Arguments.TestExecutor.TestPerson.CivilRegistrationIdentifier);
        await _searchButton.ClickAsync();

        // Wait for status page to load
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new()
        {
            Timeout = 45000
        });

        return new StatusPage(Arguments);
    }

    public async Task<AdvancedPersonSearchPage> GotoAdvancedPersonSearchPage()
    {
        // Click on "Søgning" cell link
        await Arguments.Page.GetByRole(AriaRole.Cell, new() { Name = "Søgning", Exact = true }).Locator("a").ClickAsync();

        // Wait for intermediate page to load
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new()
        {
            Timeout = 45000
        });

        // Wait a moment for any dynamic content
        await Arguments.Page.WaitForTimeoutAsync(2000);

        // Click on "Personer (udvidet søgning)" link
        await Arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Personer (udvidet søgning)" }).ClickAsync();

        // Wait for advanced search page to load completely
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new()
        {
            Timeout = 45000
        });

        // Additional wait for form elements to be ready
        await Arguments.Page.WaitForTimeoutAsync(3000);

        return new AdvancedPersonSearchPage(Arguments);
    }
}