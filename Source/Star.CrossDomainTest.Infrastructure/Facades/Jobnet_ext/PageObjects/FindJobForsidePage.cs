using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class FindJobForsidePage : JobnetPageObjectWithMenuBase<FindJobForsidePage>
{
    private readonly ILocator _yourJobnetTopmenu, _joblogTopmenu, _savedJobTopmenu, _findJobTopmenu,
        _findYourNewJobSearchFieldFrontpage, _searchButtonFrontpage;

    public FindJobForsidePage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        //side elementer
        _findYourNewJobSearchFieldFrontpage = Arguments.Page.GetByTestId("input-soegefelt-forside");
        _searchButtonFrontpage = Arguments.Page.GetByTestId("input-soegknap-forside");
    }

    public Task AcceptCookies()
    {
        if (!Arguments.IsHeadLess)
        {
        }

        return Task.CompletedTask;
    }
}
