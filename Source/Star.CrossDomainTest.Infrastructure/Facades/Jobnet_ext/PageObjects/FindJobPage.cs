using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.UiTest;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class FindJobPage : JobnetPageObjectWithMenuBase<FindJobPage>
{
    private readonly ILocator _searchfieldOccupationOrFirm, _searchfieldCityOrArea, _searchButton;

    public FindJobPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _searchfieldOccupationOrFirm = Arguments.Page.GetByTestId("");
        _searchfieldCityOrArea = Arguments.Page.GetByTestId("");
        _searchButton = Arguments.Page.GetByTestId("");
    }

    public Task<FindJobPage> FindYourNewJob(string searchString = "elektriker")
    {
        return Execute(async arguments =>
        {
            await _searchfieldOccupationOrFirm.FillAsync(searchString);
            await _searchButton.ClickAsync();
            return new FindJobPage(Arguments);
        });
    }

    public Task AcceptCookies()
    {
        if (!Arguments.IsHeadLess)
        {
        }

        return Task.CompletedTask;
    }
}

   