using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;

public class CvPage : LssPageObjectBase<CvPage>
{
    private readonly UiTestArguments _arguments;

    public CvPage(UiTestArguments arguments) : base(arguments)
    {
        _arguments = arguments;
    }

    private async Task<string> GetTextByTestId(string testId)
    {
        ILocator locator = _arguments.Page.GetByTestId(testId);
        string text = await locator.InnerTextAsync();
        return text.Trim();
    }

    public Task<string> ReadCprNumber()
    {
        return GetTextByTestId("CurrentClientCpr");
    }

    public Task<string> ReadName()
    {
        return GetTextByTestId("CurrentClientName");
    }

    public Task<string> ReadAddress()
    {
        return GetTextByTestId("Address");
    }

    public Task<string> ReadDriversLicenseType()
    {
        return GetTextByTestId("DriversLicenseType");
    }

    public Task<string> ReadJobcenterId()
    {
        return GetTextByTestId("JobcenterId");
    }
}