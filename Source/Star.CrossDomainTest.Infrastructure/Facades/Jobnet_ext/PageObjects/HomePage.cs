using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class HomePage : JobnetPageObjectWithMenuBase<HomePage>
{
    private readonly ILocator _findYourNewJobSearchField, _searchButton, _acceptRequiredCookiesButton;
    public HomePage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _findYourNewJobSearchField = Arguments.Page.GetByTestId("searchcardfield");
        _searchButton = Arguments.Page.GetByTestId("searchcardfield-btn-desktop");
        _acceptRequiredCookiesButton = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Kun nødvendige cookies" });
    }

    public Task<FindJobPage> FindYourNewJobSearch(string searchString)
    {
        return Execute(async arguments =>
        {
            await _findYourNewJobSearchField.FillAsync(searchString);
            await _searchButton.ClickAsync();
            return new FindJobPage(Arguments);
        });
    }

    public Task AcceptCookies()
    {
        if (!Arguments.IsHeadLess)
        {
            return _acceptRequiredCookiesButton.ClickAsync();
        }

        return Task.CompletedTask;
    }
}