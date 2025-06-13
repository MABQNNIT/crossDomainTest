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

    public async Task<bool> VerifyCvExists()
    {
        // Check that we don't see the error message from the HTML you shared
        var errorText = Arguments.Page.GetByText("Error during lookup of CV");
        var hasError = await errorText.IsVisibleAsync();

        if (hasError) return false;

        // Check for the specific error message about CV not existing
        var noExistText = Arguments.Page.GetByText("Cv does not exist for given cpr number");
        var hasNoExistError = await noExistText.IsVisibleAsync();

        if (hasNoExistError) return false;

        // If no error messages, CV should be displayed
        return true;
    }
}